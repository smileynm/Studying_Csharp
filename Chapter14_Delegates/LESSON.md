# 챕터 14 — 대리자 기초

## 이번 챕터의 목표

1. method 호출과 method 전달의 차이를 설명하기
2. method group을 `Action`과 `Func`에 저장하기
3. 대리자 형식에서 매개변수와 반환형을 구분하기
4. 실행할 method를 선택하고 나중에 호출하기
5. callback을 매개변수로 받아 실행하기
6. LINQ lambda와 대리자의 관계 이해하기

## 1. method 호출과 method 전달

다음 두 표현은 의미가 다릅니다.

```csharp
SayHello();
SayHello;
```

- `SayHello()`는 method를 지금 호출합니다.
- `SayHello`는 method 자체를 가리키는 method group입니다.

method group은 단독 문장으로 사용할 수 없으며, 호환되는 대리자 변수에 저장하거나 다른 method에 전달해야 합니다.

```csharp
void SayHello()
{
    Console.WriteLine("안녕하세요");
}

Action action = SayHello;
```

대입하는 시점에는 `SayHello`가 실행되지 않습니다. 다음처럼 대리자를 호출할 때 실행됩니다.

```csharp
action();
```

## 2. 대리자란?

대리자는 나중에 호출할 method를 보관하는 자료형입니다. 저장하려는 method의 매개변수와 반환형이 대리자 형식과 일치해야 합니다.

```text
일반 변수 → 값을 저장
대리자 변수 → 호출할 method를 저장
```

대리자를 사용하면 지금 실행할 동작을 고정하지 않고, 실행할 동작을 선택하거나 다른 code로부터 전달받을 수 있습니다.

## 3. Action

`Action`은 반환값이 `void`인 method를 저장합니다.

```csharp
void PrintDone()
{
    Console.WriteLine("완료");
}

Action action = PrintDone;
action();
```

매개변수가 있다면 `Action<T>`의 제네릭 자리에 순서대로 적습니다.

```csharp
void PrintProfile(string name, int age)
{
    Console.WriteLine($"{name}, {age}세");
}

Action<string, int> printer = PrintProfile;
printer("마른비", 20);
```

```text
Action<string, int>
       │       └─ 두 번째 매개변수: int
       └───────── 첫 번째 매개변수: string

반환형: void
```

`Action`의 모든 제네릭 자리는 매개변수입니다.

## 4. Func

`Func`는 반환값이 있는 method를 저장합니다. 마지막 제네릭 자리는 항상 반환형입니다.

```csharp
int Add(int first, int second)
{
    return first + second;
}

Func<int, int, int> operation = Add;
int result = operation(10, 20);
```

```text
Func<int, int, int>
     │    │    └─ 반환형: int
     │    └────── 두 번째 매개변수: int
     └─────────── 첫 번째 매개변수: int
```

제네릭 자리가 하나뿐인 `Func<string>`은 매개변수가 없고 `string`을 반환하는 method를 저장합니다.

```csharp
string GetGrade()
{
    return "A";
}

Func<string> gradeProvider = GetGrade;
```

## 5. 호환되는 method 판단하기

다음 선언을 보면 method의 모양을 거꾸로 만들 수 있어야 합니다.

| 대리자 형식 | 호환되는 method 형태 |
|---|---|
| `Action` | 매개변수 없음, `void` 반환 |
| `Action<string>` | `string` 하나를 받고 `void` 반환 |
| `Action<string, int>` | `string`, `int`를 받고 `void` 반환 |
| `Func<int>` | 매개변수 없이 `int` 반환 |
| `Func<string, bool>` | `string` 하나를 받고 `bool` 반환 |
| `Func<int, int, int>` | `int` 두 개를 받고 `int` 반환 |

매개변수 개수, 순서, 자료형 또는 반환형이 다르면 대입할 수 없습니다.

## 6. 실행할 method 선택하기

같은 대리자 형식과 호환되는 method라면 실행 전에 선택할 수 있습니다.

```csharp
int Add(int a, int b) => a + b;
int Subtract(int a, int b) => a - b;

Func<int, int, int> operation;

if (useAddition)
{
    operation = Add;
}
else
{
    operation = Subtract;
}

int result = operation(10, 3);
```

호출하는 쪽은 선택된 method가 `Add`인지 `Subtract`인지 확인할 필요 없이 동일하게 `operation(10, 3)`을 호출합니다.

## 7. callback

다른 method에 나중에 실행할 method를 전달한 것을 callback이라고 부릅니다.

```csharp
void RunTask(Action task)
{
    Console.WriteLine("시작");
    task();
    Console.WriteLine("종료");
}
```

호출하는 쪽에서 실제 작업을 전달합니다.

```csharp
void SaveData()
{
    Console.WriteLine("저장 중");
}

RunTask(SaveData);
```

실행 순서는 다음과 같습니다.

```text
RunTask 호출
→ "시작" 출력
→ 전달받은 SaveData 호출
→ "저장 중" 출력
→ "종료" 출력
```

callback은 작업 종류를 호출하는 code 밖에서 결정하거나, 작업이 끝난 뒤 실행할 동작을 전달할 때 유용합니다. 단순히 한 번 직접 호출하면 되는 상황에서는 대리자를 사용하는 것이 오히려 복잡할 수 있습니다.

## 8. lambda와 대리자

이름 있는 method 대신 lambda를 대리자에 저장할 수 있습니다.

```csharp
Func<int, int> square = number => number * number;
Action<string> printer = text => Console.WriteLine(text);
```

lambda의 왼쪽은 매개변수이고 오른쪽은 실행할 식입니다.

```text
number => number * number
│         └─ 반환할 int 식
└─────────── 입력받는 int 매개변수
```

## 9. LINQ와 연결하기

이전 챕터에서 사용한 `Where`의 lambda도 조건을 판단하는 method를 전달한 것입니다.

```csharp
List<int> positives = numbers
    .Where(number => number > 0)
    .ToList();
```

`Where`는 각 `int`를 받아 `bool`을 반환하는 조건을 필요로 합니다. 이를 대리자 형식으로 표현하면 `Func<int, bool>`입니다.

이름 있는 method도 전달할 수 있습니다.

```csharp
bool IsPositive(int number)
{
    return number > 0;
}

List<int> positives = numbers.Where(IsPositive).ToList();
```

```text
lambda 전달: number => number > 0
method 전달: IsPositive
공통 형태:   int 입력 → bool 반환
```

## 10. 실습 문제

[DelegateExercises.cs](DelegateExercises.cs)의 문제 1~6을 구현합니다.

1. `Action<string>`을 만들어 반환하기
2. `Func<int, int, int>`을 만들어 반환하기
3. 조건에 따라 실행할 method 선택하기
4. 전달받은 `Action`을 지정된 횟수만큼 실행하기
5. 전달받은 `Func<int, int>`로 값 변환하기
6. 작업 실행 후 완료 callback 실행하기

`NotImplementedException`은 아직 구현되지 않았음을 명시하는 code입니다. 각 문제를 구현할 때 해당 `throw`를 제거합니다.

## 실습 순서

1. `Program.cs`의 예제를 실행합니다.
2. `Action`과 `Func`의 제네릭 자리를 직접 읽어 봅니다.
3. `DelegateExercises.cs`를 문제 1부터 순서대로 구현합니다.
4. 구현을 마치면 `Program.cs`의 `ChapterTest.Run()` 주석을 해제합니다.
5. `ChapterTest.cs`는 수정하지 않습니다.
6. build와 실행 결과를 강사와 함께 검토합니다.

## 예상 출력

```text
[문제 1: Action<string>]
안녕하세요

[문제 2: Func<int, int, int>]
12

[문제 3: 실행할 method 선택]
13
7

[문제 4: callback 반복 실행]
3

[문제 5: Func로 값 변환]
36

[문제 6: 완료 callback]
작업 → 완료
```

## 완료 전 확인표

- `Method()`와 `Method`의 차이를 설명할 수 있는가?
- `Action`의 모든 제네릭 자리가 매개변수임을 이해했는가?
- `Func`의 마지막 제네릭 자리가 반환형임을 이해했는가?
- 대리자와 method의 매개변수 및 반환형이 일치하는가?
- callback의 실행 시점을 호출받은 method가 결정한다는 점을 이해했는가?
- LINQ lambda를 호환되는 이름 있는 method로 바꿀 수 있는가?
