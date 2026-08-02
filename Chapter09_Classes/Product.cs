namespace Chapter09_Classes;

// 챕터 9 테스트의 핵심 파일입니다.
// TODO를 구현하되 클래스명과 멤버 이름은 변경하지 마세요.
public class Product
{
    // 문제 1에서 사용할 속성의 예시가 제공되어 있습니다.
    // 각 속성의 자료형과 get/set의 의미를 확인하세요.
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }

    // 문제 2
    // name, price, stock을 받는 생성자를 완성하세요.
    // 매개변수 값을 각 속성에 저장하세요.
    public Product(string name, decimal price, int stock)
    {
        // TODO
        this.Name = name;
        this.Price = price;
        this.Stock = stock;
    }

    // 문제 3
    // "(상품명): (가격)원, 재고 (수량)개" 형식으로 출력하세요.
    public void PrintInfo()
    {
        // TODO
        Console.WriteLine($"{this.Name}: {this.Price}원, 재고 {this.Stock}개");
    }

    // 문제 4
    // Price와 Stock을 곱한 전체 재고 가치를 반환하세요.
    public decimal GetTotalValue()
    {
        // TODO
        return (decimal)this.Price * this.Stock;
    }

    // 문제 5
    // amount만큼 재고를 증가시키세요.
    public void AddStock(int amount)
    {
        // TODO
        this.Stock += amount;
    }
}
