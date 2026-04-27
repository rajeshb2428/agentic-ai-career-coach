public class JobSearchResult
{
    public List<string> Jobs { get; set; }
}

public class JobSearchTool
{
    public JobSearchResult Execute(string role, List<string> skills)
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