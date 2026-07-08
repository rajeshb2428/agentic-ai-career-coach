public class AgentStateUpdater
{
    public void Update(AgentState state, object result)
    {
        switch (result)
        {
            case SkillGapResult skillGap:

                state.MissingSkills = skillGap.MissingSkills;
                    state.SkillGapCompleted = true;

                state.LastTool = "SkillGapTool";
                break;

            case StudyPlanResult studyPlan:

                state.LearningPlan = studyPlan.Plan;
                    state.StudyPlanCompleted = true;

                state.LastTool = "StudyPlanTool";
                break;

            case ResumeResult resume:

                state.ResumeSummary = resume.Summary;
                    state.ResumeCompleted = true;

                state.LastTool = "ResumeBuilderTool";
                break;

            case JobSearchResult jobs:

                state.JobSuggestions = jobs.Jobs;
                    state.JobSearchCompleted = true;

                state.LastTool = "JobSearchTool";
                break;
        }
    }
}