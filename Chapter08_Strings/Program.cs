Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== C# 챕터 8: 문자열 처리 ===");
Console.WriteLine();

string message = "Hello CSharp";

Console.WriteLine($"문자열: {message}");
Console.WriteLine($"길이: {message.Length}");
Console.WriteLine($"첫 글자: {message[0]}");
Console.WriteLine($"CSharp 포함 여부: {message.Contains("CSharp")}");
Console.WriteLine($"대문자: {message.ToUpper()}");
Console.WriteLine($"소문자: {message.ToLower()}");
Console.WriteLine($"교체: {message.Replace("CSharp", "C#")}");

Console.WriteLine();
Console.WriteLine("[Split 예제]");
string fruitsText = "사과,바나나,포도";
string[] fruits = fruitsText.Split(',');

foreach (string fruit in fruits)
{
    Console.WriteLine(fruit);
}

Console.WriteLine();
Console.WriteLine("=== 내가 작성한 챕터 테스트 실행 ===");
Chapter08_Strings.ChapterTest.Run();
