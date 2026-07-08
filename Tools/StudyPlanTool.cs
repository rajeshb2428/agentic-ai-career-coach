public class StudyPlanResult
{
    public List<string> Plan { get; set; }
}

public class StudyPlanTool : ITool
{
    // public StudyPlanResult Execute(List<string> skills)
    // {
    //     return new StudyPlanResult
    //     {
    //         Plan = skills.Select(s => $"Learn {s} in depth").ToList()
    //     };
    // }
    public string Name => "StudyPlanTool";

    public object Execute(AgentState state)
    {
        return new StudyPlanResult
        {
            Plan = state.MissingSkills.Select(s => $"Learn {s} in depth").ToList()
        };
    }
}