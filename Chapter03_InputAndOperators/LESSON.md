# 챕터 3 — 연산자와 사용자 입력

## 이번 챕터의 목표

1. C#으로 기본 계산하기
2. 정수 나눗셈과 나머지 이해하기
3. `Console.ReadLine`으로 사용자 입력받기
4. `int.TryParse`로 문자열을 정수로 변환하기

## 1. 산술 연산자

```csharp
int a = 10;
int b = 3;

Console.WriteLine(a + b); // 13
Console.WriteLine(a - b); // 7
Console.WriteLine(a * b); // 30
Console.WriteLine(a / b); // 3
Console.WriteLine(a % b); // 1
```

| 연산자 | 의미 |
|---|---|
| `+` | 더하기 |
| `-` | 빼기 |
| `*` | 곱하기 |
| `/` | 나누기 |
| `%` | 나머지 |

## 2. 정수 나눗셈

두 숫자가 모두 `int`이면 결과도 정수입니다.

```csharp
Console.WriteLine(7 / 2);
```

결과는 `3.5`가 아니라 `3`입니다. 정수에는 소수 부분을 담을 수 없어 소수점 이하가 버려집니다.

숫자 중 하나가 소수 자료형이면 소수 결과가 나옵니다.

```csharp
Console.WriteLine(7.0 / 2); // 3.5
```

## 3. 사용자 입력

```csharp
Console.Write("이름: ");
string? name = Console.ReadLine();
Console.WriteLine($"안녕하세요, {name}님!");
```

`Console.ReadLine()`은 사용자가 Enter를 누를 때까지 기다렸다가 입력한 내용을 문자열로 가져옵니다.

`Console.Write`는 출력 후 줄을 바꾸지 않고, `Console.WriteLine`은 줄을 바꿉니다.

## 4. 입력값을 숫자로 변환

`Console.ReadLine()`의 결과는 항상 문자열입니다. 숫자 계산을 하려면 변환해야 합니다.

```csharp
string? input = Console.ReadLine();
bool success = int.TryParse(input, out int number);
```

- 변환에 성공하면 `success`는 `true`
- 변환에 실패하면 `success`는 `false`
- 성공한 숫자는 `number`에 저장

지금은 올바른 숫자가 입력된다고 가정합니다. 잘못된 입력을 처리하는 방법은 조건문 챕터에서 배웁니다.

## 실습 순서

1. Visual Studio에서 `Chapter03_InputAndOperators.csproj`을 엽니다.
2. `Program.cs`를 `Ctrl+F5`로 실행하고 이름과 나이를 입력합니다.
3. 숫자 대신 글자도 입력해 `TryParse` 결과가 어떻게 달라지는지 확인합니다.
4. `ChapterTest.cs`의 문제 5개를 풉니다.
5. 저장한 뒤 강사에게 검토를 요청합니다.
