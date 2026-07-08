public class JobSearchResult
{
    public List<string> Jobs { get; set; }
}

public class JobSearchTool : ITool
{
    public string Name => "JobSearchTool";

    public object Execute(AgentState state)
    {
        return new JobSearchResult
        {
            Jobs = new List<string>
            {
                "Junior Backend Developer",
                "C# API Developer",
                "Software Engineer Intern"
            }
        };
    }
}