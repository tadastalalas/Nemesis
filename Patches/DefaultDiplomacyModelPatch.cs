using HarmonyLib;
using Nemesis.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;

namespace Nemesis.Patches;

// NEM-FEATURE: True Noble Opinion - every lord has his own relation with the player instead of his clan leader's | gate: setting:TrueNobleOpinionEnabled | Prefix: skips the clan-leader substitution; not a DiplomacyModel wrapper because DefaultDiplomacyModel.GetEffectiveRelation calls this method on itself, which no wrapper reaches
[HarmonyPatch(typeof(DefaultDiplomacyModel), nameof(DefaultDiplomacyModel.GetHeroesForEffectiveRelation))]
internal class DefaultDiplomacyModelPatch
{
    public static bool Prefix(Hero hero1, Hero hero2, out Hero effectiveHero1, out Hero effectiveHero2)
    {
        // Setting off: vanilla runs and overwrites both.
        effectiveHero1 = hero1;
        effectiveHero2 = hero2;
        return !ModSettings.TrueNobleOpinionEnabled;
    }
}
