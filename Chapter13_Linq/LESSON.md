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

### Where의 입력값과 반환값

`Where`를 이해할 때는 "조건에 맞는 값만 남긴다"는 동작뿐 아니라 반환 자료형도 함께 확인해야 합니다.

```text
입력:  여러 요소로 구성된 데이터
조건:  각 요소를 받아 bool을 반환하는 람다식
출력:  조건을 통과한 여러 요소로 구성된 IEnumerable<T>
```

예를 들어 다음 코드에서 `number` 하나의 자료형은 `int`이지만, `Where` 전체의 결과는 `IEnumerable<int>`입니다.

```csharp
IEnumerable<int> positiveNumbers =
    numbers.Where(number => number > 0);
```

```text
number                              → int 하나
number > 0                          → bool 하나
numbers.Where(number => number > 0) → IEnumerable<int>, 즉 int 여러 개
```

따라서 `Where` 결과를 `int`, `double`, `decimal` 같은 숫자 하나에 바로 대입할 수 없습니다. 숫자 하나가 필요하다면 필터링한 결과에 `Sum`, `Average`, `Count` 같은 집계 연산을 추가해야 합니다.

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

### Select 전후의 자료형

`Select`는 요소의 개수를 하나로 줄이는 메서드가 아닙니다. 각 요소를 다른 값으로 바꾼 새로운 시퀀스를 반환합니다.

```csharp
IEnumerable<int> lengths =
    names.Select(name => name.Length);
```

```text
입력 요소 하나: string
람다식 결과:   int
전체 결과:      IEnumerable<int>
```

입력은 여러 `string`이고 출력은 여러 `int`입니다. `Select` 안의 람다식이 반환하는 자료형이 결과 시퀀스의 요소 자료형이 됩니다.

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

### 연결된 LINQ를 읽는 방법

LINQ가 여러 줄 연결되어 있으면 한 번에 해석하지 말고 각 단계의 결과를 적어 봅니다.

```csharp
int total = numbers
    .Where(number => number > 0)
    .Select(number => number * 2)
    .Sum();
```

```text
numbers                              → 여러 int
Where(number => number > 0)          → 양수인 int 여러 개
Select(number => number * 2)         → 두 배로 변환된 int 여러 개
Sum()                                → 모든 값을 더한 int 하나
```

중요한 구분은 다음과 같습니다.

| 메서드 | 역할 | 결과의 형태 |
|---|---|---|
| `Where` | 조건에 맞는 요소 선택 | 여러 요소 |
| `Select` | 각 요소를 다른 값으로 변환 | 여러 요소 |
| `OrderBy` | 요소 정렬 | 여러 요소 |
| `ToList` | 결과를 `List<T>`로 확정 | 여러 요소 |
| `Sum` | 값을 모두 더함 | 값 하나 |
| `Average` | 평균 계산 | 값 하나 |
| `FirstOrDefault` | 첫 번째 요소 검색 | 요소 하나 또는 기본값 |

왼쪽 변수의 자료형과 마지막 LINQ 메서드의 반환형이 맞아야 합니다. 예를 들어 마지막 단계가 `Where`라면 결과는 여전히 여러 요소이고, 마지막 단계가 `Sum`이라면 결과는 숫자 하나입니다.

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

### Sum을 사용하는 두 가지 형태

숫자 시퀀스는 매개변수 없이 합산할 수 있습니다.

```csharp
List<int> scores = new List<int> { 80, 90, 100 };
int total = scores.Sum();
```

객체 시퀀스는 어떤 숫자를 합산할지 람다식으로 알려줄 수 있습니다.

```csharp
decimal totalPrice =
    products.Sum(product => product.Price);
```

이때 람다식은 각 `Product` 하나를 받아 합산할 숫자 하나를 반환합니다.

```text
product                 → Product 하나
product.Price           → decimal 하나
products.Sum(...)       → 최종 decimal 하나
```

계산식도 사용할 수 있습니다.

```csharp
int totalLength =
    names.Sum(name => name.Length);
```

`Sum`은 각 이름을 길이로 바꿔 생각한 뒤 그 길이를 모두 더합니다. 별도의 `Select`를 먼저 사용하지 않아도 됩니다.

다음 두 코드는 같은 결과를 만듭니다.

```csharp
int totalLength1 = names
    .Select(name => name.Length)
    .Sum();

int totalLength2 = names
    .Sum(name => name.Length);
```

첫 번째 형태는 "변환 후 합산"이라는 중간 과정이 눈에 잘 보이고, 두 번째 형태는 같은 의도를 짧게 표현합니다.

### 필터링과 집계 조합

일부 요소만 대상으로 합계를 구할 때는 먼저 `Where`로 대상을 선택하고, 이어서 `Sum`으로 숫자 하나를 만듭니다.

```csharp
int totalOfLargeNumbers = numbers
    .Where(number => number >= 10)
    .Sum(number => number);
```

이를 단계별 변수로 분리하면 반환 자료형을 더 쉽게 확인할 수 있습니다.

```csharp
IEnumerable<int> largeNumbers =
    numbers.Where(number => number >= 10);

int totalOfLargeNumbers =
    largeNumbers.Sum(number => number);
```

`Where`가 만든 것은 아직 여러 값이고, `Sum`을 호출한 뒤에야 숫자 하나가 됩니다.

숫자 시퀀스가 비어 있으면 `Sum`은 숫자 자료형의 `0`을 반환합니다. 따라서 조건을 통과한 요소가 하나도 없는 경우에도 합계를 구할 수 있습니다.

### 문제 5를 풀기 위한 사고 순서

정답 코드를 바로 만들기보다 다음 질문을 순서대로 답해 봅니다.

1. 메서드의 반환 자료형은 무엇인가?
2. `products`의 요소 하나는 어떤 자료형인가?
3. 재고가 있는 상품을 판별하는 조건은 무엇인가?
4. 상품 하나가 합계에 제공해야 하는 숫자는 어떤 계산으로 얻는가?
5. 여러 계산 결과를 숫자 하나로 만드는 LINQ 메서드는 무엇인가?

각 단계의 예상 형태는 다음과 같습니다.

```text
원본 상품들
→ 조건을 통과한 상품들
→ 각 상품에서 계산한 decimal 값들
→ 최종 decimal 하나
```

작성한 식의 마지막 결과가 `IEnumerable<Product>`인지 `decimal`인지 확인하면 현재 오류의 원인을 스스로 판별할 수 있습니다.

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
- 연결된 각 LINQ 메서드의 결과가 여러 요소인지 값 하나인지 구분했는가?
- 메서드의 반환 자료형과 마지막 LINQ 연산의 반환형이 일치하는가?
