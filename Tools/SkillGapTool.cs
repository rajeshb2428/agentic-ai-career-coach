public class SkillGapResult
{
    public List<string> MissingSkills { get; set; }
}

public class SkillGapTool : ITool
{
    // public SkillGapResult Execute(string currentSkills, string targetRole)
    // {
    //     return new SkillGapResult
    //     {
    //         MissingSkills = new List<string>
    //         {
    //             "ASP.NET Core",
    //             "System Design",
    //             "Microservices"
    //         }
    //     };
    // }
    public string Name => "SkillGapTool";
    public object Execute(AgentState state)
    {
        return new SkillGapResult
        {
            MissingSkills =
            [
                "ASP.NET Core",
                "System Design",
                "Microservices"
            ]
        };
    }
}