Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== C# 챕터 4: 조건문 ===");
Console.WriteLine();

Console.WriteLine("[예제 1] if와 else");
int age = 20;

if (age >= 19)
{
    Console.WriteLine("성인입니다.");
}
else
{
    Console.WriteLine("미성년자입니다.");
}

Console.WriteLine();
Console.WriteLine("[예제 2] else if로 여러 조건 검사");
int score = 85;

if (score >= 90)
{
    Console.WriteLine("A 등급");
}
else if (score >= 80)
{
    Console.WriteLine("B 등급");
}
else
{
    Console.WriteLine("C 등급");
}

Console.WriteLine();
Console.WriteLine("[예제 3] 논리 연산자");
bool hasTicket = true;
bool isOpen = true;

if (hasTicket && isOpen)
{
    Console.WriteLine("입장할 수 있습니다.");
}

Console.WriteLine();
Console.WriteLine("[예제 4] 입력 변환 결과와 조건문");
Console.Write("정수를 입력하세요: ");
string? input = Console.ReadLine();

if (int.TryParse(input, out int number))
{
    Console.WriteLine($"입력한 숫자는 {number}입니다.");
}
else
{
    Console.WriteLine("올바른 정수가 아닙니다.");
}

Console.WriteLine();
Console.WriteLine("=== 내가 작성한 챕터 테스트 실행 ===");
Chapter04_Conditionals.ChapterTest.Run();
