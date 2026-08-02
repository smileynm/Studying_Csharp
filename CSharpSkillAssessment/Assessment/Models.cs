namespace CSharpSkillAssessment.Assessment;

public sealed class QuizSession
{
    public string Name { get; set; } = "";
    public DateTime StartedAt { get; set; }
    public DateTime CompletedAt { get; set; }
    public List<QuizAnswer> Answers { get; set; } = new();
}

public sealed class QuizAnswer
{
    public int QuestionNumber { get; set; }
    public int SelectedChoice { get; set; }
    public bool IsCorrect { get; set; }
    public int EarnedPoints { get; set; }
}

public sealed class AssessmentReport
{
    public string Name { get; set; } = "";
    public DateTime GradedAt { get; set; }
    public int QuizScore { get; set; }
    public int CodingScore { get; set; }
    public int TotalScore { get; set; }
    public string Level { get; set; } = "";
    public Dictionary<string, int> CategoryScores { get; set; } = new();
    public List<string> CodingChecks { get; set; } = new();
    public List<string> Recommendations { get; set; } = new();
}
