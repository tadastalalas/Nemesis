using System;
using System.Collections.Generic;
using System.Reflection;
using Nemesis.Core;
using Nemesis.Diagnostics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace Nemesis.Missions;

// Port of AllHeroesAreVisibleInBattleMissionLogic (keep both in sync): companions and clan members, friendly lords,
// enemy lords, formation captains and the army general. The enemy lords also feed the taunts outside tournaments.
// Rescans: on deployment end, every RescanInterval seconds in combat mode, and on the next tick after a hero agent is built.
internal partial class NemesisMissionLogic
{
    // Immersive Battlefields: IB_Core.IB_CaptainList ([0] PlayerTeam, [1] EnemyTeam, [2] PlayerAllyTeam).
    private const string ImmersiveBattlefieldsLogicName = "IB_Core";
    private const string ImmersiveBattlefieldsCaptainListField = "IB_CaptainList";

    internal readonly List<Agent> MissionCompanionAgents = [];
    internal readonly List<Agent> MissionFriendlyLordAgents = [];
    internal readonly List<Agent> MissionEnemyLordAgents = [];
    internal readonly List<Agent> MissionFormationCaptainAgents = [];
    internal Agent? MissionArmyGeneralAgent;

    private readonly List<Team> _teamsToScan = [];
    private float _rescanTimer;
    private bool _firstScanFlag = true;

    private static Type? _captainListOwnerType;
    private static FieldInfo? _captainListField;

    public override void OnDeploymentFinished()
    {
        base.OnDeploymentFinished();
        ScanHeroes();
    }

    public override void OnMissionModeChange(MissionMode oldMissionMode, bool atStart)
    {
        base.OnMissionModeChange(oldMissionMode, atStart);

        if (MissionHelpers.IsCombatMode(Mission.Mode))
            _rescanTimer = NemesisBalance.RescanInterval;
    }

    public override void OnAgentBuild(Agent agent, Banner banner)
    {
        base.OnAgentBuild(agent, banner);

        if (agent == null || !agent.IsHuman || agent.Character == null || !agent.Character.IsHero)
            return;

        _rescanTimer = NemesisBalance.RescanInterval; // rescan on the next tick
    }

    internal void ClearAgents()
    {
        MissionEnemyLordAgents.Clear();
        MissionCompanionAgents.Clear();
        MissionFriendlyLordAgents.Clear();
        MissionFormationCaptainAgents.Clear();
        MissionArmyGeneralAgent = null;
    }

    private void TickRescan(float dt)
    {
        if (!MissionHelpers.IsCombatMode(Mission.Mode))
            return;

        if (_firstScanFlag)
        {
            _rescanTimer = NemesisBalance.RescanInterval - NemesisBalance.FirstRescanDelay;
            _firstScanFlag = false;
        }

        _rescanTimer += dt;

        if (_rescanTimer < NemesisBalance.RescanInterval)
            return;

        _rescanTimer = 0f;

        ClearAgents();
        ScanHeroes();
    }

    private void ScanHeroes()
    {
        GetAllNemesisFromBattle();
        GetAllMissionCompanions();
        GetAllMissionFriendlyLords();
        GetAllFormationCaptainsAndGeneral();
        SyncTauntLords();

        if (NemLog.IsDebugEnabled)
            NemLog.Debug("Hero scan: " + MissionEnemyLordAgents.Count + " enemy lords, " + MissionCompanionAgents.Count + " companions, " + MissionFriendlyLordAgents.Count + " friendly lords, " + MissionFormationCaptainAgents.Count + " captains, general: " + (MissionArmyGeneralAgent != null));
    }

    // Outside tournaments the enemy lords of the scan are the taunting lords; each new one gets its shout timer once.
    private void SyncTauntLords()
    {
        if (IsTournament)
            return;

        _tauntLords.Clear();

        for (int i = 0; i < MissionEnemyLordAgents.Count; i++)
        {
            Agent agent = MissionEnemyLordAgents[i];
            _tauntLords.Add(agent);

            if (agent.GetComponent<NemesisAgentComponent>() == null)
                agent.AddComponent(new NemesisAgentComponent(agent, new RandomTimer(Mission.CurrentTime, NemesisBalance.GeneralShoutIntervalMin, NemesisBalance.GeneralShoutIntervalMax)));
        }
    }

    private void GetAllNemesisFromBattle()
    {
        Team playerTeam = Mission.PlayerTeam;

        if (playerTeam == null)
            return;

        for (int t = 0; t < Mission.Teams.Count; t++)
        {
            Team team = Mission.Teams[t];

            if (!team.IsEnemyOf(playerTeam))
                continue;

            MBReadOnlyList<Agent> agents = team.ActiveAgents;

            for (int i = 0; i < agents.Count; i++)
            {
                Agent agent = agents[i];

                if (!agent.IsHuman || agent.Character == null || !agent.Character.IsHero)
                    continue;

                if (MissionHelpers.GetAgentHero(agent) != null && !MissionEnemyLordAgents.Contains(agent))
                    MissionEnemyLordAgents.Add(agent);
            }
        }
    }

    private void GetAllMissionCompanions()
    {
        if (Mission.PlayerTeam == null)
            return;

        MBReadOnlyList<Agent> agents = Mission.PlayerTeam.ActiveAgents;

        for (int i = 0; i < agents.Count; i++)
        {
            Agent agent = agents[i];

            if (!agent.IsHuman || agent.Character == null || !agent.Character.IsHero || agent == Agent.Main)
                continue;

            Hero? hero = MissionHelpers.GetAgentHero(agent);

            bool isCompanion = hero != null && hero.IsPlayerCompanion && (hero.Clan == null || hero.Clan.Leader != hero);
            bool isPlayerClanMember = hero != null && Hero.MainHero != null && hero.Clan == Hero.MainHero.Clan;

            if ((isCompanion || isPlayerClanMember) && !MissionCompanionAgents.Contains(agent))
                MissionCompanionAgents.Add(agent);
        }
    }

    private void GetAllMissionFriendlyLords()
    {
        if (Mission.PlayerAllyTeam == null && Mission.PlayerTeam == null)
            return;

        if (Mission.PlayerAllyTeam != null)
            AddFriendlyLords(Mission.PlayerAllyTeam);

        if (Mission.PlayerTeam != null)
            AddFriendlyLords(Mission.PlayerTeam);
    }

    private void AddFriendlyLords(Team team)
    {
        MBReadOnlyList<Agent> agents = team.ActiveAgents;

        for (int i = 0; i < agents.Count; i++)
        {
            Agent agent = agents[i];

            if (agent == null || agent == Agent.Main || !agent.IsHuman)
                continue;

            if (agent.Character == null || !agent.Character.IsHero)
                continue;

            Hero? hero = MissionHelpers.GetAgentHero(agent);

            if (hero == null)
                continue;

            bool isPlayerClanMember = Hero.MainHero != null && hero.Clan == Hero.MainHero.Clan;

            if (!hero.IsPlayerCompanion && !isPlayerClanMember && !MissionFriendlyLordAgents.Contains(agent))
                MissionFriendlyLordAgents.Add(agent);
        }
    }

    // TODO-NEM: take over the generals and captains rules of All Heroes Are Visible In Battle 1.5.7.2 (see DevChangelog.md).
    private void GetAllFormationCaptainsAndGeneral()
    {
        MissionFormationCaptainAgents.Clear();

        List<Agent>[]? ibCaptainList = GetImmersiveBattlefieldsCaptainList();

        _teamsToScan.Clear();

        if (Mission.PlayerTeam != null)
            _teamsToScan.Add(Mission.PlayerTeam);

        if (Mission.PlayerAllyTeam != null)
            _teamsToScan.Add(Mission.PlayerAllyTeam);

        if (ibCaptainList != null)
        {
            // The list index is not a reliable team indicator, team membership is resolved per agent instead
            for (int i = 0; i < ibCaptainList.Length; i++)
            {
                List<Agent> captains = ibCaptainList[i];

                if (captains == null)
                    continue;

                for (int j = 0; j < captains.Count; j++)
                {
                    Agent captain = captains[j];

                    if (captain != null && captain.IsHero)
                        TryAddFormationCaptain(captain);
                }
            }

            // IB gave nothing for a formation - fall back to its real Formation.Captain (e.g. assigned by BattleBoosts)
            for (int t = 0; t < _teamsToScan.Count; t++)
            {
                MBList<Formation> formations = _teamsToScan[t].FormationsIncludingEmpty;

                for (int f = 0; f < formations.Count; f++)
                {
                    Formation formation = formations[f];

                    if (formation.CountOfUnits == 0)
                        continue;

                    Agent? captain = formation.Captain;

                    if (captain != null && !MissionFormationCaptainAgents.Contains(captain))
                        TryAddFormationCaptain(captain);
                }
            }
        }
        else
        {
            // ImmersiveBattlefields not present - fall back to scanning formations for hero agents
            for (int t = 0; t < _teamsToScan.Count; t++)
            {
                MBList<Formation> formations = _teamsToScan[t].FormationsIncludingEmpty;

                for (int f = 0; f < formations.Count; f++)
                {
                    Formation formation = formations[f];

                    if (formation.CountOfUnits == 0)
                        continue;

                    Agent? captain = formation.Captain;

                    if (captain == null || !captain.IsActive())
                        captain = FindActiveHeroUnit(formation);

                    TryAddFormationCaptain(captain);
                }
            }
        }

        // Army general - only if not the player and not hostile to the player
        if (Mission.PlayerAllyTeam != null)
        {
            Agent general = Mission.PlayerAllyTeam.GeneralAgent;

            if (general != null && general != Agent.Main && general.IsActive() && IsFriendlyToPlayer(general))
            {
                MissionFriendlyLordAgents.Remove(general);
                MissionArmyGeneralAgent = general;
            }
            else
            {
                MissionArmyGeneralAgent = null;
            }
        }
    }

    private List<Agent>[]? GetImmersiveBattlefieldsCaptainList()
    {
        List<MissionLogic> logics = Mission.MissionLogics;

        for (int i = 0; i < logics.Count; i++)
        {
            MissionLogic logic = logics[i];
            Type type = logic.GetType();

            if (type.Name != ImmersiveBattlefieldsLogicName)
                continue;

            if (_captainListOwnerType != type)
            {
                _captainListOwnerType = type;
                _captainListField = type.GetField(ImmersiveBattlefieldsCaptainListField, BindingFlags.NonPublic | BindingFlags.Instance);
            }

            return _captainListField?.GetValue(logic) as List<Agent>[];
        }

        return null;
    }

    // Vanilla offers the formation units only as an IEnumerable; this runs once per rescan, not per frame.
    private static Agent? FindActiveHeroUnit(Formation formation)
    {
        foreach (Agent? unit in formation.GetUnitsWithoutDetachedOnes())
        {
            if (unit is { IsHero: true } && unit.IsActive())
                return unit;
        }

        return null;
    }

    private void TryAddFormationCaptain(Agent? captain)
    {
        if (captain == null || captain == Agent.Main || !captain.IsActive())
            return;

        // Hostiles must never get the captain colour, they belong in the enemy list
        if (!IsFriendlyToPlayer(captain))
        {
            if (IsEnemyOfPlayer(captain) && MissionHelpers.GetAgentHero(captain) != null && !MissionEnemyLordAgents.Contains(captain))
                MissionEnemyLordAgents.Add(captain);

            return;
        }

        if (MissionCompanionAgents.Contains(captain))
            return;

        if (MissionFriendlyLordAgents.Contains(captain))
            return;

        if (!MissionFormationCaptainAgents.Contains(captain))
            MissionFormationCaptainAgents.Add(captain);
    }

    private static bool IsFriendlyToPlayer(Agent agent)
    {
        Team? playerTeam = Mission.Current?.PlayerTeam;
        Team? agentTeam = agent.Team;

        // Team.Invalid (hideout boss duel bystanders) has no MBTeam.Mission, IsFriendOf/IsEnemyOf would NRE on it
        return playerTeam is { IsValid: true } && agentTeam is { IsValid: true } && agentTeam.IsFriendOf(playerTeam);
    }

    private static bool IsEnemyOfPlayer(Agent agent)
    {
        Team? playerTeam = Mission.Current?.PlayerTeam;
        Team? agentTeam = agent.Team;

        return playerTeam is { IsValid: true } && agentTeam is { IsValid: true } && agentTeam.IsEnemyOf(playerTeam);
    }

    private void RemoveFromScan(Agent agent)
    {
        MissionEnemyLordAgents.Remove(agent);
        MissionCompanionAgents.Remove(agent);
        MissionFriendlyLordAgents.Remove(agent);
        MissionFormationCaptainAgents.Remove(agent);

        if (MissionArmyGeneralAgent == agent)
            MissionArmyGeneralAgent = null;
    }
}
