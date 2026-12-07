using HarmonyLib;
using Nemesis.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;

namespace Nemesis.Patches;

// NEM-FEATURE: Prisoner Release Bonus - letting a captured lord go in conversation gives extra relation | gate: setting:PrisonerReleaseBonusEnabled | Postfix: adds to vanilla's own relation gain after the "let go" dialogue consequence
[HarmonyPatch(typeof(LordConversationsCampaignBehavior), "conversation_player_let_prisoner_go_on_consequence")]
internal class LordConversationsCampaignBehaviorPatch
{
    public static void Postfix(LordConversationsCampaignBehavior __instance)
    {
        if (__instance == null || !ModSettings.PrisonerReleaseBonusEnabled)
            return;

        Hero? prisoner = Hero.OneToOneConversationHero;
        Hero? player = Hero.MainHero;
        if (prisoner == null || player == null)
            return;

        RelationHelper.CleanRelationChange(player, prisoner, NemesisBalance.PrisonerReleaseRelationBonus, true);
    }
}
