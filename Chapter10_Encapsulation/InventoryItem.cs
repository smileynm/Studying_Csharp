namespace Chapter10_Encapsulation;

// 챕터 10 테스트의 핵심 파일입니다.
// TODO를 구현하되 클래스명과 공개된 멤버 이름은 변경하지 마세요.
public class InventoryItem
{
    // Name은 생성 후 바꿀 수 없어야 합니다.
    public string Name { get; }

    // Price와 Stock은 클래스 외부에서 읽을 수 있지만
    // 외부에서 직접 변경할 수 없어야 합니다.
    public decimal Price { get; private set; }
    public int Stock { get; private set; }

    // 문제 1
    // name이 null, 빈 문자열 또는 공백이면 "이름 없음"을 저장하세요.
    // price가 음수이면 0을 저장하세요.
    // stock이 음수이면 0을 저장하세요.
    public InventoryItem(string? name, decimal price, int stock)
    {
        // TODO
        if (string.IsNullOrWhiteSpace(name))
            Name = "이름 없음";
        else
            Name = name;

        if (price < 0)
            Price = 0;
        else
            Price = price;

        if (stock < 0)
            Stock = 0;
        else
            Stock = stock;
    }

    // 문제 2
    // newPrice가 0 이상이면 Price를 변경하고 true를 반환하세요.
    // 음수이면 값을 변경하지 않고 false를 반환하세요.
    public bool ChangePrice(decimal newPrice)
    {
        // TODO
        if (newPrice >= 0)
        {
            Price = newPrice;
            return true;
        }
        return false;
    }

    // 문제 3
    // amount가 0보다 크면 Stock을 증가시키고 true를 반환하세요.
    // 그렇지 않으면 값을 변경하지 않고 false를 반환하세요.
    public bool AddStock(int amount)
    {
        // TODO
        if (amount > 0)
        {
            Stock += amount;
            return true;
        }
        return false;
    }

    // 문제 4
    // amount가 0보다 크고 현재 Stock 이하이면 Stock을 감소시키고 true를 반환하세요.
    // 그렇지 않으면 값을 변경하지 않고 false를 반환하세요.
    public bool RemoveStock(int amount)
    {
        // TODO
        if (amount > 0 && Stock >= amount)
        {
            Stock -= amount;
            return true;
        }
        return false;
    }

    // 문제 5
    // Price와 Stock을 곱한 값을 반환하세요.
    public decimal GetTotalValue()
    {
        // TODO
        return Price * Stock;
    }

    // 문제 6
    // "(이름): 가격 (가격)원, 재고 (재고)개" 형식으로 출력하세요.
    public void PrintInfo()
    {
        // TODO
        Console.WriteLine($"{Name}: 가격 {Price}원, 재고 {Stock}개");
    }
}
