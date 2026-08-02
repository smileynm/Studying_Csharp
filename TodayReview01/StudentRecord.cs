namespace TodayReview01;

// 오늘의 종합 복습 과제입니다.
// TODO를 구현하되 클래스명과 공개된 멤버 이름은 변경하지 마세요.
public class StudentRecord
{
    // 문제 1
    // Name은 생성 후 읽기만 가능하게, Scores는 외부에서 읽을 수 있게 선언되어 있습니다.
    public string Name { get; }
    public List<int> Scores { get; } = new List<int>();

    // 문제 2
    // 전달받은 name을 Name 속성에 저장하세요.
    public StudentRecord(string name)
    {
        // TODO
        Name = name;
    }

    // 문제 3
    // 전달받은 score를 Scores 리스트에 추가하세요.
    public void AddScore(int score)
    {
        // TODO
        Scores.Add(score);
    }

    // 문제 4
    // 점수가 없으면 0을 반환하세요.
    // 점수가 있으면 반복문으로 합계를 구한 뒤 평균을 반환하세요.
    public double CalculateAverage()
    {
        // TODO
        if (Scores.Count == 0)
            return 0;
        else
        {
            double sum = 0;
            foreach (var score in Scores)
            {
                sum += score;
            }
            return sum / Scores.Count;
        }
    }

    // 문제 5
    // CalculateAverage를 호출해 평균에 따른 등급을 반환하세요.
    // 90 이상: "A", 80 이상: "B", 70 이상: "C", 나머지: "D"
    public string GetGrade()
    {
        // TODO
        double avg = CalculateAverage();
        if (avg >= 90)
            return "A";
        else if (avg >= 80)
            return "B";
        else if (avg >= 70)
            return "C";
        else
            return "D";
    }

    // 문제 6
    // 다음 내용을 출력하세요.
    // 학생: (이름)
    // 입력된 점수 개수: (개수)
    // 점수 목록: 각 점수를 foreach로 한 줄씩 출력
    // 평균: (평균)
    // 등급: (등급)
    public void PrintSummary()
    {
        // TODO
        Console.WriteLine($"학생: {Name}");
        Console.WriteLine($"입력된 점수 개수: {Scores.Count}");
        foreach (var score in Scores)
        {
            Console.WriteLine($"점수 목록: {score}");
        }
        Console.WriteLine($"평균: {CalculateAverage()}");
        Console.WriteLine($"등급: {GetGrade()}");
        // 혹시, GetGrade 도 되고, GetGrade() 도 되는 것 같은데, 둘 다 허용되는거 맞아?
    }
}
