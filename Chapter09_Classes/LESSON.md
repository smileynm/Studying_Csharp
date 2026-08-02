# 챕터 9 — 클래스와 객체

## 이번 챕터의 목표

1. 클래스와 객체의 차이 이해하기
2. 속성으로 객체의 데이터 표현하기
3. 생성자로 처음 상태 설정하기
4. 객체의 메서드 작성하고 호출하기
5. 하나의 클래스로 여러 객체 만들기

## 1. 클래스와 객체

클래스는 객체를 만들기 위한 설계도입니다.

```csharp
public class Student
{
    public string Name { get; set; }
    public int Score { get; set; }
}
```

`Student` 클래스는 학생이 이름과 점수를 가진다는 구조를 정의합니다.

클래스를 이용해 실제 객체를 만듭니다.

```csharp
Student first = new Student();
Student second = new Student();
```

`first`와 `second`는 같은 설계도로 만들었지만 서로 다른 객체입니다. 한 객체의 값을 변경해도 다른 객체에는 영향을 주지 않습니다.

## 2. 속성

```csharp
public string Name { get; set; }
public int Score { get; set; }
```

- `get`: 속성의 값을 읽을 수 있음
- `set`: 속성에 값을 저장할 수 있음
- `public`: 클래스 바깥에서도 사용할 수 있음

```csharp
student.Name = "마른비";
Console.WriteLine(student.Name);
```

## 3. 생성자

생성자는 객체가 만들어질 때 처음 한 번 실행됩니다.

```csharp
public class Student
{
    public string Name { get; set; }
    public int Score { get; set; }

    public Student(string name, int score)
    {
        Name = name;
        Score = score;
    }
}
```

생성자의 이름은 클래스 이름과 같고 반환 자료형을 작성하지 않습니다.

```csharp
Student student = new Student("마른비", 80);
```

`new`는 새로운 객체를 만든다는 뜻입니다.

## 4. 클래스의 메서드

클래스 안에 객체의 행동을 나타내는 메서드를 작성할 수 있습니다.

```csharp
public void Introduce()
{
    Console.WriteLine($"이름: {Name}, 점수: {Score}");
}

public void AddScore(int amount)
{
    Score += amount;
}
```

객체를 통해 호출합니다.

```csharp
student.Introduce();
student.AddScore(10);
```

`AddScore`는 호출된 객체 자신의 `Score`를 변경합니다.

## 5. this

매개변수와 속성의 이름이 같다면 `this`로 현재 객체의 속성을 구분할 수 있습니다.

```csharp
public Student(string name)
{
    this.Name = name;
}
```

C#에서는 대개 속성을 대문자로, 매개변수를 소문자로 작성하므로 다음처럼 `this`를 생략할 수도 있습니다.

```csharp
Name = name;
```

## 6. 클래스 파일

보통 클래스 하나를 별도의 `.cs` 파일에 작성합니다.

```text
Program.cs
Student.cs
Product.cs
```

파일이 나뉘어 있어도 같은 프로젝트와 네임스페이스 안의 클래스는 함께 사용할 수 있습니다.

## 실습 순서

1. Visual Studio에서 `Chapter09_Classes.csproj`을 엽니다.
2. `Student.cs`와 `Program.cs`를 비교하며 객체 생성 과정을 확인합니다.
3. `Ctrl+F5`로 완성된 `Student` 예제를 실행합니다.
4. `Product.cs`의 문제 5개를 구현합니다.
5. `ChapterTest.cs`는 수정하지 않고 다시 실행합니다.
6. 출력값을 직접 계산한 결과와 비교합니다.
7. 저장한 뒤 강사에게 검토를 요청합니다.
