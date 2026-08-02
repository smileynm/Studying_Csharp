using TodayReview01;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== 오늘의 종합 복습: 학생 성적 관리 ===");
Console.WriteLine();

Console.Write("학생 이름을 입력하세요: ");
string? inputName = Console.ReadLine();

if (string.IsNullOrWhiteSpace(inputName))
{
    inputName = "이름 없음";
}

StudentRecord student = new StudentRecord(inputName);

for (int i = 1; i <= 3; i++)
{
    Console.Write($"{i}번째 점수를 입력하세요: ");
    string? inputScore = Console.ReadLine();

    if (int.TryParse(inputScore, out int score))
    {
        student.AddScore(score);
    }
    else
    {
        Console.WriteLine("숫자가 아니므로 이 입력은 건너뜁니다.");
    }
}

Console.WriteLine();
student.PrintSummary();
