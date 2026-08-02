# 오늘의 종합 복습 — 챕터 1~9

## 오늘 익힌 전체 흐름

C# 콘솔 프로그램은 다음과 같은 흐름으로 구성할 수 있습니다.

```text
사용자 입력
→ 문자열을 필요한 자료형으로 변환
→ 조건문으로 입력 검사
→ 배열이나 List에 값 저장
→ 반복문과 메서드로 계산
→ 클래스의 객체에 상태 보관
→ 결과 출력
```

이번 복습 프로젝트에서는 이 흐름을 이용해 학생 한 명의 점수를 관리합니다.

## 챕터별 핵심

### 1. 출력과 실행 순서

```csharp
Console.WriteLine("출력 후 줄 바꿈");
Console.Write("줄을 바꾸지 않고 출력");
```

코드는 기본적으로 위에서 아래로 실행됩니다. `//` 뒤의 코드는 주석이므로 실행되지 않습니다.

### 2. 변수와 자료형

```csharp
string name = "마른비";
int score = 90;
double average = 85.5;
bool passed = true;
decimal price = 12000m;
```

변수는 값을 보관하는 이름 붙은 공간입니다. 변수의 자료형과 저장할 값의 자료형이 맞아야 합니다.

### 3. 연산자와 입력

```csharp
string? input = Console.ReadLine();
bool success = int.TryParse(input, out int number);
```

`TryParse`의 반환값은 변환 성공 여부이고, 실제 변환된 숫자는 `out` 변수에 들어갑니다.

```csharp
int quotient = 7 / 2;  // 3
int remainder = 7 % 2; // 1
```

### 4. 조건문

```csharp
if (score >= 90)
{
    Console.WriteLine("A");
}
else
{
    Console.WriteLine("A가 아님");
}
```

- `&&`: 두 조건이 모두 참
- `||`: 하나 이상의 조건이 참
- `==`: 같은지 비교
- `=`: 값 저장

### 5. 반복문

```csharp
for (int i = 1; i <= 5; i++)
{
    Console.WriteLine(i);
}
```

반복문에서는 시작값, 계속할 조건, 증감식을 모두 확인해야 합니다. 계산 결과를 반복 후 사용한다면 합계 변수는 반복문 밖에 선언합니다.

### 6. 배열과 List

```csharp
int[] fixedNumbers = { 10, 20, 30 };

List<int> numbers = new List<int>();
numbers.Add(10);
```

- 배열 요소 개수: `Length`
- 리스트 요소 개수: `Count`
- 배열은 크기가 고정
- 리스트는 요소 추가와 삭제 가능

### 7. 메서드

```csharp
int Add(int first, int second)
{
    return first + second;
}
```

메서드를 작성할 때 이름, 매개변수, 작업, 반환값을 먼저 확인합니다. `return`이 실행되면 메서드는 즉시 끝납니다.

### 8. 문자열

```csharp
string text = " Hello ";
string normalized = text.Trim().ToLower();
```

자주 사용하는 기능:

- `Length`
- 문자열 인덱스
- `Contains`
- `Trim`
- `ToLower`, `ToUpper`
- `Split`
- `IsNullOrWhiteSpace`

### 9. 클래스와 객체

클래스는 객체의 데이터와 행동을 함께 정의하는 설계도입니다.

```csharp
public class Student
{
    public string Name { get; set; }

    public Student(string name)
    {
        Name = name;
    }
}
```

`new Student("마른비")`를 실행하면 실제 객체가 만들어지고 생성자가 초기 상태를 설정합니다.

## 오늘 발견한 주의점

1. 문제의 요구사항을 마지막 문장까지 읽기
2. 값을 계산한 것과 출력한 것을 구분하기
3. `TryParse`의 `bool` 결과와 변환된 숫자를 구분하기
4. `while`은 첫 실행 전에도 조건을 검사한다는 점 기억하기
5. 반복문 안의 코드는 반복 횟수만큼 실행됨
6. `string?` 값을 `List<string>`에 넣기 전에 null 확인하기
7. 빌드 성공만으로 요구사항을 모두 만족했다고 판단하지 않기

## 종합 과제

`StudentRecord.cs`의 TODO를 구현합니다. 이 과제에는 다음 내용이 모두 들어 있습니다.

- 클래스와 객체
- 속성과 생성자
- `List<int>`
- 메서드와 반환값
- 조건문
- 반복문
- 평균 계산
- 문자열 보간과 출력

`Program.cs`는 수정하지 않습니다. 실행하면서 다음 경우를 확인하세요.

1. 정상적인 이름과 점수 세 개 입력
2. 점수 중 하나에 일반 문자 입력
3. 빈 이름 입력
4. 서로 다른 점수를 넣어 A, B, C, D 등급 확인

## 완료 기준

- 빌드 경고 0개, 오류 0개
- 이름과 점수가 객체에 저장됨
- 입력된 점수 개수가 정확함
- 평균이 정수 나눗셈으로 잘리지 않음
- 평균에 맞는 등급이 출력됨
- 잘못된 숫자 입력에도 프로그램이 종료되지 않음
