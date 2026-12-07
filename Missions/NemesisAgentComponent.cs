using TaleWorlds.MountAndBlade;

namespace Nemesis.Missions;

// NEM-FEATURE: Per-lord random timer between general taunts | gate: always (added once per enemy lord, outside tournaments)
internal class NemesisAgentComponent : AgentComponent
{
    private readonly RandomTimer _timer;

    internal NemesisAgentComponent(Agent agent, RandomTimer timer) : base(agent)
    {
        _timer = timer;
    }

    internal bool CheckTimer() => _timer.Check(Mission.Current.CurrentTime);

    internal void ChangeTimerDuration(float min, float max) => _timer.ChangeDuration(min, max);
}
