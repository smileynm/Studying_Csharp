# 챕터 6 — 배열과 List

## 이번 챕터의 목표

1. 여러 값을 배열에 저장하기
2. 인덱스로 원하는 요소 가져오기
3. `foreach`로 모든 요소 순회하기
4. `List<T>`에 요소를 추가하고 삭제하기
5. 컬렉션의 합계, 평균, 최댓값 계산하기

## 1. 배열

배열은 같은 자료형의 여러 값을 저장합니다.

```csharp
int[] scores = { 80, 95, 70 };
```

- `int[]`: 정수 배열이라는 자료형
- `scores`: 배열 변수 이름
- `{ 80, 95, 70 }`: 배열에 들어 있는 요소

배열의 크기는 만든 뒤에 바꿀 수 없습니다.

## 2. 인덱스

배열의 위치 번호를 인덱스라고 하며 **0부터 시작**합니다.

```csharp
Console.WriteLine(scores[0]); // 80
Console.WriteLine(scores[1]); // 95
Console.WriteLine(scores[2]); // 70
```

마지막 요소의 인덱스는 `배열 길이 - 1`입니다.

```csharp
Console.WriteLine(scores[scores.Length - 1]);
```

존재하지 않는 인덱스를 사용하면 실행 중 오류가 발생합니다.

## 3. foreach

`foreach`는 컬렉션의 요소를 처음부터 끝까지 하나씩 꺼냅니다.

```csharp
foreach (int score in scores)
{
    Console.WriteLine(score);
}
```

`score`에는 반복할 때마다 현재 요소가 들어갑니다.

## 4. List<T>

`List<T>`는 요소를 자유롭게 추가하거나 삭제할 수 있는 컬렉션입니다.

```csharp
List<string> names = new List<string>();

names.Add("철수");
names.Add("영희");
names.Remove("철수");
```

`<string>`은 이 리스트가 문자열을 저장한다는 뜻입니다.

처음부터 값을 넣을 수도 있습니다.

```csharp
List<string> names = new List<string> { "철수", "영희" };
```

## 5. 배열과 List 비교

| 구분 | 배열 | `List<T>` |
|---|---|---|
| 크기 변경 | 불가능 | 가능 |
| 요소 개수 | `Length` | `Count` |
| 인덱스 사용 | 가능 | 가능 |
| 요소 추가·삭제 | 직접 불가능 | `Add`, `Remove` |

## 6. 합계와 평균

```csharp
int[] numbers = { 10, 20, 30 };
int sum = 0;

foreach (int number in numbers)
{
    sum += number;
}

double average = (double)sum / numbers.Length;
```

`(double)sum`은 계산 전에 `sum`을 `double`로 변환합니다. 이 변환이 없으면 정수 나눗셈이 될 수 있습니다.

## 7. 최댓값 찾기

```csharp
int[] numbers = { 10, 30, 20 };
int max = numbers[0];

foreach (int number in numbers)
{
    if (number > max)
    {
        max = number;
    }
}
```

현재 값이 지금까지의 최댓값보다 클 때 `max`를 교체합니다.

## 실습 순서

1. Visual Studio에서 `Chapter06_Collections.csproj`을 엽니다.
2. `Program.cs`를 실행해 배열과 리스트의 변화를 확인합니다.
3. `LESSON.md`에서 `Length`와 `Count`의 차이를 확인합니다.
4. `ChapterTest.cs`의 문제 6개를 풉니다.
5. 저장한 뒤 강사에게 검토를 요청합니다.
