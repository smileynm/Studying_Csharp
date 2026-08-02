using Chapter09_Classes;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== C# 챕터 9: 클래스와 객체 ===");
Console.WriteLine();

Student firstStudent = new Student("마른비", 80);
Student secondStudent = new Student("홍길동", 95);

firstStudent.Introduce();
secondStudent.Introduce();

firstStudent.AddScore(10);
Console.WriteLine($"{firstStudent.Name}의 변경된 점수: {firstStudent.Score}");

Console.WriteLine();
Console.WriteLine("=== 내가 작성한 챕터 테스트 실행 ===");
ChapterTest.Run();
