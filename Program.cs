using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

var apiKey = "";
var client = new HttpClient();
client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

// SkillGapTool skillTool = new();
// JobSearchTool jobSearchTool = new();
// StudyPlanTool studyPlanTool = new();
// ResumeBuilderTool resumeTool = new();
AgentStateUpdater agentStateUpdater = new();
ToolRegistry registry = new();

// ==========================
// STATE (memory of agent)
// ==========================
string context = "";
string goal = "I want to become a backend developer in 3 months";

var state = new AgentState
{
    Goal = "I want to become a backend developer in 3 months",
    CurrentSkills = new List<string> { "C# basics" },
    Experience = "Fresher"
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

Your goal is to help the user achieve their career objective.

You receive the current AgentState as input.

The AgentState is updated automatically after every tool execution.

AVAILABLE TOOLS

1. SkillGapTool
Purpose:
Identify missing skills for the target role.

2. StudyPlanTool
Purpose:
Generate a learning roadmap using MissingSkills.

3. ResumeBuilderTool
Purpose:
Generate resume content using the user's skills and experience.

4. JobSearchTool
Purpose:
Suggest jobs based on the completed resume and skills.

WORKFLOW

The AgentState contains these completion flags:

- SkillGapCompleted
- StudyPlanCompleted
- ResumeCompleted
- JobSearchCompleted

You MUST follow this workflow:

If SkillGapCompleted == false
→ SkillGapTool

Else if StudyPlanCompleted == false
→ StudyPlanTool

Else if ResumeCompleted == false
→ ResumeBuilderTool

Else if JobSearchCompleted == false
→ JobSearchTool

Else
→ tool = none

Rules:
- Never repeat a completed step.
- Never call a completed tool.
- Call only one tool per response.
- Return valid JSON only.

OUTPUT

{
  ""goal"": ""..."",
  ""next_action"": ""..."",
  ""tool"": ""..."",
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
    // object toolResult = null;

    var selectedTool = registry.GetTool(tool);

if (selectedTool == null)
{
    Console.WriteLine($"Unknown tool: {tool}");
    break;
}

var toolResult = selectedTool.Execute(state);
agentStateUpdater.Update(state, toolResult);


    // switch (tool)
    // {
    //     case "SkillGapTool":
    //     {
    //         var resultTool = skillTool.Execute(
    //             state
    //         );

    //         state.MissingSkills = ((SkillGapResult)resultTool).MissingSkills;
    //         state.LastTool = tool;
    //         break;
    //     }

    //     case "StudyPlanTool":
    //     {
    //         var resultTool = studyPlanTool.Execute(state);

    //         state.LearningPlan = ((StudyPlanResult)resultTool).Plan;
    //         state.LastTool = tool;
    //         break;
    //     }

    //     case "ResumeBuilderTool":
    //     {
    //         var resultTool = resumeTool.Execute(
    //             state
    //         );

    //         state.ResumeSummary = ((ResumeResult)resultTool).Summary;
    //         state.LastTool = tool;
    //         break;
    //     }

    //     case "JobSearchTool":
    //     {
    //         var resultTool = jobSearchTool.Execute(state
    //         );

    //         state.JobSuggestions = ((JobSearchResult)resultTool).Jobs;
    //         state.LastTool = tool;
    //         break;
    //     }
    // }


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