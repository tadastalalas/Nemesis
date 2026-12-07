using System;
using System.Globalization;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace Nemesis.Core;

// NEM-FEATURE: Lords speak with one of 50 voices (10 recorded voices x 5 pitches) chosen by gender, persona, culture and the hero id | gate: always
internal static class NemesisVoices
{
    private const string FemaleTag = "f";
    private const string MaleTag = "m";
    private const string GeneralCategory = "general";
    private const string LaughCategory = "haha";
    private const string OnHitCategory = "onhit";
    private const string Separator = "_";
    private const string PitchSuffix = "-p";

    // Subtitles: GameText nem_voice_<f|m><voice>_general, variation = line number (_Module\ModuleData\module_strings.xml).
    private const string SubtitleIdPrefix = "nem_voice_";

    // Voice folders Female1..5 / Male1..5.
    private const int DefaultVoice = 1;
    private const int FemaleSoftspokenVoice = 4;
    private const int FemaleCurtVoice = 1;
    private const int FemaleEarnestVoice = 4;
    private const int FemaleIronicVoice = 3;
    private const int FemaleSlavicAccentVoice = 2;
    private const int FemaleFrenchAccentVoice = 5;
    private const int MaleSoftspokenVoice = 2;
    private const int MaleCurtVoice = 1;
    private const int MaleEarnestVoice = 4;
    private const int MaleIronicVoice = 4;
    private const int MaleScottishAccentVoice = 3;
    private const int MaleFrenchAccentVoice = 5;

    private const string SturgiaCulture = "sturgia";
    private const string RusCulture = "rus";
    private const string VlandiaCulture = "vlandia";
    private const string DanishCulture = "danish";
    private const string BattaniaCulture = "battania";
    private const string CrusaderCulture = "crusader";

    // The 64-bit .NET Framework String.GetHashCode (not randomized), so a lord keeps his pitch on every platform and in every session.
    private const int HashSeed = 5381;
    private const int HashShift = 5;
    private const int HashMultiplier = 1566083941;

    // Picks the sound event of a shout. False when the hero has no culture (no voice can be chosen).
    internal static bool TryPickVoice(Agent agent, Hero hero, ShoutAction action, out string eventName, out float duration, out string subtitle)
    {
        eventName = string.Empty;
        duration = 0f;
        subtitle = string.Empty;

        if (hero.Culture == null)
            return false;

        string voice = (agent.IsFemale ? FemaleTag : MaleTag) + PickVoiceNumber(agent.IsFemale, hero).ToString(CultureInfo.InvariantCulture);

        if (action == ShoutAction.General)
        {
            int line = MBRandom.RandomInt(NemesisBalance.VoiceLinesPerCategory) + 1;
            eventName = voice + Separator + GeneralCategory + Separator + line.ToString(CultureInfo.InvariantCulture);
            duration = NemesisBalance.GeneralShoutDuration;
            subtitle = GetSubtitle(voice, line);
        }
        else if (action == ShoutAction.Laugh)
        {
            eventName = voice + Separator + LaughCategory + Separator + ((int)action).ToString(CultureInfo.InvariantCulture);
            duration = NemesisBalance.LaughDuration;
        }
        else
        {
            eventName = voice + Separator + OnHitCategory + Separator + ((int)action).ToString(CultureInfo.InvariantCulture);
            duration = NemesisBalance.OnHitShoutDuration;
        }

        int pitch = GetPitchVariant(hero.StringId);
        if (pitch > 0)
            eventName += PitchSuffix + pitch.ToString(CultureInfo.InvariantCulture);

        return true;
    }

    // 0 = original pitch, 1..4 = the -p1..-p4 sound events.
    internal static int GetPitchVariant(string? heroId) =>
        heroId == null ? 0 : (int)(Math.Abs((long)StableStringHash(heroId)) % NemesisBalance.PitchVariantCount);

    // Same result as String.GetHashCode on 64-bit .NET Framework without UseRandomizedStringHashAlgorithm:
    // the chars are hashed in pairs and the walk stops at the end or at a '\0'.
    internal static int StableStringHash(string value)
    {
        unchecked
        {
            int hash1 = HashSeed;
            int hash2 = HashSeed;
            int length = value.Length;

            for (int i = 0; i < length; i += 2)
            {
                int first = value[i];
                if (first == 0) break;
                hash1 = ((hash1 << HashShift) + hash1) ^ first;

                if (i + 1 >= length) break;
                int second = value[i + 1];
                if (second == 0) break;
                hash2 = ((hash2 << HashShift) + hash2) ^ second;
            }

            return hash1 + hash2 * HashMultiplier;
        }
    }

    private static int PickVoiceNumber(bool isFemale, Hero hero)
    {
        TraitObject? persona = hero.CharacterObject?.GetPersona();
        string culture = hero.Culture.StringId;
        int voice = DefaultVoice;

        if (isFemale)
        {
            if (persona == DefaultTraits.PersonaSoftspoken) voice = FemaleSoftspokenVoice;
            else if (persona == DefaultTraits.PersonaCurt) voice = FemaleCurtVoice;
            else if (persona == DefaultTraits.PersonaEarnest) voice = FemaleEarnestVoice;
            else if (persona == DefaultTraits.PersonaIronic) voice = FemaleIronicVoice;

            if (culture == SturgiaCulture || culture == RusCulture)
                voice = FemaleSlavicAccentVoice;
            else if (culture == VlandiaCulture || culture == DanishCulture)
                voice = FemaleFrenchAccentVoice;
        }
        else
        {
            if (persona == DefaultTraits.PersonaSoftspoken) voice = MaleSoftspokenVoice;
            else if (persona == DefaultTraits.PersonaCurt) voice = MaleCurtVoice;
            else if (persona == DefaultTraits.PersonaEarnest) voice = MaleEarnestVoice;
            else if (persona == DefaultTraits.PersonaIronic) voice = MaleIronicVoice;

            if (culture == BattaniaCulture || culture == DanishCulture)
                voice = MaleScottishAccentVoice;
            else if (culture == VlandiaCulture || culture == CrusaderCulture)
                voice = MaleFrenchAccentVoice;
        }

        return voice;
    }

    // Missing line -> no subtitle.
    private static string GetSubtitle(string voice, int line) =>
        GameTexts.TryGetText(SubtitleIdPrefix + voice + Separator + GeneralCategory, out TextObject text, line.ToString(CultureInfo.InvariantCulture))
            ? text.ToString()
            : string.Empty;
}
