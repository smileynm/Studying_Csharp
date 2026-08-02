using Chapter10_Encapsulation;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== C# 챕터 10: 캡슐화와 유효성 검사 ===");
Console.WriteLine();

BankAccount account = new BankAccount("마른비", 10000m);

Console.WriteLine($"소유자: {account.Owner}");
Console.WriteLine($"초기 잔액: {account.Balance}원");

Console.WriteLine($"5000원 입금 성공: {account.Deposit(5000m)}");
Console.WriteLine($"3000원 출금 성공: {account.Withdraw(3000m)}");
Console.WriteLine($"잘못된 출금 성공: {account.Withdraw(50000m)}");
Console.WriteLine($"최종 잔액: {account.Balance}원");

Console.WriteLine();
Console.WriteLine("=== 내가 작성한 챕터 테스트 실행 ===");
ChapterTest.Run();
