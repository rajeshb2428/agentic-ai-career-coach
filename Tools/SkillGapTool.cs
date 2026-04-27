public class SkillGapResult
{
    public List<string> MissingSkills { get; set; }
}

public class SkillGapTool
{
    public SkillGapResult Execute(string currentSkills, string targetRole)
    {
        return new SkillGapResult
        {
            MissingSkills = new List<string>
            {
                "ASP.NET Core",
                "System Design",
                "Microservices"
            }
        };
    }
}