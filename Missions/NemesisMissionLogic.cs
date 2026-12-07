using System.Collections.Generic;
using SandBox.Tournaments.MissionLogics;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace Nemesis.Missions;

// NEM-FEATURE: Lord taunts, hit and tournament reactions, and the hero scan behind the highlight, in campaign missions | gate: Campaign.Current (added in SubModule.OnMissionBehaviorInitialize); per feature setting:LordTauntsEnabled, HitReactionsEnabled, TournamentReactionsEnabled
// Partials: .Scanning (heroes by role, port of All Heroes Are Visible In Battle), .Taunts (general shouts, hit reactions), .Tournament.
internal partial class NemesisMissionLogic : MissionLogic
{
    internal static NemesisMissionLogic? Instance { get; private set; }

    // Lords that shout: the enemy lords of the scan in battles, the opposing heroes of the current match in tournaments.
    private readonly HashSet<Agent> _tauntLords = [];

    private TournamentBehavior? _tournamentBehavior;

    internal NemesisMissionLogic()
    {
        Instance = this;
    }

    private bool IsTournament => _tournamentBehavior != null;

    public override void EarlyStart()
    {
        base.EarlyStart();
        _tournamentBehavior = Mission.GetMissionBehavior<TournamentBehavior>();
        _currentMatch = null;
    }

    public override void OnMissionTick(float dt)
    {
        base.OnMissionTick(dt);

        TickRescan(dt);

        if (IsTournament)
            TickTournament();
        else
            TickGeneralShouts();
    }

    public override void OnClearScene()
    {
        base.OnClearScene();
        ClearAgents();
        _tauntLords.Clear();
    }

    public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow killingBlow)
    {
        base.OnAgentRemoved(affectedAgent, affectorAgent, agentState, killingBlow);

        if (affectedAgent == null)
            return;

        NemesisAgentComponent? component = affectedAgent.GetComponent<NemesisAgentComponent>();
        if (component != null)
            affectedAgent.RemoveComponent(component);

        _tauntLords.Remove(affectedAgent);
        RemoveFromScan(affectedAgent);
    }

    public override void OnRemoveBehavior()
    {
        ReleaseInstance();
        base.OnRemoveBehavior();
    }

    protected override void OnEndMission()
    {
        ReleaseInstance();
        base.OnEndMission();
    }

    // The static reference must not keep a finished mission alive.
    private void ReleaseInstance()
    {
        if (Instance == this)
            Instance = null;
    }
}
