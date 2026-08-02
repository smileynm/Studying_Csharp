Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== C# 챕터 7: 메서드 ===");
Console.WriteLine();

PrintGreeting();
PrintPersonalGreeting("마른비");

int result = Add(10, 20);
Console.WriteLine($"10 + 20 = {result}");

bool even = IsEven(8);
Console.WriteLine($"8은 짝수인가요? {even}");

Console.WriteLine();
Console.WriteLine("=== 내가 작성한 챕터 테스트 실행 ===");
Chapter07_Methods.ChapterTest.Run();

void PrintGreeting()
{
    Console.WriteLine("안녕하세요!");
}

void PrintPersonalGreeting(string name)
{
    Console.WriteLine($"안녕하세요, {name}님!");
}

int Add(int first, int second)
{
    return first + second;
}

bool IsEven(int number)
{
    return number % 2 == 0;
}
