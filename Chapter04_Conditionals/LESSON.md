# 챕터 4 — 조건문

## 이번 챕터의 목표

1. 비교 결과에 따라 다른 코드 실행하기
2. `if`, `else if`, `else` 사용하기
3. 비교 연산자와 논리 연산자 사용하기
4. `TryParse` 실패를 안전하게 처리하기

## 1. if와 else

```csharp
int age = 20;

if (age >= 19)
{
    Console.WriteLine("성인입니다.");
}
else
{
    Console.WriteLine("미성년자입니다.");
}
```

`if`의 괄호 안 조건이 `true`이면 첫 번째 중괄호가 실행됩니다. 조건이 `false`이면 `else`의 중괄호가 실행됩니다.

## 2. 비교 연산자

| 연산자 | 의미 |
|---|---|
| `==` | 같다 |
| `!=` | 다르다 |
| `>` | 크다 |
| `<` | 작다 |
| `>=` | 크거나 같다 |
| `<=` | 작거나 같다 |

같은지 비교할 때는 `=`가 아니라 `==`를 사용합니다.

```csharp
int number = 10;

if (number == 10)
{
    Console.WriteLine("10입니다.");
}
```

`=`는 값을 저장하고, `==`는 두 값이 같은지 비교합니다.

## 3. else if

여러 조건을 차례로 확인할 수 있습니다.

```csharp
int score = 85;

if (score >= 90)
{
    Console.WriteLine("A");
}
else if (score >= 80)
{
    Console.WriteLine("B");
}
else
{
    Console.WriteLine("C");
}
```

위에서부터 검사하며, 처음으로 참이 된 한 부분만 실행됩니다. 따라서 점수 조건은 높은 점수부터 검사하는 것이 중요합니다.

## 4. 논리 연산자

| 연산자 | 의미 |
|---|---|
| `&&` | 두 조건이 모두 참 |
| `||` | 두 조건 중 하나 이상 참 |
| `!` | 참과 거짓을 반대로 변경 |

```csharp
bool hasTicket = true;
bool isOpen = true;

if (hasTicket && isOpen)
{
    Console.WriteLine("입장 가능");
}
```

## 5. TryParse와 조건문

`TryParse`가 반환하는 `bool` 값을 `if`에서 바로 사용할 수 있습니다.

```csharp
string? input = Console.ReadLine();

if (int.TryParse(input, out int number))
{
    Console.WriteLine($"변환 성공: {number}");
}
else
{
    Console.WriteLine("숫자가 아닙니다.");
}
```

변환에 성공한 경우에만 `number`로 계산하면 잘못된 입력을 안전하게 처리할 수 있습니다.

## 실습 순서

1. Visual Studio에서 `Chapter04_Conditionals.csproj`을 엽니다.
2. `LESSON.md`와 `Program.cs`의 예제를 비교합니다.
3. `Ctrl+F5`로 실행하고 정수와 일반 문자를 각각 입력해 봅니다.
4. `ChapterTest.cs`의 문제 5개를 풉니다.
5. 여러 값으로 실행해 각 조건의 양쪽 결과를 확인합니다.
6. 저장한 뒤 강사에게 검토를 요청합니다.
