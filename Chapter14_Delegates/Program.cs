using Chapter14_Delegates;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== C# 챕터 14: 대리자 기초 ===");
Console.WriteLine();

void PrintMessage(string message)
{
    Console.WriteLine(message);
}

int Add(int first, int second)
{
    return first + second;
}

Action<string> printer = PrintMessage;
Func<int, int, int> operation = Add;

Console.WriteLine("대리자에 method를 저장한 시점에는 실행되지 않습니다.");
printer("Action을 통해 나중에 실행했습니다.");
Console.WriteLine($"Func 실행 결과: {operation(10, 20)}");

Console.WriteLine();
Console.WriteLine("=== 내가 작성할 챕터 테스트 ===");
Console.WriteLine("DelegateExercises를 구현한 뒤 ChapterTest.Run()의 주석을 해제하세요.");
 ChapterTest.Run();
