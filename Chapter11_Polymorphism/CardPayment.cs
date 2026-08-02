namespace Chapter11_Polymorphism;

public class CardPayment : IPayment
{
    // 문제 1
    // Name이 "카드"를 반환하도록 구현하세요.
    public string Name
    {
        get
        {
            // TODO
            return "카드";
        }
    }

    // 문제 2
    // amount가 0보다 크면 true, 그렇지 않으면 false를 반환하세요.
    public bool Pay(decimal amount)
    {
        // TODO
        if (amount > 0)
            return true;
        return false;
    }
}
