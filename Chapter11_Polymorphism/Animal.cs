namespace Chapter11_Polymorphism;

// 완성된 상속과 다형성 예제입니다.
public class Animal
{
    public string Name { get; }

    public Animal(string name)
    {
        Name = name;
    }

    public void Introduce()
    {
        Console.WriteLine($"이름: {Name}");
    }

    public virtual void Speak()
    {
        Console.WriteLine("동물이 소리를 냅니다.");
    }
}

public class Dog : Animal
{
    public Dog(string name) : base(name)
    {
    }

    public override void Speak()
    {
        Console.WriteLine("멍멍!");
    }
}

public class Cat : Animal
{
    public Cat(string name) : base(name)
    {
    }

    public override void Speak()
    {
        Console.WriteLine("야옹!");
    }
}
