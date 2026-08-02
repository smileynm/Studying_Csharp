# 챕터 5 — 반복문

## 이번 챕터의 목표

1. `for`로 정해진 횟수만큼 반복하기
2. `while`로 조건이 참인 동안 반복하기
3. 반복하면서 합계 계산하기
4. `break`와 `continue`로 반복 흐름 제어하기

## 1. for 반복문

```csharp
for (int i = 1; i <= 3; i++)
{
    Console.WriteLine(i);
}
```

`for`의 괄호는 세 부분으로 나뉩니다.

```text
for (시작; 계속할 조건; 반복 후 변화)
```

- `int i = 1`: 처음 한 번만 실행
- `i <= 3`: 반복 전에 검사
- `i++`: 한 번 반복한 뒤 실행

위 코드는 `1`, `2`, `3`을 출력합니다.

`i++`는 `i = i + 1`과 같은 의미입니다. `i--`는 1을 감소시킵니다.

## 2. 원하는 간격으로 증가

```csharp
for (int i = 2; i <= 10; i += 2)
{
    Console.WriteLine(i);
}
```

`i += 2`는 `i = i + 2`와 같으므로 2씩 증가합니다.

## 3. 반복하면서 합계 계산

```csharp
int sum = 0;

for (int i = 1; i <= 5; i++)
{
    sum += i;
}

Console.WriteLine(sum);
```

`sum`은 반복이 끝난 뒤에도 사용해야 하므로 반복문 바깥에서 선언합니다.

## 4. while 반복문

```csharp
int count = 3;

while (count > 0)
{
    Console.WriteLine(count);
    count--;
}
```

`while`은 조건이 참인 동안 계속 실행됩니다. 조건에 사용하는 값을 변화시키지 않으면 무한 반복될 수 있으므로 주의해야 합니다.

## 5. break와 continue

`break`는 반복문을 즉시 종료합니다.

```csharp
if (number == 5)
{
    break;
}
```

`continue`는 현재 한 번의 실행만 건너뛰고 다음 반복으로 이동합니다.

```csharp
if (number == 3)
{
    continue;
}
```

## 실습 순서

1. Visual Studio에서 `Chapter05_Loops.csproj`을 엽니다.
2. `Program.cs`의 각 반복문을 실행해 출력 순서를 확인합니다.
3. 시작값, 조건식, 증가식을 하나씩 바꾸어 봅니다.
4. `ChapterTest.cs`의 문제 6개를 풉니다.
5. 무한 반복이 생기면 Visual Studio의 정지 버튼으로 종료하고 조건과 증감식을 확인합니다.
6. 저장한 뒤 강사에게 검토를 요청합니다.
