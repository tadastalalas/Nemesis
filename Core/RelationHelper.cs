using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.Library;

namespace Nemesis.Core;

internal static class RelationHelper
{
    // Colour of the speaker's icon, name and words by the player's relation with him.
    internal static string GetColorByRelation(int relation)
    {
        int[] bounds = NemesisBalance.RelationColorUpperBounds;
        for (int i = 0; i < bounds.Length; i++)
        {
            if (relation < bounds[i])
                return NemesisBalance.RelationColors[i];
        }

        return NemesisBalance.RelationColorDefault;
    }

    // Like ChangeRelationAction, but without the game's relation increase factor.
    internal static void CleanRelationChange(Hero originalHero, Hero originalGainedRelationWith, int relationChange, bool showQuickNotification)
    {
        if (relationChange == 0 || Campaign.Current == null)
            return;

        Campaign.Current.Models.DiplomacyModel.GetHeroesForEffectiveRelation(originalHero, originalGainedRelationWith, out Hero effectiveHero, out Hero effectiveHero2);
        int value = CharacterRelationManager.GetHeroRelation(effectiveHero, effectiveHero2) + relationChange;
        value = MBMath.ClampInt(value, NemesisBalance.RelationMin, NemesisBalance.RelationMax);
        effectiveHero.SetPersonalRelation(effectiveHero2, value);
        CampaignEventDispatcher.Instance.OnHeroRelationChanged(effectiveHero, effectiveHero2, relationChange, showQuickNotification, ChangeRelationAction.ChangeRelationDetail.Default, originalHero, originalGainedRelationWith);
    }
}
