# 메서드 전달·대리자·콜백 학습 로드맵

이 주제는 한 번에 끝내지 않고 기초, 응용, 심화의 세 단계로 반복 학습합니다.

## 1단계 — 대리자 기초

### 학습 목표

- `Add(10, 20)`은 지금 실행하는 호출임을 이해한다.
- `Add`는 나중에 호출할 수 있는 메서드 자체를 가리킨다는 것을 이해한다.
- 단순한 상황에서는 직접 호출하는 것이 더 적절함을 판단한다.
- `Action`과 `Func`에 메서드를 저장하고 실행할 수 있다.
- 대리자의 제네릭 자리를 보고 필요한 메서드 형태를 해석할 수 있다.

### Action과 Func의 핵심 차이

`Action`은 반환값이 없는 `void` 메서드를 저장합니다.

```csharp
void PrintName(string name)
{
    Console.WriteLine(name);
}

Action<string> printer = PrintName;
```

`Action<string>`의 `string`은 메서드가 받을 매개변수의 자료형입니다.

```text
Action<string>
       └─ 첫 번째 매개변수: string
```

매개변수가 두 개라면 제네릭 자리도 두 개입니다.

```csharp
void PrintProfile(string name, int age)
{
    Console.WriteLine($"{name}, {age}세");
}

Action<string, int> printProfile = PrintProfile;
```

```text
Action<string, int>
       │       └─ 두 번째 매개변수: int
       └───────── 첫 번째 매개변수: string
```

`Func`는 반환값이 있는 메서드를 저장합니다. **마지막 제네릭 자리는 항상 반환 자료형**입니다.

```csharp
int Add(int first, int second)
{
    return first + second;
}

Func<int, int, int> operation = Add;
```

`int`가 세 번 나오는 이유는 `Add`에 정수 매개변수 두 개와 정수 반환값 하나가 있기 때문입니다.

```text
Func<int, int, int>
     │    │    └─ 반환값: int
     │    └────── 두 번째 매개변수: int
     └─────────── 첫 번째 매개변수: int
```

즉, 다음 메서드 모양과 정확히 대응합니다.

```text
int Add(int first, int second)
│       │          │
│       │          └─ Func의 두 번째 int
│       └──────────── Func의 첫 번째 int
└──────────────────── Func의 마지막 int
```

`Func`는 제네릭 자리가 하나만 있어도 그 자리가 반환 자료형입니다.

```csharp
string GetGrade()
{
    return "A";
}

Func<string> gradeProvider = GetGrade;
```

```text
Func<string>
     └─ 반환값: string

매개변수: 없음
```

서로 다른 자료형도 사용할 수 있습니다.

```csharp
bool IsLongerThan(string text, int length)
{
    return text.Length > length;
}

Func<string, int, bool> checker = IsLongerThan;
```

```text
Func<string, int, bool>
     │       │    └─ 반환값: bool
     │       └────── 두 번째 매개변수: int
     └────────────── 첫 번째 매개변수: string
```

기억할 규칙은 다음과 같습니다.

```text
Action<입력, 입력, ...>           → 반환값 없음(void)
Func<입력, 입력, ..., 마지막 결과> → 마지막 자리만 반환값
```

### 강의 예제

```csharp
int Add(int first, int second)
{
    return first + second;
}

Func<int, int, int> operation = Add;
int result = operation(10, 20);
```

### 기초 실습

1. 인사 메서드를 `Action`에 저장한 뒤 나중에 실행한다.
2. 두 숫자를 더하는 메서드를 `Func<int, int, int>`에 저장한다.
3. 사용자 선택에 따라 `Add` 또는 `Subtract`를 변수에 저장한다.
4. 전달받은 `Action`을 세 번 실행하는 메서드를 작성한다.
5. 주어진 메서드에 맞는 `Action` 또는 `Func` 자료형을 직접 작성한다.
6. 주어진 `Action` 또는 `Func` 선언을 보고 호환되는 메서드를 작성한다.
7. 일부러 자료형이 맞지 않는 메서드를 연결하고 컴파일 오류의 원인을 설명한다.

### 확인 질문

- 메서드 이름 뒤의 `()`는 어떤 역할을 하는가?
- `Action action = SayHello;`에서 인사가 즉시 출력되지 않는 이유는?
- 직접 호출이 더 단순한 상황에서 굳이 대리자를 사용하면 어떤 단점이 있는가?
- `Func<int, int, int>`에서 마지막 `int`만 특별한 이유는 무엇인가?
- `Func<string>`에는 매개변수가 몇 개이고 반환값은 무엇인가?
- `Action<string, int>`와 호환되는 메서드는 어떤 모양인가?

## 2단계 — 콜백 응용

### 학습 목표

- 메서드를 다른 메서드의 매개변수로 전달할 수 있다.
- 작업을 수행하는 코드와 작업의 종류를 분리할 수 있다.
- 특정 작업이 끝난 뒤 콜백을 실행할 수 있다.

### 응용 실습

```csharp
void ProcessNumbers(
    int[] numbers,
    Action<int> operation)
{
    foreach (int number in numbers)
    {
        operation(number);
    }
}
```

다음 작업을 각각 전달합니다.

- 모든 숫자 출력
- 각 숫자의 제곱 출력
- 짝수만 출력

추가 실습:

1. 계산기에서 실행할 연산을 사용자가 선택하게 한다.
2. 파일 저장을 흉내 낸 뒤 완료 메시지 콜백을 실행한다.
3. 직접 호출 버전과 콜백 버전을 모두 작성하고 차이를 설명한다.

## 3단계 — 이벤트와 심화 설계

### 학습 목표

- 람다 표현식으로 짧은 동작을 전달한다.
- 이벤트 발행자와 구독자의 관계를 이해한다.
- 한 사건에 여러 처리 메서드를 연결한다.
- 콜백이 유용한 상황과 불필요한 상황을 구분한다.

### 심화 주제

- `Action`, `Func`, 사용자 정의 대리자
- 메서드 그룹과 람다 표현식
- 멀티캐스트 대리자
- 대리자와 `event`의 차이
- `event` 선언과 이벤트 발행
- `+=`를 이용한 이벤트 구독
- `-=`를 이용한 이벤트 구독 해제
- 이벤트를 선언한 객체만 이벤트를 발행할 수 있는 이유
- `EventHandler`와 `EventHandler<TEventArgs>`
- `sender`와 이벤트 데이터의 역할
- 버튼 클릭 같은 GUI 이벤트
- 비동기 작업 완료 후 처리
- 구독 해제와 메모리 관리 기초

### Event 학습 예제

이벤트를 발생시키는 객체를 **발행자**, 이벤트가 발생했을 때 실행할 메서드를 등록하는 객체를 **구독자**라고 합니다.

```csharp
public class Alarm
{
    public event Action? Ring;

    public void Start()
    {
        Console.WriteLine("알람 발생");
        Ring?.Invoke();
    }
}
```

이벤트를 구독합니다.

```csharp
void WakeUp()
{
    Console.WriteLine("일어납니다.");
}

Alarm alarm = new Alarm();
alarm.Ring += WakeUp;
alarm.Start();
```

필요하면 구독을 해제합니다.

```csharp
alarm.Ring -= WakeUp;
```

학습 과정에서는 다음 차이를 직접 비교합니다.

```text
직접 호출       → 호출하는 코드가 실행할 메서드를 직접 알고 있음
콜백 전달       → 다른 코드에 나중에 실행할 작업을 맡김
event 구독      → 사건이 발생하면 등록된 여러 구독자에게 알림
```

### 심화 프로젝트

`다운로드 작업 관리자`를 콘솔 프로그램으로 구현합니다.

- 다운로드 시작과 완료 상태를 객체로 관리
- 진행 상황 이벤트 발행
- 콘솔 출력기와 기록기를 이벤트에 각각 구독
- 완료 후 실행할 작업을 콜백으로 전달
- 동기 실행 후 비동기 실행으로 확장

## 학습 완료 기준

- 직접 호출과 메서드 전달의 차이를 자신의 말로 설명할 수 있다.
- `Action`과 `Func`의 자료형을 메서드 형태에 맞게 선택할 수 있다.
- `Func<T1, T2, TResult>`에서 입력과 반환 자리를 정확히 구분할 수 있다.
- 메서드 선언을 보고 호환되는 `Action` 또는 `Func` 형식을 작성할 수 있다.
- 메서드를 선택하고, 전달하고, 나중에 실행할 수 있다.
- 콜백을 사용하지 않아도 되는 단순한 상황을 구분할 수 있다.
- 이벤트를 선언하고 구독·발행·구독 해제할 수 있다.
- 대리자와 `event`가 사용 권한 면에서 어떻게 다른지 설명할 수 있다.
- 이벤트 발행자와 구독자를 분리해 작은 프로그램을 만들 수 있다.
