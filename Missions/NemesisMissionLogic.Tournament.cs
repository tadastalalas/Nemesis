using System.Collections.Generic;
using Nemesis.Diagnostics;
using TaleWorlds.CampaignSystem.TournamentGames;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace Nemesis.Missions;

// Tournaments: the lords that react are the opposing heroes of the player's current match.
internal partial class NemesisMissionLogic
{
    private readonly List<TournamentParticipant> _opponents = [];
    private TournamentMatch? _currentMatch;

    private void TickTournament()
    {
        if (_tournamentBehavior == null)
            return;

        TournamentMatch? match = _tournamentBehavior.CurrentMatch;
        if (_currentMatch == match || match == null || !match.IsPlayerParticipating())
            return;

        if (Agent.Main == null || !Agent.Main.IsActive())
            return;

        _currentMatch = match;
        CollectTournamentOpponents();
    }

    // Once per match.
    private void CollectTournamentOpponents()
    {
        _tauntLords.Clear();
        _opponents.Clear();

        if (_currentMatch == null)
            return;

        foreach (TournamentTeam team in _currentMatch.Teams)
        {
            if (team.IsPlayerTeam)
                continue;

            foreach (TournamentParticipant participant in team.Participants)
                _opponents.Add(participant);
        }

        MBReadOnlyList<Agent> agents = Mission.Agents;
        for (int i = 0; i < agents.Count; i++)
        {
            Agent agent = agents[i];
            if (!agent.IsHero)
                continue;

            TournamentParticipant? participant = _currentMatch.GetParticipant(agent.Origin.UniqueSeed);
            if (participant != null && _opponents.Contains(participant))
                _tauntLords.Add(agent);
        }

        NemLog.Debug("Tournament match: " + _tauntLords.Count + " opposing heroes.");
    }
}
