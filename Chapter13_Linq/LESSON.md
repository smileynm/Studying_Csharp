# 챕터 13 — LINQ 기초

## 이번 챕터의 목표

1. LINQ가 무엇인지 이해하기
2. 람다식의 기본 형태 읽기
3. `Where`로 원하는 요소만 선택하기
4. `Select`로 요소를 다른 값으로 변환하기
5. `OrderBy`로 정렬하기
6. `Sum`, `Average`, `FirstOrDefault` 사용하기

## 1. LINQ란?

LINQ는 배열이나 `List<T>` 같은 데이터에서 검색, 변환, 정렬, 집계를 편리하게 수행하는 기능입니다.

반복문으로 짝수를 찾으면 다음과 같습니다.

```csharp
List<int> evens = new List<int>();

foreach (int number in numbers)
{
    if (number % 2 == 0)
    {
        evens.Add(number);
    }
}
```

LINQ를 사용하면 데이터에 원하는 조건을 직접 표현할 수 있습니다.

```csharp
List<int> evens = numbers
    .Where(number => number % 2 == 0)
    .ToList();
```

둘은 같은 결과를 만듭니다.

## 2. 람다식

다음 부분을 람다식이라고 합니다.

```csharp
number => number % 2 == 0
```

다음처럼 읽을 수 있습니다.

```text
number를 받아서
number가 짝수인지 계산한다
```

일반 메서드로 표현하면 비슷한 모습입니다.

```csharp
bool IsEven(int number)
{
    return number % 2 == 0;
}
```

람다식은 짧은 동작을 LINQ 메서드에 바로 전달할 때 유용합니다.

## 3. Where

`Where`는 조건을 만족하는 모든 요소를 선택합니다.

```csharp
IEnumerable<int> result =
    numbers.Where(number => number > 5);
```

`Where`의 결과는 숫자 하나가 아니라 여러 요소로 구성된 시퀀스입니다. 첫 번째 요소 하나만 반환하지 않습니다.

`List<int>`가 필요하면 마지막에 `ToList()`를 호출합니다.

```csharp
List<int> result = numbers
    .Where(number => number > 5)
    .ToList();
```

## 4. Select

`Select`는 각 요소를 새로운 값으로 변환합니다.

```csharp
List<int> squares = numbers
    .Select(number => number * number)
    .ToList();
```

문자열도 변환할 수 있습니다.

```csharp
List<string> upperNames = names
    .Select(name => name.ToUpper())
    .ToList();
```

`Where`는 요소를 고르고, `Select`는 요소의 모양을 바꾼다는 차이가 있습니다.

## 5. 정렬

오름차순:

```csharp
List<int> sorted = numbers
    .OrderBy(number => number)
    .ToList();
```

내림차순:

```csharp
List<int> descending = numbers
    .OrderByDescending(number => number)
    .ToList();
```

객체의 특정 속성을 기준으로 정렬할 수 있습니다.

```csharp
List<Product> productsByPrice = products
    .OrderBy(product => product.Price)
    .ToList();
```

기존 리스트 자체를 바꾸지 않고 정렬된 새 결과를 만듭니다.

## 6. LINQ 연결

여러 작업을 순서대로 연결할 수 있습니다.

```csharp
List<int> result = numbers
    .Where(number => number > 5)
    .OrderBy(number => number)
    .ToList();
```

실행 흐름:

```text
5보다 큰 값 선택
→ 선택된 값을 오름차순 정렬
→ List<int>로 변환
```

각 줄의 결과가 다음 줄의 입력이 됩니다.

## 7. Sum과 Average

```csharp
int total = numbers.Sum();
double average = numbers.Average();
```

객체에서 계산할 값도 지정할 수 있습니다.

```csharp
decimal totalPrice =
    products.Sum(product => product.Price);
```

```csharp
decimal inventoryValue =
    products.Sum(product => product.Price * product.Stock);
```

## 8. FirstOrDefault

조건에 맞는 첫 번째 요소 하나를 찾습니다.

```csharp
Product? product = products
    .FirstOrDefault(product => product.Name == "마우스");
```

찾으면 해당 객체를 반환하고, 참조 형식에서 찾지 못하면 `null`을 반환합니다. 따라서 결과 자료형에 `?`를 붙입니다.

```csharp
if (product is not null)
{
    Console.WriteLine(product.Name);
}
```

`First`는 찾지 못하면 예외가 발생하지만 `FirstOrDefault`는 기본값을 반환한다는 차이가 있습니다.

## 9. 지연 실행

`Where`와 `Select`는 보통 결과가 실제로 필요해질 때 데이터를 처리합니다.

```csharp
IEnumerable<int> query =
    numbers.Where(number => number > 5);
```

이 시점에는 조건을 정의한 것입니다. `foreach`, `ToList`, `Sum`처럼 결과가 필요할 때 실제로 처리됩니다.

처리 결과를 현재 시점의 리스트로 확정하고 싶다면 `ToList()`를 사용합니다.

## 10. LINQ를 사용할 때의 원칙

LINQ가 항상 반복문보다 좋은 것은 아닙니다.

- 데이터 선택, 변환, 정렬, 집계: LINQ가 읽기 쉬운 경우가 많음
- 복잡한 상태 변경이나 여러 단계의 명령: 반복문이 더 명확할 수 있음
- 짧게 만드는 것보다 의도가 잘 보이는 것이 중요

## 실습 순서

1. Visual Studio에서 `Chapter13_Linq.csproj`을 엽니다.
2. `Program.cs`의 LINQ 결과를 실행해 확인합니다.
3. 반복문 방식과 LINQ 방식을 비교합니다.
4. `LinqExercises.cs`의 문제 1~6을 구현합니다.
5. 모든 과제 메서드에서는 `for`와 `foreach`를 사용하지 않습니다.
6. `ChapterTest.cs`는 수정하지 않습니다.
7. 저장한 뒤 강사에게 검토를 요청합니다.

## 완료 전 확인표

- `Where`가 여러 요소를 반환한다는 점을 이해했는가?
- `Where`와 `Select`의 차이를 설명할 수 있는가?
- LINQ 결과를 `List<T>`로 만들 때 `ToList()`를 사용했는가?
- 오름차순과 내림차순 메서드를 구분했는가?
- 찾지 못할 수 있는 결과를 `Product?`로 처리했는가?
