Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== C# 챕터 2: 변수와 자료형 ===");
Console.WriteLine();

// 변수는 값을 보관하는 이름 붙은 상자와 같습니다.
string name = "마른비";
int age = 20;
double height = 170.5;
bool isLearningCSharp = true;

Console.WriteLine("[예제 1] 변수에 저장한 값 출력");
Console.WriteLine(name);
Console.WriteLine(age);
Console.WriteLine(height);
Console.WriteLine(isLearningCSharp);
Console.WriteLine();

// 문자열 보간을 사용하면 문장 안에 변수 값을 넣을 수 있습니다.
Console.WriteLine("[예제 2] 문자열 보간");
Console.WriteLine($"이름은 {name}이고, 나이는 {age}세입니다.");
Console.WriteLine();

// 변수의 값은 나중에 변경할 수 있습니다.
Console.WriteLine("[예제 3] 변수 값 변경");
int score = 70;
Console.WriteLine($"변경 전 점수: {score}");
score = 85;
Console.WriteLine($"변경 후 점수: {score}");
Console.WriteLine();

// decimal 숫자 뒤에는 m을 붙입니다.
decimal price = 12500.50m;
char grade = 'A';

Console.WriteLine("[예제 4] decimal과 char");
Console.WriteLine($"가격: {price}원");
Console.WriteLine($"등급: {grade}");
Console.WriteLine();

Console.WriteLine("강의 예제 실행이 끝났습니다.");
Console.WriteLine("LESSON.md를 읽은 뒤 ChapterTest.cs의 문제를 풀어보세요.");
