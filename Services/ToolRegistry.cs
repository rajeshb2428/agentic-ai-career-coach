public class ToolRegistry
{
    private readonly Dictionary<string, ITool> _tools;

    public ToolRegistry()
    {
        _tools = new Dictionary<string, ITool>
        {
            { "SkillGapTool", new SkillGapTool() },
            { "StudyPlanTool", new StudyPlanTool() },
            { "ResumeBuilderTool", new ResumeBuilderTool() },
            { "JobSearchTool", new JobSearchTool() }
        };
    }

    public ITool GetTool(string toolName)
    {
        if (_tools.TryGetValue(toolName, out var tool))
            return tool;

        return null;
    }
}