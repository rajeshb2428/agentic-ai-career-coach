# 🤖 Agentic AI Career Coach (C# + OpenAI)

A **state-based multi-tool AI agent** built using **C# (.NET 8)** and OpenAI APIs.

This project demonstrates how to design and implement an **agentic AI system** that can plan, reason, and execute actions dynamically using tools.

---

## 🚀 Problem Statement

Given a goal like:

> *"I want to become a backend developer in 3 months"*

The agent will:

* Analyze current skills
* Identify skill gaps
* Generate a learning roadmap
* Suggest next steps (resume, jobs, etc.)

---

## 🧠 Key Features

### ✅ Agentic AI Loop

Implements the core agent pattern:

```text
Think → Decide → Act → Observe → Repeat
```

* Multi-step reasoning using LLM
* Dynamic decision making

---

### ✅ State-Based Architecture (Important)

* `AgentState` acts as the **single source of truth**
* Avoids fragile prompt-based memory
* Enables deterministic and controlled execution

---

### ✅ Multi-Tool System

The agent dynamically selects and executes tools:

* `SkillGapTool` → identifies missing skills
* `StudyPlanTool` → creates learning roadmap
* `ResumeBuilderTool` → generates resume summary
* `JobSearchTool` → suggests relevant jobs

---

### ✅ Loop Control & Stability

* Execution flags prevent repeated tool calls
* Step limit prevents infinite loops
* Progress tracking via state

---

## 🏗️ Architecture

```text
STATE → LLM → TOOL → STATE → LOOP → STOP
```

### Explanation

* **LLM (Decision Engine)** → decides next action
* **Tools (Execution Layer)** → perform tasks
* **State (Memory + Control)** → stores knowledge and progress

---

## 📦 Project Structure

```text
src/
 ├── Program.cs              # Agent loop
 ├── AgentState.cs          # State model
 ├── Tools/
 │    ├── SkillGapTool.cs
 │    ├── StudyPlanTool.cs
 │    ├── ResumeBuilderTool.cs
 │    ├── JobSearchTool.cs
```

---

## ⚙️ How to Run

### 1. Clone the repository

```bash
git clone https://github.com/your-username/agentic-ai-career-coach
cd agentic-ai-career-coach
```

---

### 2. Set OpenAI API Key


---

### 3. Run the application

```bash
dotnet run
```

---

## 🧪 Example Execution

```text
--- STEP 1 ---
SkillGapTool → Identify missing skills

--- STEP 2 ---
StudyPlanTool → Generate roadmap

--- STEP 3 ---
STOP (Goal achieved)
```

---

## 🧠 What I Learned

* Difference between **prompt-based vs state-based agents**
* How LLMs decide tool usage
* Importance of **state management in AI systems**
* Preventing infinite loops in agent workflows
* Designing **multi-step reasoning systems**

---

## 🔥 Future Improvements

* ✅ Function calling (structured tool execution)
* 🔄 Persistent memory (database integration)
* 🌐 REST API layer
* 🖥️ Web UI (frontend)
* 🤝 Multi-agent system (planner + executor)

---

## 📌 Related Work

* Hugging Face experiments:
  https://github.com/your-username/AI-Tutorials

---

## 👨‍💻 Author

Built as part of learning **Agentic AI system design using C#**.

---

## ⭐ Support

If you found this project useful, consider **starring ⭐ the repo**.
