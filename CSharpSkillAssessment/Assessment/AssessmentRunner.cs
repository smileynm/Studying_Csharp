using System.Text.Json;

namespace CSharpSkillAssessment.Assessment;

public static class AssessmentRunner
{
    private const string ResultsDirectory = "Results";
    private const string SessionPath = "Results/quiz-session.json";
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static void ShowHelp()
    {
        Console.WriteLine(
            "C# 실력 진단 프로그램\n\n" +
            "  dotnet run                진단 퀴즈 시작\n" +
            "  dotnet run -- --grade     퀴즈와 구현 과제 채점\n" +
            "  dotnet run -- --self-test 채점 프로그램 자체 점검\n" +
            "  dotnet run -- --help      도움말");
    }

    public static void RunQuiz()
    {
        Directory.CreateDirectory(ResultsDirectory);
        PrintTitle("C# 실력 진단 테스트");
        Console.WriteLine("총 10문제이며 각 문제에서 1~4 중 하나를 입력하세요.");
        Console.WriteLine("모르는 문제는 추측해도 괜찮습니다. 현재 실력을 편하게 보여주세요.\n");

        Console.Write("이름 또는 별명: ");
        var name = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(name))
            name = "학습자";

        var session = new QuizSession { Name = name, StartedAt = DateTime.Now };

        foreach (var question in QuestionBank.All)
        {
            Console.WriteLine($"\n[{question.Number}/{QuestionBank.All.Count}] {question.Category}");
            Console.WriteLine(question.Prompt);
            for (var i = 0; i < question.Choices.Count; i++)
                Console.WriteLine($"  {i + 1}. {question.Choices[i]}");

            var selected = ReadChoice();
            var correct = selected == question.CorrectChoice;
            session.Answers.Add(new QuizAnswer
            {
                QuestionNumber = question.Number,
                SelectedChoice = selected,
                IsCorrect = correct,
                EarnedPoints = correct ? question.Points : 0
            });
        }

        session.CompletedAt = DateTime.Now;
        File.WriteAllText(SessionPath, JsonSerializer.Serialize(session, JsonOptions));

        var score = session.Answers.Sum(answer => answer.EarnedPoints);
        PrintTitle("퀴즈 완료");
        Console.WriteLine($"객관식 점수: {score}/30");
        Console.WriteLine("\n이제 다음 파일의 TODO를 직접 구현하세요:");
        Console.WriteLine(Path.GetFullPath("Exercises/UserSolutions.cs"));
        Console.WriteLine("\n구현 후 아래 명령으로 전체 결과를 확인하세요:");
        Console.WriteLine("dotnet run -- --grade");
        Console.WriteLine("\n정답 해설은 최종 채점 보고서에 표시됩니다.");
    }

    public static void Grade()
    {
        Directory.CreateDirectory(ResultsDirectory);
        if (!File.Exists(SessionPath))
        {
            Console.WriteLine("먼저 'dotnet run'으로 진단 퀴즈를 완료해 주세요.");
            return;
        }

        var session = JsonSerializer.Deserialize<QuizSession>(File.ReadAllText(SessionPath), JsonOptions)
                      ?? throw new InvalidOperationException("퀴즈 결과를 읽을 수 없습니다.");
        var coding = CodingGrader.Grade();
        var quizScore = session.Answers.Sum(answer => answer.EarnedPoints);
        var total = quizScore + coding.Score;

        var categoryScores = QuestionBank.All.ToDictionary(
            question => question.Category,
            question => session.Answers.First(answer => answer.QuestionNumber == question.Number).EarnedPoints);

        var report = new AssessmentReport
        {
            Name = session.Name,
            GradedAt = DateTime.Now,
            QuizScore = quizScore,
            CodingScore = coding.Score,
            TotalScore = total,
            Level = GetLevel(total),
            CategoryScores = categoryScores,
            CodingChecks = coding.Checks,
            Recommendations = BuildRecommendations(session, coding.Score)
        };

        File.WriteAllText("Results/final-report.json", JsonSerializer.Serialize(report, JsonOptions));
        File.WriteAllText("Results/final-report.txt", BuildTextReport(report, session));

        PrintTitle($"{report.Name}님의 진단 결과");
        Console.WriteLine($"객관식: {quizScore}/30");
        Console.WriteLine($"구현 과제: {coding.Score}/70");
        Console.WriteLine($"총점: {total}/100");
        Console.WriteLine($"현재 단계: {report.Level}\n");
        foreach (var check in coding.Checks)
            Console.WriteLine(check);
        Console.WriteLine($"\n상세 보고서: {Path.GetFullPath("Results/final-report.txt")}");
    }

    private static int ReadChoice()
    {
        while (true)
        {
            Console.Write("답: ");
            if (int.TryParse(Console.ReadLine(), out var choice) && choice is >= 1 and <= 4)
                return choice;
            Console.WriteLine("1, 2, 3, 4 중 하나를 입력해 주세요.");
        }
    }

    private static string GetLevel(int score) => score switch
    {
        < 30 => "입문",
        < 50 => "초급",
        < 70 => "초중급",
        < 85 => "중급",
        _ => "중상급 이상"
    };

    private static List<string> BuildRecommendations(QuizSession session, int codingScore)
    {
        var weakCategories = QuestionBank.All
            .Where(question => !session.Answers.First(answer => answer.QuestionNumber == question.Number).IsCorrect)
            .Select(question => question.Category)
            .ToList();
        var result = weakCategories
            .Select(category => $"{category} 개념을 예제와 함께 복습하세요.")
            .ToList();

        if (codingScore < 35)
            result.Add("짧은 메서드를 매일 구현하며 조건 분해와 입력 검증을 연습하세요.");
        else if (codingScore < 60)
            result.Add("경계값과 예외 상황을 포함한 테스트 작성 연습을 권장합니다.");
        else
            result.Add("구현력이 좋습니다. 리팩터링, 단위 테스트, 비동기 처리로 확장하세요.");

        return result.Distinct().ToList();
    }

    private static string BuildTextReport(AssessmentReport report, QuizSession session)
    {
        var lines = new List<string>
        {
            "C# 실력 진단 상세 보고서",
            "========================",
            $"학습자: {report.Name}",
            $"채점 시각: {report.GradedAt:yyyy-MM-dd HH:mm}",
            $"객관식: {report.QuizScore}/30",
            $"구현 과제: {report.CodingScore}/70",
            $"총점: {report.TotalScore}/100",
            $"현재 단계: {report.Level}",
            "",
            "[객관식 해설]"
        };

        foreach (var question in QuestionBank.All)
        {
            var answer = session.Answers.First(item => item.QuestionNumber == question.Number);
            lines.Add($"{question.Number}. {(answer.IsCorrect ? "정답" : "오답")} - {question.Explanation}");
        }

        lines.Add("");
        lines.Add("[구현 과제]");
        lines.AddRange(report.CodingChecks);
        lines.Add("");
        lines.Add("[추천 학습 방향]");
        lines.AddRange(report.Recommendations.Select(item => $"- {item}"));
        lines.Add("");
        lines.Add("이 보고서와 UserSolutions.cs를 강사에게 전달하면 코드 품질을 포함한 최종 학습 플랜을 받을 수 있습니다.");
        return string.Join(Environment.NewLine, lines);
    }

    private static void PrintTitle(string title)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\n=== {title} ===");
        Console.ResetColor();
    }
}
