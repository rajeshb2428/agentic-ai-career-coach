public interface ITool
{
    string Name { get; }

    object Execute(AgentState state);
}