using CSharpSkillAssessment.Assessment;

Console.OutputEncoding = System.Text.Encoding.UTF8;

try
{
    var command = args.FirstOrDefault()?.ToLowerInvariant();

    switch (command)
    {
        case "--grade":
            AssessmentRunner.Grade();
            break;
        case "--self-test":
            Environment.ExitCode = SelfTest.Run() ? 0 : 1;
            break;
        case "--help":
            AssessmentRunner.ShowHelp();
            break;
        default:
            AssessmentRunner.RunQuiz();
            break;
    }
}
catch (Exception exception)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"\n예상하지 못한 오류가 발생했습니다: {exception.Message}");
    Console.ResetColor();
    Environment.ExitCode = 1;
}
