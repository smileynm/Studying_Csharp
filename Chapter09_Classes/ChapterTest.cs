namespace Chapter09_Classes;

public static class ChapterTest
{
    public static void Run()
    {
        // Product.cs를 완성한 뒤 이 호출 코드의 결과를 확인하세요.
        // 이 파일의 코드는 수정하지 않습니다.
        Product keyboard = new Product("키보드", 35000m, 3);

        keyboard.PrintInfo();
        Console.WriteLine($"전체 재고 가치: {keyboard.GetTotalValue()}원");

        keyboard.AddStock(2);
        Console.WriteLine($"입고 후 재고: {keyboard.Stock}개");
        Console.WriteLine($"입고 후 전체 가치: {keyboard.GetTotalValue()}원");

        Product mouse = new Product("마우스", 18000m, 5);
        mouse.PrintInfo();
    }
}
