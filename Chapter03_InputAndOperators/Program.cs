Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== C# 챕터 3: 연산자와 사용자 입력 ===");
Console.WriteLine();

int firstNumber = 10;
int secondNumber = 3;

Console.WriteLine("[예제 1] 사칙연산");
Console.WriteLine($"더하기: {firstNumber + secondNumber}");
Console.WriteLine($"빼기: {firstNumber - secondNumber}");
Console.WriteLine($"곱하기: {firstNumber * secondNumber}");
Console.WriteLine($"정수 나누기: {firstNumber / secondNumber}");
Console.WriteLine($"나머지: {firstNumber % secondNumber}");
Console.WriteLine();

Console.WriteLine("[예제 2] 사용자 입력");
Console.Write("이름을 입력하세요: ");
string? name = Console.ReadLine();
Console.WriteLine($"안녕하세요, {name}님!");
Console.WriteLine();

Console.WriteLine("[예제 3] 문자열을 정수로 변환");
Console.Write("나이를 숫자로 입력하세요: ");
string? ageText = Console.ReadLine();

bool conversionSucceeded = int.TryParse(ageText, out int age);
Console.WriteLine($"변환 성공 여부: {conversionSucceeded}");
Console.WriteLine($"변환된 나이: {age}");
Console.WriteLine();

Console.WriteLine("강의 예제 실행이 끝났습니다.");
Console.WriteLine();
Console.WriteLine("=== 내가 작성한 챕터 테스트 실행 ===");
Chapter03_InputAndOperators.ChapterTest.Run();
