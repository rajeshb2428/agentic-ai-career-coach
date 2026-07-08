public class AgentState
{
    public string Goal { get; set; }

    public List<string> CurrentSkills { get; set; } = new();

    public List<string> MissingSkills { get; set; } = new();

    public List<string> LearningPlan { get; set; } = new();

    public string ResumeSummary { get; set; }

    public List<string> JobSuggestions { get; set; } = new();

    public string Experience { get; set; }

    public string LastTool { get; set; }

    // Workflow flags

    public bool SkillGapCompleted { get; set; }

    public bool StudyPlanCompleted { get; set; }

    public bool ResumeCompleted { get; set; }

    public bool JobSearchCompleted { get; set; }
}