namespace Chapter12_Exceptions;

// 예외를 발생시키는 연습입니다.
public class CourseRegistration
{
    public string StudentName { get; }
    public int Seats { get; private set; }

    // 문제 1
    // studentName이 null, 빈 문자열 또는 공백이면 ArgumentException을 발생시키세요.
    // seats가 1보다 작으면 ArgumentOutOfRangeException을 발생시키세요.
    // 값이 정상이면 두 속성에 저장하세요.
    public CourseRegistration(string? studentName, int seats)
    {
        // TODO
        if (string.IsNullOrWhiteSpace(studentName))
            throw new ArgumentException(nameof(studentName));
        if (seats < 1)
            throw new ArgumentOutOfRangeException(nameof(seats));
        StudentName = studentName;
        Seats = seats;
    }

    // 문제 2
    // amount가 1보다 작으면 ArgumentOutOfRangeException을 발생시키세요.
    // 정상이면 Seats에 amount를 더하세요.
    public void AddSeats(int amount)
    {
        // TODO
        if (amount < 1)
            throw new ArgumentOutOfRangeException(nameof(amount));
        Seats += amount;
    }

    // 문제 3
    // amount가 1보다 작거나 현재 Seats보다 크면
    // ArgumentOutOfRangeException을 발생시키세요.
    // 정상이면 Seats에서 amount를 빼세요.
    public void CancelSeats(int amount)
    {
        // TODO
        if (amount < 1 || amount > Seats)
            throw new ArgumentOutOfRangeException(nameof(amount));
        Seats -= amount;
    }
}
