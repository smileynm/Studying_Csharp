# 챕터 11 — 상속, 인터페이스, 다형성

## 이번 챕터의 목표

1. 상속으로 공통 데이터와 기능 재사용하기
2. `virtual`과 `override`로 동작 변경하기
3. 인터페이스로 공통 기능 약속하기
4. 서로 다른 객체를 하나의 공통 타입으로 다루기

## 1. 상속

여러 클래스에 공통 데이터와 기능이 있다면 부모 클래스에 정의할 수 있습니다.

```csharp
public class Animal
{
    public string Name { get; }

    public Animal(string name)
    {
        Name = name;
    }
}
```

`Dog`가 `Animal`을 상속하려면 콜론을 사용합니다.

```csharp
public class Dog : Animal
{
    public Dog(string name) : base(name)
    {
    }
}
```

`base(name)`은 부모 클래스의 생성자를 호출합니다.

## 2. virtual과 override

부모 메서드에 `virtual`을 붙이면 자식 클래스가 동작을 변경할 수 있습니다.

```csharp
public virtual void Speak()
{
    Console.WriteLine("동물이 소리를 냅니다.");
}
```

자식 클래스에서는 `override`로 다시 구현합니다.

```csharp
public override void Speak()
{
    Console.WriteLine("멍멍!");
}
```

메서드 이름과 매개변수, 반환 자료형이 부모 메서드와 맞아야 합니다.

## 3. 다형성

부모 타입 변수에 자식 객체를 저장할 수 있습니다.

```csharp
List<Animal> animals = new List<Animal>
{
    new Dog("초코"),
    new Cat("나비")
};
```

반복문에서 타입은 모두 `Animal`이지만 실제 객체에 맞는 `Speak`가 실행됩니다.

```csharp
foreach (Animal animal in animals)
{
    animal.Speak();
}
```

이처럼 같은 호출이 실제 객체에 따라 다르게 동작하는 것을 다형성이라고 합니다.

## 4. 인터페이스

인터페이스는 클래스가 반드시 제공해야 하는 기능을 약속합니다.

```csharp
public interface IPayment
{
    string Name { get; }
    bool Pay(decimal amount);
}
```

인터페이스 자체는 일반적으로 실제 처리 방법을 정하지 않습니다. 구현 클래스가 구체적인 동작을 작성합니다.

```csharp
public class CardPayment : IPayment
{
    public string Name => "카드";

    public bool Pay(decimal amount)
    {
        return amount > 0;
    }
}
```

## 5. 인터페이스를 이용한 다형성

서로 다른 클래스라도 같은 인터페이스를 구현하면 하나의 리스트에 저장할 수 있습니다.

```csharp
List<IPayment> payments = new List<IPayment>
{
    new CardPayment(),
    new CashPayment(50000m)
};
```

```csharp
foreach (IPayment payment in payments)
{
    payment.Pay(10000m);
}
```

호출하는 쪽은 카드인지 현금인지 구체적인 타입을 검사할 필요가 없습니다. 각 객체가 자기 방식으로 결제를 처리합니다.

## 6. 상속과 인터페이스의 차이

| 구분 | 상속 | 인터페이스 |
|---|---|---|
| 핵심 의미 | 같은 종류라는 관계 | 같은 기능을 제공한다는 약속 |
| 공통 코드 | 부모 클래스에서 제공 가능 | 주로 구현 클래스가 작성 |
| 표기 | `Dog : Animal` | `CardPayment : IPayment` |
| 여러 개 사용 | 클래스 상속은 하나 | 인터페이스는 여러 개 구현 가능 |

예를 들어 `Dog`는 `Animal`의 한 종류이므로 상속이 자연스럽습니다. 카드와 현금은 구조가 다르지만 모두 결제 기능을 제공하므로 `IPayment` 인터페이스가 자연스럽습니다.

## 7. 표현식 본문 속성

다음 두 코드는 같은 의미입니다.

```csharp
public string Name
{
    get
    {
        return "카드";
    }
}
```

```csharp
public string Name => "카드";
```

처음에는 익숙한 첫 번째 방식으로 구현해도 됩니다.

## 실습 순서

1. Visual Studio에서 `Chapter11_Polymorphism.csproj`을 엽니다.
2. `Animal.cs`와 `Program.cs`에서 상속 예제를 확인합니다.
3. `LESSON.md`를 읽고 `virtual`, `override`, `base`의 역할을 확인합니다.
4. `CardPayment.cs`와 `CashPayment.cs`의 문제 5개를 구현합니다.
5. `ChapterTest.cs`는 수정하지 않습니다.
6. 카드와 현금이 같은 `IPayment` 리스트에서 서로 다르게 동작하는지 확인합니다.
