namespace Chapter13_Linq;

// 모든 문제를 LINQ로 구현하세요.
// foreach와 for를 사용하지 않는 것이 이번 챕터의 목표입니다.
public static class LinqExercises
{
    // 문제 1
    // numbers에서 짝수만 선택해 List<int>로 반환하세요.
    // 힌트: Where, ToList
    public static List<int> GetEvenNumbers(List<int> numbers)
    {
        // TODO
        List<int> even = numbers.Where(number => number % 2 == 0).ToList();
        return even;
    }

    // 문제 2
    // numbers에서 min보다 큰 값만 선택해 오름차순으로 정렬한 뒤 반환하세요.
    // 힌트: Where, OrderBy, ToList
    public static List<int> GetNumbersGreaterThan(List<int> numbers, int min)
    {
        // TODO
        List<int> greater = numbers.Where(number => number > min).OrderBy(number => number).ToList();
        return greater;
    }

    // 문제 3
    // names의 모든 문자열을 대문자로 바꾼 새 리스트를 반환하세요.
    // 힌트: Select, ToUpper, ToList
    public static List<string> ConvertToUpper(List<string> names)
    {
        // TODO
        List<string> upper = names.Select(name => name.ToUpper()).ToList();
        return upper;
    }

    // 문제 4
    // products를 가격이 비싼 순서로 정렬해 반환하세요.
    // 힌트: OrderByDescending
    public static List<Product> SortByPriceDescending(List<Product> products)
    {
        // TODO
        List<Product> expensive = products.OrderByDescending(p => p.Price).ToList();
        return expensive;
    }

    // 문제 5
    // 재고가 있는 상품만 대상으로 Price * Stock의 전체 합계를 반환하세요.
    // 힌트: Where, Sum
    public static decimal CalculateInventoryValue(List<Product> products)
    {
        // TODO
        decimal sumOfStock = products.Where(p => p.Stock > 0).Select(p => p.Price * p.Stock).Sum(p => p);
        return sumOfStock;
    }

    // 문제 6
    // 이름이 name과 같은 첫 번째 상품을 반환하세요.
    // 찾지 못하면 null을 반환하세요.
    // 힌트: FirstOrDefault
    public static Product? FindProduct(List<Product> products, string name)
    {
        // TODO
        Product? product = products.FirstOrDefault(p => p.Name == name);
        return product;
    }
}
