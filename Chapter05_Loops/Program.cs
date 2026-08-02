Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== C# 챕터 5: 반복문 ===");
Console.WriteLine();

Console.WriteLine("[예제 1] for 반복문");
for (int i = 1; i <= 3; i++)
{
    Console.WriteLine($"{i}번째 실행");
}

Console.WriteLine();
Console.WriteLine("[예제 2] while 반복문");
int count = 3;

while (count > 0)
{
    Console.WriteLine(count);
    count--;
}

Console.WriteLine();
Console.WriteLine("[예제 3] continue와 break");
for (int number = 1; number <= 10; number++)
{
    if (number == 3)
    {
        continue;
    }

    if (number == 7)
    {
        break;
    }

    Console.WriteLine(number);
}

Console.WriteLine();
Console.WriteLine("=== 내가 작성한 챕터 테스트 실행 ===");
Chapter05_Loops.ChapterTest.Run();
