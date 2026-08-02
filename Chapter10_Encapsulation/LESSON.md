# 챕터 10 — 캡슐화와 유효성 검사

## 이번 챕터의 목표

1. 캡슐화가 필요한 이유 이해하기
2. `private set`으로 객체 상태 보호하기
3. 생성자에서 처음 값을 검사하기
4. 메서드에서 변경 요청을 검사하기
5. 성공 여부를 `bool`로 반환하기

## 1. 캡슐화

캡슐화는 객체의 내부 상태를 외부에서 무분별하게 변경하지 못하도록 보호하는 개념입니다.

다음 속성은 외부에서 자유롭게 변경할 수 있습니다.

```csharp
public decimal Balance { get; set; }
```

따라서 다음처럼 잘못된 값도 들어갈 수 있습니다.

```csharp
account.Balance = -1000000m;
```

잔액이 음수가 되면 안 되는 프로그램이라면 위험한 구조입니다.

## 2. private set

```csharp
public decimal Balance { get; private set; }
```

- `get`은 `public`: 외부에서 값을 읽을 수 있음
- `set`은 `private`: 해당 클래스 내부에서만 값을 변경할 수 있음

외부에서는 다음 코드를 작성할 수 없습니다.

```csharp
account.Balance = -1000m;
```

대신 클래스가 제공하는 메서드를 통해 상태를 변경합니다.

```csharp
account.Deposit(1000m);
account.Withdraw(500m);
```

## 3. 읽기 전용 속성

```csharp
public string Owner { get; }
```

`set`이 없으므로 객체가 생성된 뒤 외부에서 변경할 수 없습니다. 생성자에서는 값을 설정할 수 있습니다.

```csharp
public BankAccount(string owner)
{
    Owner = owner;
}
```

## 4. 생성자 유효성 검사

객체가 처음부터 잘못된 상태로 만들어지지 않도록 생성자에서 값을 확인합니다.

```csharp
public BankAccount(string owner, decimal initialBalance)
{
    if (string.IsNullOrWhiteSpace(owner))
    {
        owner = "이름 없음";
    }

    if (initialBalance < 0)
    {
        initialBalance = 0;
    }

    Owner = owner;
    Balance = initialBalance;
}
```

이번 챕터에서는 잘못된 값을 안전한 기본값으로 바꿉니다. 잘못된 값에서 예외를 발생시키는 방법은 예외 처리 챕터에서 자세히 배웁니다.

## 5. 메서드에서 상태 변경

```csharp
public bool Deposit(decimal amount)
{
    if (amount <= 0)
    {
        return false;
    }

    Balance += amount;
    return true;
}
```

이 메서드는 다음 두 작업을 함께 수행합니다.

1. 전달된 값이 올바른지 검사
2. 올바른 경우에만 객체 상태 변경

호출한 쪽에서는 반환값으로 성공 여부를 확인할 수 있습니다.

```csharp
bool success = account.Deposit(-100m);
Console.WriteLine(success); // False
```

## 6. 경계값 확인

조건을 작성할 때 경계값을 주의해야 합니다.

```csharp
amount > 0
amount >= 0
amount < Balance
amount <= Balance
```

예를 들어 출금은 다음 조건을 만족해야 합니다.

- 0원 출금은 거부
- 음수 출금도 거부
- 잔액보다 큰 출금은 거부
- 잔액과 같은 금액은 허용

```csharp
if (amount <= 0 || amount > Balance)
{
    return false;
}
```

## 7. 객체 상태는 실패할 때 변경하지 않기

잘못된 요청을 거부했다면 기존 상태를 유지해야 합니다.

```csharp
if (amount <= 0)
{
    return false;
}

Balance += amount;
return true;
```

검사를 먼저 하고, 실제 변경은 검사를 통과한 뒤 수행합니다.

## 실습 순서

1. Visual Studio에서 `Chapter10_Encapsulation.csproj`을 엽니다.
2. `BankAccount.cs`의 완성된 예제를 읽습니다.
3. `Program.cs`를 실행하고 성공·실패 요청 후 잔액을 비교합니다.
4. `InventoryItem.cs`의 문제 6개를 구현합니다.
5. `ChapterTest.cs`는 수정하지 않습니다.
6. 정상값과 잘못된 값에서 객체 상태가 어떻게 달라지는지 확인합니다.
7. 저장한 뒤 강사에게 검토를 요청합니다.

## 완료 전 확인표

- `Name`이 공백일 때 `"이름 없음"`이 되는가?
- 음수 가격과 음수 재고가 0으로 바뀌는가?
- 실패한 가격 변경에서 기존 가격이 유지되는가?
- 0개 또는 음수 재고 추가가 거부되는가?
- 현재 재고 전체를 제거할 수 있는가?
- 재고보다 많은 수량을 제거하면 기존 재고가 유지되는가?
