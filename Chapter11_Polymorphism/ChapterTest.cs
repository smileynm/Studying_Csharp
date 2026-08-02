namespace Chapter11_Polymorphism;

public static class ChapterTest
{
    // 이 파일은 수정하지 않습니다.
    public static void Run()
    {
        // 서로 다른 객체를 같은 IPayment 타입의 리스트에 저장합니다.
        List<IPayment> payments = new List<IPayment>
        {
            new CardPayment(),
            new CashPayment(50000m)
        };

        foreach (IPayment payment in payments)
        {
            bool success = payment.Pay(30000m);
            Console.WriteLine($"{payment.Name} 결제 성공: {success}");
        }

        CashPayment cash = new CashPayment(10000m);
        Console.WriteLine($"잔액 초과 결제: {cash.Pay(15000m)}");
        Console.WriteLine($"실패 후 남은 현금: {cash.RemainingCash}원");
    }
}
