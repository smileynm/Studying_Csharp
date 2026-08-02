# 챕터 7 — 메서드

## 이번 챕터의 목표

1. 메서드를 사용하는 이유 이해하기
2. 메서드를 선언하고 호출하기
3. 매개변수로 값 전달하기
4. `return`으로 결과 반환하기
5. 변수의 사용 범위 이해하기

## 1. 메서드가 필요한 이유

메서드는 특정 작업을 하나의 이름으로 묶은 코드입니다.

```csharp
void PrintGreeting()
{
    Console.WriteLine("안녕하세요!");
}
```

다음과 같이 이름을 작성해서 호출합니다.

```csharp
PrintGreeting();
```

같은 코드를 여러 번 작성하지 않아도 되고, 코드의 목적도 쉽게 알 수 있습니다.

## 2. void

`void`는 실행한 뒤 호출한 곳에 돌려주는 값이 없다는 뜻입니다.

```csharp
void PrintWarning()
{
    Console.WriteLine("주의하세요!");
}
```

화면 출력처럼 작업 자체가 목적인 경우에 사용할 수 있습니다.

## 3. 매개변수

메서드가 작업에 필요한 값을 전달받을 수 있습니다.

```csharp
void PrintName(string name)
{
    Console.WriteLine($"이름: {name}");
}

PrintName("마른비");
PrintName("홍길동");
```

`string name`이 매개변수입니다. 호출할 때 전달한 값에 따라 같은 메서드가 다르게 동작합니다.

## 4. 반환값과 return

계산한 결과를 호출한 곳으로 돌려줄 수 있습니다.

```csharp
int Add(int first, int second)
{
    return first + second;
}

int result = Add(10, 20);
Console.WriteLine(result);
```

메서드 앞의 `int`는 반환하는 값의 자료형입니다. `return` 뒤의 값도 그 자료형과 맞아야 합니다.

## 5. 조건에 따른 반환

```csharp
bool IsEven(int number)
{
    if (number % 2 == 0)
    {
        return true;
    }

    return false;
}
```

`return`이 실행되면 메서드는 즉시 끝납니다. 따라서 짝수일 때 반환한 뒤에는 `else` 없이도 홀수 결과를 반환할 수 있습니다.

조건식 자체가 `bool`이므로 다음처럼 줄일 수도 있습니다.

```csharp
bool IsEven(int number)
{
    return number % 2 == 0;
}
```

## 6. 변수의 범위

중괄호 안에서 선언한 변수는 일반적으로 그 중괄호 안에서만 사용할 수 있습니다.

```csharp
int Add(int first, int second)
{
    int result = first + second;
    return result;
}
```

여기서 `first`, `second`, `result`는 `Add` 메서드 바깥에서 직접 사용할 수 없습니다.

서로 다른 메서드에서 같은 변수 이름을 사용해도 각각 별개의 변수입니다.

## 7. 메서드 작성 순서

메서드를 작성할 때 다음 네 가지를 먼저 확인하세요.

1. 메서드의 이름은 무엇인가?
2. 어떤 값을 전달받는가?
3. 어떤 작업을 하는가?
4. 어떤 값을 반환하는가? 반환값이 없다면 `void`인가?

## 실습 순서

1. Visual Studio에서 `Chapter07_Methods.csproj`을 엽니다.
2. `Program.cs`에서 메서드 선언과 호출 부분을 찾아봅니다.
3. `LESSON.md`를 읽고 각 예제를 실행합니다.
4. `ChapterTest.cs`의 메서드 6개를 구현합니다.
5. `Run` 메서드의 호출 코드는 변경하지 않고 출력 결과를 확인합니다.
6. 저장한 뒤 강사에게 검토를 요청합니다.
