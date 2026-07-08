public class ResumeResult
{
    public string Summary { get; set; }
}

public class ResumeBuilderTool : ITool
{
    public string Name => "ResumeBuilderTool";

    // public ResumeResult Execute(List<string> skills, string experience)
    // {
    //     return new ResumeResult
    //     {
    //         Summary = $"Backend developer skilled in {string.Join(", ", skills)} with {experience} experience."
    //     };
    // }
    public object Execute(AgentState state)
    {
        return new ResumeResult
        {
            Summary = $"Backend developer skilled in {string.Join(", ", state.MissingSkills)} with {state.Experience} experience."
        };
    }
}