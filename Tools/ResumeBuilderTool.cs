public class ResumeResult
{
    public string Summary { get; set; }
}

public class ResumeBuilderTool
{
    public ResumeResult Execute(List<string> skills, string experience)
    {
        return new ResumeResult
        {
            Summary = $"Backend developer skilled in {string.Join(", ", skills)} with {experience} experience."
        };
    }
}