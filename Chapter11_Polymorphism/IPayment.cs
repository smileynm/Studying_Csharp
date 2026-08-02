namespace Chapter11_Polymorphism;

// 인터페이스는 구현해야 할 기능의 약속입니다.
public interface IPayment
{
    string Name { get; }
    bool Pay(decimal amount);
}
