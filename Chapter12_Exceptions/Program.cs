using Chapter12_Exceptions;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== C# 챕터 12: 예외 처리 ===");
Console.WriteLine();

try
{
    Console.Write("첫 번째 정수: ");
    int first = int.Parse(Console.ReadLine() ?? "");

    Console.Write("두 번째 정수: ");
    int second = int.Parse(Console.ReadLine() ?? "");

    if (second == 0)
    {
        throw new DivideByZeroException("0으로 나눌 수 없습니다.");
    }

    Console.WriteLine($"나눗셈 결과: {(double)first / second}");
}
catch (FormatException)
{
    Console.WriteLine("올바른 정수를 입력하지 않았습니다.");
}
catch (DivideByZeroException exception)
{
    Console.WriteLine(exception.Message);
}
finally
{
    Console.WriteLine("계산 시도가 끝났습니다.");
}

Console.WriteLine();
Console.WriteLine("=== 내가 작성한 챕터 테스트 실행 ===");
ChapterTest.Run();
