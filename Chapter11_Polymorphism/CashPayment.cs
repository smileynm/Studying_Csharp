namespace Chapter11_Polymorphism;

public class CashPayment : IPayment
{
    private decimal _cash = 0m;

    // 문제 3
    // 전달받은 cash를 _cash에 저장하세요.
    public CashPayment(decimal cash)
    {
        // TODO
        _cash = cash;
    }

    // 문제 4
    // Name이 "현금"을 반환하도록 구현하세요.
    public string Name
    {
        get
        {
            // TODO
            return "현금";
        }
    }

    // 문제 5
    // amount가 0보다 크고 보유 현금 이하이면 _cash에서 차감하고 true를 반환하세요.
    // 그렇지 않으면 값을 변경하지 않고 false를 반환하세요.
    public bool Pay(decimal amount)
    {
        // TODO
        if (amount > 0 && _cash >= amount)
        {
            _cash -= amount;
            return true;
        }
        return false;
    }

    // 남은 현금을 읽기 위한 완성된 속성입니다.
    public decimal RemainingCash => _cash;
}
