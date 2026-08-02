namespace Chapter10_Encapsulation;

public static class ChapterTest
{
    // 이 파일은 수정하지 않습니다.
    public static void Run()
    {
        InventoryItem item = new InventoryItem("키보드", 35000m, 3);

        item.PrintInfo();
        Console.WriteLine($"가격 변경 성공: {item.ChangePrice(32000m)}");
        Console.WriteLine($"잘못된 가격 변경 성공: {item.ChangePrice(-100m)}");
        Console.WriteLine($"재고 추가 성공: {item.AddStock(2)}");
        Console.WriteLine($"재고 제거 성공: {item.RemoveStock(4)}");
        Console.WriteLine($"과다 제거 성공: {item.RemoveStock(10)}");
        Console.WriteLine($"전체 재고 가치: {item.GetTotalValue()}원");
        item.PrintInfo();

        Console.WriteLine();
        Console.WriteLine("[잘못된 생성 값 검사]");
        InventoryItem invalidItem = new InventoryItem("   ", -500m, -3);
        invalidItem.PrintInfo();
    }
}
