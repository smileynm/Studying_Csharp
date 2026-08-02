namespace Chapter13_Linq;

public static class ChapterTest
{
    // 이 파일은 수정하지 않습니다.
    public static void Run()
    {
        List<int> numbers = new List<int> { 7, 2, 10, 3, 8, 1 };

        Console.WriteLine("[짝수]");
        Console.WriteLine(string.Join(", ", LinqExercises.GetEvenNumbers(numbers)));

        Console.WriteLine("[5보다 큰 수를 오름차순 정렬]");
        Console.WriteLine(string.Join(", ", LinqExercises.GetNumbersGreaterThan(numbers, 5)));

        Console.WriteLine("[대문자 변환]");
        List<string> names = new List<string> { "csharp", "linq", "visual studio" };
        Console.WriteLine(string.Join(", ", LinqExercises.ConvertToUpper(names)));

        List<Product> products = new List<Product>
        {
            new Product("키보드", 35000m, 3),
            new Product("마우스", 18000m, 5),
            new Product("모니터", 250000m, 0),
            new Product("헤드셋", 70000m, 2)
        };

        Console.WriteLine("[가격 내림차순]");
        foreach (Product product in LinqExercises.SortByPriceDescending(products))
        {
            Console.WriteLine($"{product.Name}: {product.Price}원");
        }

        Console.WriteLine($"재고 전체 가치: {LinqExercises.CalculateInventoryValue(products)}원");

        Product? found = LinqExercises.FindProduct(products, "마우스");
        Console.WriteLine($"검색 결과: {found?.Name ?? "없음"}");

        Product? notFound = LinqExercises.FindProduct(products, "스피커");
        Console.WriteLine($"없는 상품 검색: {notFound?.Name ?? "없음"}");
    }
}
