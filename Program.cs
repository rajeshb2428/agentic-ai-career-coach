using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

var apiKey = "API-KEY";
var client = new HttpClient();
client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

SkillGapTool skillTool = new();
JobSearchTool jobSearchTool = new();
StudyPlanTool studyPlanTool = new();
ResumeBuilderTool resumeTool = new();

// ==========================
// STATE (memory of agent)
// ==========================
string context = "";
string goal = "I want to become a backend developer in 3 months";

var state = new AgentState
{
    Goal = "I want to become a backend developer in 3 months",
    CurrentSkills = new List<string> { "C# basics" }
};

int maxSteps = 5;
int step = 0;
bool done = false;

// ==========================
// AGENT LOOP
// ==========================
while (!done && step < maxSteps)
{
    step++;
    var requestBody = new
    {
        model = "gpt-4o-mini",
        messages = new[]
        {
            new 
            { 
                role = "system", 
                content = @"
                    You are an AI Career Coach Agent.

                    Your job is NOT just to answer.

                    You must:
                    1. Understand the user goal
                    2. Create a step-by-step plan
                    3. Decide if a tool is needed
                    4. Respond ONLY in JSON

                    ---

                    AVAILABLE TOOLS:

                    1. SkillGapTool
                    - Use when analyzing current skills vs target job role
                    - Input:
                        {
                        ""currentSkills"": ""string"",
                        ""targetRole"": ""string""
                        }
                    2. StudyPlanTool
                    - Use when creating learning roadmap
                    - Input:
                        { ""skills"": [""string""] }

                    3. ResumeBuilderTool
                    - Use when generating resume content
                    - Input:
                        { ""skills"": [""string""], ""experience"": ""string"" }

                    4. JobSearchTool
                    - Use when suggesting jobs
                    - Input:
                        { ""role"": ""string"", ""skills"": [""string""] }

                    RULES:
                    - You may call ONLY ONE tool per step
                    - Choose the most appropriate tool
                    - If no tool is needed, return ""none""
                    - Never invent tool names
                    - Always return valid JSON

                    ---

                    OUTPUT FORMAT:
                    {
                        ""goal"": ""string"",
                        ""next_action"": ""string"",
                        ""tool"": ""SkillGapTool | StudyPlanTool | ResumeBuilderTool | JobSearchTool | none"",
                        ""tool_input"": {}
                    }" 
            },
              new 
                { 
                    role = "user", 
                    content = JsonConvert.SerializeObject(state)
                }
            // new { role = "user", content = $@"
            //         GOAL:
            //         {goal}

            //         CONTEXT SO FAR:
            //         {context}
            //     " }
        }
    };
    var json = JsonConvert.SerializeObject(requestBody);

    var response = await client.PostAsync(
        "https://api.openai.com/v1/chat/completions",
        new StringContent(json, Encoding.UTF8, "application/json")
    );

    var result = await response.Content.ReadAsStringAsync();

    // Console.WriteLine(result);

    // Parse LLM response properly
    var jsonRes = JObject.Parse(result);

    var content = jsonRes["choices"]?[0]?["message"]?["content"]?.ToString();
    content = content.Replace("```json", "").Replace("```", "").Trim();

    Console.WriteLine($"\n--- STEP {step} LLM OUTPUT ---\n");
    Console.WriteLine(content);

    //Add TOOL EXECUTION LOGIC
    var agent = JsonConvert.DeserializeObject<dynamic>(content);

    string tool = agent.tool;

     // ==========================
    // 2. STOP CONDITION
    // ==========================
    if (tool == "none")
    {
        done = true;
        Console.WriteLine("\n--- FINAL ANSWER ---\n");
        Console.WriteLine(content);
        break;
    }

    // ==========================
    // 3. TOOL EXECUTION
    // ==========================
    object toolResult = null;

    switch (tool)
    {
        case "SkillGapTool":
        {
            var resultTool = skillTool.Execute(
                string.Join(",", state.CurrentSkills),
                state.Goal
            );

            state.MissingSkills = resultTool.MissingSkills;
            state.LastTool = tool;
            break;
        }

        case "StudyPlanTool":
        {
            var resultTool = studyPlanTool.Execute(state.MissingSkills);

            state.LearningPlan = resultTool.Plan;
            state.LastTool = tool;
            break;
        }

        case "ResumeBuilderTool":
        {
            var resultTool = resumeTool.Execute(
                state.MissingSkills,
                "Fresher"
            );

            state.ResumeSummary = resultTool.Summary;
            state.LastTool = tool;
            break;
        }

        case "JobSearchTool":
        {
            var resultTool = jobSearchTool.Execute(
                state.Goal,
                state.MissingSkills
            );

            state.JobSuggestions = resultTool.Jobs;
            state.LastTool = tool;
            break;
        }
    }
    // if (tool == "SkillGapTool")
    // {
    //     string skills = agent.tool_input.currentSkills;
    //     string role = agent.tool_input.targetRole;

    //     toolResult = skillTool.Execute(skills, role);

    //     Console.WriteLine("\n--- TOOL RESULT ---\n");
    //     Console.WriteLine(JsonConvert.SerializeObject(toolResult, Formatting.Indented));
    // }
     // ==========================
    // 4. UPDATE MEMORY (CRITICAL)
    // ==========================
    context += $@"
    [
    STEP: {step}
    TOOL: {tool}
    LLM_OUTPUT: {content}
    TOOL_RESULT: {JsonConvert.SerializeObject(toolResult)}
    ]
    ";
}