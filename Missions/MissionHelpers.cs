using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace Nemesis.Missions;

internal static class MissionHelpers
{
    internal static Hero? GetAgentHero(Agent agent) => agent.Character is CharacterObject characterObject ? characterObject.HeroObject : null;

    internal static bool IsCombatMode(MissionMode mode) => mode == MissionMode.Battle || mode == MissionMode.Stealth;
}
