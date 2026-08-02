namespace Chapter09_Classes;

public class Student
{
    public string Name { get; set; }
    public int Score { get; set; }

    public Student(string name, int score)
    {
        Name = name;
        Score = score;
    }

    public void Introduce()
    {
        Console.WriteLine($"이름: {Name}, 점수: {Score}");
    }

    public void AddScore(int amount)
    {
        Score += amount;
    }
}
