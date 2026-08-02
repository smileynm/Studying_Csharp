using Chapter13_Linq;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== C# 챕터 13: LINQ 기초 ===");
Console.WriteLine();

List<int> numbers = new List<int> { 5, 2, 8, 1, 4 };

Console.WriteLine("[Where: 조건에 맞는 요소 선택]");
IEnumerable<int> evenNumbers = numbers.Where(number => number % 2 == 0);
foreach (int number in evenNumbers)
{
    Console.WriteLine(number);
}

Console.WriteLine();
Console.WriteLine("[Select: 각 요소를 새로운 값으로 변환]");
IEnumerable<int> squaredNumbers = numbers.Select(number => number * number);
foreach (int number in squaredNumbers)
{
    Console.WriteLine(number);
}

Console.WriteLine();
Console.WriteLine("[OrderBy: 오름차순 정렬]");
List<int> sortedNumbers = numbers.OrderBy(number => number).ToList();
foreach (int number in sortedNumbers)
{
    Console.WriteLine(number);
}

Console.WriteLine();
Console.WriteLine($"합계: {numbers.Sum()}");
Console.WriteLine($"평균: {numbers.Average()}");

Console.WriteLine();
Console.WriteLine("=== 내가 작성한 챕터 테스트 실행 ===");
ChapterTest.Run();
