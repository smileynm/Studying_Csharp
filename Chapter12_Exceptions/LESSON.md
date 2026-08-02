# 챕터 12 — 예외 처리

## 이번 챕터의 목표

1. 예외가 무엇인지 이해하기
2. `try`, `catch`, `finally` 사용하기
3. `throw`로 예외 직접 발생시키기
4. 상황에 맞는 예외 종류 선택하기
5. 예외 처리와 일반적인 유효성 검사를 구분하기

## 1. 예외

예외는 프로그램 실행 중 정상적인 흐름을 계속할 수 없는 상황을 나타냅니다.

```csharp
int number = int.Parse("사과");
```

`"사과"`는 정수로 변환할 수 없으므로 `FormatException`이 발생합니다. 예외를 처리하지 않으면 프로그램이 중단됩니다.

## 2. try와 catch

예외가 발생할 수 있는 코드를 `try` 안에 작성하고, `catch`에서 예외를 처리합니다.

```csharp
try
{
    int number = int.Parse("사과");
    Console.WriteLine(number);
}
catch (FormatException)
{
    Console.WriteLine("정수 형식이 아닙니다.");
}
```

예외가 발생하면 `try`의 남은 코드는 실행되지 않고 알맞은 `catch`로 이동합니다.

## 3. 여러 catch

발생한 예외 종류에 따라 다르게 처리할 수 있습니다.

```csharp
try
{
    int number = int.Parse(input);
}
catch (FormatException)
{
    Console.WriteLine("숫자 형식이 아닙니다.");
}
catch (ArgumentNullException)
{
    Console.WriteLine("입력값이 null입니다.");
}
```

가능하면 구체적인 예외를 먼저 처리합니다.

## 4. finally

`finally`는 예외 발생 여부와 관계없이 마지막에 실행됩니다.

```csharp
try
{
    Console.WriteLine("작업 시작");
}
catch (Exception)
{
    Console.WriteLine("오류 발생");
}
finally
{
    Console.WriteLine("작업 종료");
}
```

파일이나 네트워크 연결처럼 반드시 정리해야 하는 작업에 활용할 수 있습니다. `IDisposable` 자원은 보통 `using`을 사용하는 것이 더 간단합니다.

## 5. throw

프로그램의 규칙에 맞지 않는 값이 들어오면 직접 예외를 발생시킬 수 있습니다.

```csharp
if (amount <= 0)
{
    throw new ArgumentOutOfRangeException(nameof(amount));
}
```

`throw`가 실행되면 현재 메서드의 정상 흐름은 즉시 중단됩니다.

## 6. 자주 사용하는 예외

| 예외 | 대표적인 상황 |
|---|---|
| `ArgumentException` | 전달된 인수가 일반적으로 잘못됨 |
| `ArgumentNullException` | null이면 안 되는 인수가 null |
| `ArgumentOutOfRangeException` | 숫자가 허용 범위를 벗어남 |
| `FormatException` | 문자열 형식 변환 실패 |
| `DivideByZeroException` | 정수를 0으로 나눔 |
| `InvalidOperationException` | 현재 객체 상태에서 작업을 수행할 수 없음 |

## 7. nameof

```csharp
throw new ArgumentOutOfRangeException(nameof(amount));
```

`nameof(amount)`는 `amount` 변수의 값이 아니라 이름인 `"amount"`를 반환합니다. 예외 메시지에서 어떤 매개변수가 잘못됐는지 알려줄 때 유용합니다.

값을 검사할 때는 `amount`, 이름을 전달할 때는 `nameof(amount)`를 사용합니다.

## 8. 예외와 bool 반환

잘못된 요청이 일상적으로 발생할 수 있다면 `bool` 반환이 편할 수 있습니다.

```csharp
bool success = account.Withdraw(amount);
```

객체를 정상적으로 만들 수 없거나 호출 규칙을 명백히 위반했다면 예외가 적절할 수 있습니다.

```csharp
if (initialBalance < 0)
{
    throw new ArgumentOutOfRangeException(nameof(initialBalance));
}
```

모든 오류에 무조건 예외를 사용하거나 모든 실패를 `false`로 처리하는 것이 아니라 상황에 따라 선택합니다.

## 9. Parse와 TryParse

```csharp
int number = int.Parse(text);
```

실패하면 예외가 발생합니다.

```csharp
bool success = int.TryParse(text, out int number);
```

실패하면 예외 대신 `false`를 반환합니다. 사용자가 숫자를 잘못 입력하는 일이 흔한 프로그램에서는 `TryParse`가 더 자연스러운 경우가 많습니다.

이번 과제에서는 예외 연습을 위해 일부러 `Parse`와 `try/catch`를 사용합니다.

## 실습 순서

1. Visual Studio에서 `Chapter12_Exceptions.csproj`을 엽니다.
2. `Program.cs`를 실행하며 정상 숫자, 일반 문자, 0을 각각 입력합니다.
3. `LESSON.md`에서 예외별 사용 목적을 확인합니다.
4. `CourseRegistration.cs`의 문제 1~3을 구현합니다.
5. `SafeNumberParser.cs`의 문제 4~5를 구현합니다.
6. `ChapterTest.cs`는 수정하지 않습니다.
7. 빌드 후 모든 정상·실패 출력이 이어서 표시되는지 확인합니다.
