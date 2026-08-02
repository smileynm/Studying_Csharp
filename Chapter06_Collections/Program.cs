Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== C# 챕터 6: 배열과 List ===");
Console.WriteLine();

Console.WriteLine("[예제 1] 배열");
int[] scores = { 80, 95, 70 };
Console.WriteLine($"첫 번째 점수: {scores[0]}");
Console.WriteLine($"점수 개수: {scores.Length}");

Console.WriteLine();
Console.WriteLine("[예제 2] foreach로 모든 요소 출력");
foreach (int score in scores)
{
    Console.WriteLine(score);
}

Console.WriteLine();
Console.WriteLine("[예제 3] List에 요소 추가와 삭제");
List<string> fruits = new List<string> { "사과", "바나나" };
fruits.Add("포도");
fruits.Remove("바나나");

foreach (string fruit in fruits)
{
    Console.WriteLine(fruit);
}

Console.WriteLine($"과일 개수: {fruits.Count}");

Console.WriteLine();
Console.WriteLine("=== 내가 작성한 챕터 테스트 실행 ===");
Chapter06_Collections.ChapterTest.Run();
