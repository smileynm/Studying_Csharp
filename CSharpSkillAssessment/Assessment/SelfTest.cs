namespace CSharpSkillAssessment.Assessment;

public static class SelfTest
{
    public static bool Run()
    {
        var questionsAreValid = QuestionBank.All.Count == 10
            && QuestionBank.All.Sum(question => question.Points) == 30
            && QuestionBank.All.All(question =>
                question.Choices.Count == 4
                && question.CorrectChoice is >= 1 and <= 4);

        Console.WriteLine(questionsAreValid
            ? "[통과] 문제 은행: 10문제, 총 30점, 선택지와 정답 범위 정상"
            : "[실패] 문제 은행 구성을 확인하세요.");

        Console.WriteLine("[안내] 구현 과제의 초기 점수는 0점이 정상입니다.");
        var initialGrade = CodingGrader.Grade();
        Console.WriteLine($"현재 구현 과제 점수: {initialGrade.Score}/70");
        return questionsAreValid;
    }
}
