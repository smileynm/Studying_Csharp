# 챕터 8 — 문자열 처리

## 이번 챕터의 목표

1. 문자열의 길이와 각 문자에 접근하기
2. 문자열에 특정 내용이 포함됐는지 확인하기
3. 대소문자, 공백, 일부 문자열 변경하기
4. 문자열을 여러 조각으로 나누기
5. 반복문으로 문자열의 문자를 검사하기

## 1. Length와 인덱스

```csharp
string text = "Hello";

Console.WriteLine(text.Length); // 5
Console.WriteLine(text[0]);     // H
Console.WriteLine(text[4]);     // o
```

문자열도 배열처럼 인덱스가 0부터 시작합니다. `text[0]`의 자료형은 문자열인 `string`이 아니라 문자 하나인 `char`입니다.

## 2. Contains

```csharp
string text = "I like CSharp";
bool result = text.Contains("CSharp");
```

포함되어 있으면 `true`, 없으면 `false`입니다. 기본적으로 대소문자를 구분합니다.

## 3. 대소문자와 공백 처리

```csharp
string name = "  MaReunBi  ";

string lower = name.ToLower();
string upper = name.ToUpper();
string trimmed = name.Trim();
```

- `ToLower`: 영문자를 소문자로 변경
- `ToUpper`: 영문자를 대문자로 변경
- `Trim`: 문자열 앞뒤의 공백 제거

이 메서드들은 기존 문자열을 직접 바꾸지 않고 새로운 문자열을 반환합니다.

```csharp
string normalized = name.Trim().ToLower();
```

위처럼 반환된 문자열에 다음 메서드를 연달아 호출할 수도 있습니다.

## 4. Replace

```csharp
string message = "나는 Java를 공부한다.";
string changed = message.Replace("Java", "C#");
```

`changed`에는 `"나는 C#을 공부한다."`가 저장됩니다.

## 5. Split

```csharp
string text = "사과,바나나,포도";
string[] fruits = text.Split(',');
```

문자열을 쉼표 기준으로 나누어 문자열 배열을 만듭니다.

```csharp
foreach (string fruit in fruits)
{
    Console.WriteLine(fruit);
}
```

공백을 기준으로 나누려면 다음과 같이 사용합니다.

```csharp
string[] words = text.Split(' ');
```

## 6. 문자열의 모든 문자 검사

문자열은 `foreach`로 문자 하나씩 확인할 수 있습니다.

```csharp
string text = "Hello";

foreach (char character in text)
{
    Console.WriteLine(character);
}
```

여러 값 중 하나와 같은지 검사할 때는 `||`를 사용할 수 있습니다.

```csharp
if (character == 'a' || character == 'e')
{
    // a 또는 e인 경우
}
```

대문자까지 쉽게 처리하려면 먼저 전체 문자열을 `ToLower()`로 바꾼 뒤 검사할 수 있습니다.

## 7. 빈 문자열 확인

```csharp
string text = "";

if (text.Length == 0)
{
    Console.WriteLine("빈 문자열입니다.");
}
```

다음 방법도 사용할 수 있습니다.

```csharp
if (string.IsNullOrEmpty(text))
{
    Console.WriteLine("null이거나 빈 문자열입니다.");
}
```

## 실습 순서

1. Visual Studio에서 `Chapter08_Strings.csproj`을 엽니다.
2. `Program.cs`를 실행해 각 문자열 메서드의 결과를 확인합니다.
3. `ChapterTest.cs`의 메서드 6개를 구현합니다.
4. 기존 `Run` 호출 코드는 변경하지 않습니다.
5. 저장한 뒤 강사에게 검토를 요청합니다.
