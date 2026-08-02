using Chapter11_Polymorphism;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== C# 챕터 11: 상속, 인터페이스, 다형성 ===");
Console.WriteLine();

List<Animal> animals = new List<Animal>
{
    new Dog("초코"),
    new Cat("나비")
};

foreach (Animal animal in animals)
{
    animal.Introduce();
    animal.Speak();
}

Console.WriteLine();
Console.WriteLine("=== 내가 작성한 챕터 테스트 실행 ===");
ChapterTest.Run();
