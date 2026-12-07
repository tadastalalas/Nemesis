using System.Collections.Generic;
using Nemesis.Core;
using Nemesis.Diagnostics;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace Nemesis.Missions;

// General taunts (battles) and reactions to hits and blocks (battles and tournaments).
internal partial class NemesisMissionLogic
{
    private readonly MBList<Agent> _nearbyEnemyAgents = new();
    private readonly List<Agent> _nearbyLords = [];

    // Each enemy lord shouts when his own random timer fires, if the player is close and in his line of sight.
    private void TickGeneralShouts()
    {
        if (Mission.Mode != MissionMode.Battle || MissionEnemyLordAgents.Count == 0 || !ModSettings.LordTauntsEnabled)
            return;

        for (int i = 0; i < MissionEnemyLordAgents.Count; i++)
        {
            Agent agent = MissionEnemyLordAgents[i];
            NemesisAgentComponent? component = agent.GetComponent<NemesisAgentComponent>();

            if (component == null)
                continue;

            // CheckTimer first: it restarts the timer when it fires.
            if (!component.CheckTimer() || !agent.IsActive() || Agent.Main == null || !Agent.Main.IsActive())
                continue;

            float distance = Agent.Main.Position.Distance(agent.Position);

            if (distance >= NemesisBalance.GeneralShoutRange)
            {
                if (NemLog.IsDebugEnabled) NemLog.Debug(agent.Name + " is too far to taunt: " + distance + " m.");
                continue;
            }

            if (!AgentCanSeeThePlayer(agent, distance))
            {
                if (NemLog.IsDebugEnabled) NemLog.Debug(agent.Name + " can't see the player: " + distance + " m.");
                continue;
            }

            if (NemLog.IsDebugEnabled) NemLog.Debug(agent.Name + " taunts at " + distance + " m.");
            NemesisMissionView.Instance?.ActivateNemesis(agent, ShoutAction.General);
        }
    }

    public override void OnAgentHit(Agent affectedAgent, Agent affectorAgent, in MissionWeapon affectorWeapon, in Blow blow, in AttackCollisionData attackCollisionData)
    {
        base.OnAgentHit(affectedAgent, affectorAgent, affectorWeapon, blow, attackCollisionData);

        Agent? main = Agent.Main;
        if (main == null || affectedAgent == null)
            return;

        if (IsTournament ? !ModSettings.TournamentReactionsEnabled : !ModSettings.HitReactionsEnabled)
            return;

        int damage = blow.InflictedDamage;
        ShoutAction action = ShoutAction.None;
        Agent? shoutingLord = null;

        if (affectedAgent == main)
        {
            if (damage > NemesisBalance.HitDamageThreshold)
                action = ShoutAction.PlayerHit;
            else if (damage == 0)
                action = ShoutAction.PlayerBlocked;
        }

        if (affectedAgent == main.MountAgent && damage > NemesisBalance.HorseHitDamageThreshold)
            action = ShoutAction.PlayerHorseHit;

        if (affectorAgent == main)
        {
            if (affectedAgent.IsHero && _tauntLords.Contains(affectedAgent))
            {
                shoutingLord = affectedAgent;

                if (damage > NemesisBalance.HitDamageThreshold)
                    action = ShoutAction.LordHit;
                else if (damage == 0)
                    action = ShoutAction.LordBlocked;
            }
            else if (affectedAgent.IsMount && affectedAgent.RiderAgent != null && affectedAgent.RiderAgent.State == AgentState.Active
                     && _tauntLords.Contains(affectedAgent.RiderAgent) && damage > NemesisBalance.HorseHitDamageThreshold)
            {
                shoutingLord = affectedAgent.RiderAgent;
                action = ShoutAction.LordHorseHit;
            }
        }

        if (action == ShoutAction.None)
            return;

        // Sometimes the lords do not react.
        int chance = GetReactionChance(action);
        if (IsTournament)
            chance /= NemesisBalance.TournamentChanceDivisor;

        int roll = MBRandom.RandomInt(NemesisBalance.ChanceRollMax) + 1;
        if (roll > chance)
        {
            if (NemLog.IsDebugEnabled) NemLog.Debug("No reaction to " + action + ": rolled " + roll + ", chance " + chance + ".");
            return;
        }

        // The hit lord answers himself. Otherwise the lord who hit the player, or a random nearby lord who can see him.
        if (shoutingLord == null)
            shoutingLord = affectorAgent != null && _tauntLords.Contains(affectorAgent) ? affectorAgent : PickNearbyLord(main);

        if (shoutingLord == null)
        {
            if (NemLog.IsDebugEnabled) NemLog.Debug("No lord to react to " + action + ".");
            return;
        }

        if (NemLog.IsDebugEnabled) NemLog.Debug(shoutingLord.Name + " reacts to " + action + " (damage " + damage + ").");
        NemesisMissionView.Instance?.ActivateNemesis(shoutingLord, action);

        // Restart the lord's general taunt timer.
        shoutingLord.GetComponent<NemesisAgentComponent>()?.ChangeTimerDuration(NemesisBalance.GeneralShoutIntervalMin, NemesisBalance.GeneralShoutIntervalMax);
    }

    private static int GetReactionChance(ShoutAction action) => action switch
    {
        ShoutAction.Laugh => NemesisBalance.LaughReactionChance,
        ShoutAction.PlayerHit or ShoutAction.PlayerBlocked or ShoutAction.PlayerHorseHit
            or ShoutAction.LordHit or ShoutAction.LordBlocked or ShoutAction.LordHorseHit => NemesisBalance.ReactionChance,
        _ => NemesisBalance.DefaultReactionChance
    };

    private Agent? PickNearbyLord(Agent main)
    {
        Team? playerTeam = Mission.PlayerTeam;
        if (playerTeam == null)
            return null;

        Mission.GetNearbyEnemyAgents(main.Position.AsVec2, NemesisBalance.NearbyLordRange, playerTeam, _nearbyEnemyAgents);
        _nearbyLords.Clear();

        for (int i = 0; i < _nearbyEnemyAgents.Count; i++)
        {
            Agent agent = _nearbyEnemyAgents[i];

            if (_tauntLords.Contains(agent) && AgentCanSeeThePlayer(agent, NemesisBalance.NearbyLordRange))
                _nearbyLords.Add(agent);
        }

        if (NemLog.IsDebugEnabled) NemLog.Debug(_nearbyEnemyAgents.Count + " enemies near the player, " + _nearbyLords.Count + " lords who can see him.");

        if (_nearbyLords.Count == 0)
            return null;

        return _nearbyLords.Count == 1 ? _nearbyLords[0] : _nearbyLords[MBRandom.RandomInt(0, _nearbyLords.Count)];
    }

    private bool AgentCanSeeThePlayer(Agent agent, float distance)
    {
        Agent? main = Agent.Main;
        if (main == null)
            return false;

        Vec3 eye = agent.GetEyeGlobalPosition();
        Vec3 direction = (main.GetEyeGlobalPosition() - eye).NormalizedCopy();
        float rayLength = distance;

        // First ray: the closest obstacle between the lord and the player.
        if (Mission.Scene.RayCastForClosestEntityOrTerrain(eye, eye + direction * (rayLength + NemesisBalance.LineOfSightRayOffset), out float obstacleDistance, NemesisBalance.LineOfSightRayThickness, BodyFlags.CameraCollisionRayCastExludeFlags))
            rayLength = obstacleDistance;

        // Second ray: is the first agent up to that obstacle the player?
        Agent hitAgent = Mission.RayCastForClosestAgent(eye, eye + direction * (rayLength + NemesisBalance.LineOfSightRayOffset), agent.Index, NemesisBalance.LineOfSightRayThickness, out float agentDistance);

        if (hitAgent == main)
            return true;

        // Nothing in between, but the agent ray ran past the player: counted as seen.
        return float.IsNaN(obstacleDistance) && agentDistance > distance;
    }
}
