namespace CSharpSkillAssessment.Assessment;

public sealed record Question(
    int Number,
    string Category,
    string Prompt,
    IReadOnlyList<string> Choices,
    int CorrectChoice,
    int Points,
    string Explanation);
