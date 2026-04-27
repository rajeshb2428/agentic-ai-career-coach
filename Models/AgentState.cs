public class AgentState
{
    public string Goal { get; set; }

    public List<string> CurrentSkills { get; set; } = new();

    public List<string> MissingSkills { get; set; } = new();

    public List<string> LearningPlan { get; set; } = new();

    public string ResumeSummary { get; set; }

    public List<string> JobSuggestions { get; set; } = new();

    public string LastTool { get; set; }
}