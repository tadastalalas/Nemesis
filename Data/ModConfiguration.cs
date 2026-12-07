using System;
using TaleWorlds.InputSystem;

namespace Nemesis.Data;

// Shape of ModConfiguration.xml and the only place where defaults and ranges live (MCMSettings uses them too).
// One section per MCM group, same names, same order.
public class ModConfiguration
{
    public const bool LordTauntsEnabledDefault = true;
    public const bool HitReactionsEnabledDefault = true;
    public const bool TournamentReactionsEnabledDefault = true;
    public const bool SpeakerNameEnabledDefault = true;
    public const bool SpeakerPortraitEnabledDefault = true;
    public const bool TrueNobleOpinionEnabledDefault = true;
    public const bool PrisonerReleaseBonusEnabledDefault = true;
    public const bool HighlightEnabledDefault = true;
    public const string HighlightModeDefault = nameof(HighlightModeType.Hold);
    public const string KeyboardKeyDefault = nameof(InputKey.LeftAlt);
    public const string ControllerKeyDefault = KeyOptions.NoneName;
    public const int HighlightDistanceDefault = 30;
    public const int HighlightDistanceMin = 10;
    public const int HighlightDistanceMax = 200;
    public const bool ShowNamesDefault = true;
    public const bool LoggingEnabledDefault = false;

    public LordTauntsSection LordTaunts { get; set; } = new();

    public RelationsSection Relations { get; set; } = new();

    public HeroHighlightSection HeroHighlight { get; set; } = new();

    // Always the last section.
    public TechnicalSettingsSection TechnicalSettings { get; set; } = new();

    internal void Clamp() => HeroHighlight.HighlightDistance = Math.Min(Math.Max(HeroHighlight.HighlightDistance, HighlightDistanceMin), HighlightDistanceMax);

    public class LordTauntsSection
    {
        public bool LordTauntsEnabled { get; set; } = LordTauntsEnabledDefault;
        public bool HitReactionsEnabled { get; set; } = HitReactionsEnabledDefault;
        public bool TournamentReactionsEnabled { get; set; } = TournamentReactionsEnabledDefault;
        public bool SpeakerNameEnabled { get; set; } = SpeakerNameEnabledDefault;
        public bool SpeakerPortraitEnabled { get; set; } = SpeakerPortraitEnabledDefault;
    }

    public class RelationsSection
    {
        public bool TrueNobleOpinionEnabled { get; set; } = TrueNobleOpinionEnabledDefault;
        public bool PrisonerReleaseBonusEnabled { get; set; } = PrisonerReleaseBonusEnabledDefault;
    }

    public class HeroHighlightSection
    {
        // Ignored while All Heroes Are Visible In Battle is active.
        public bool HighlightEnabled { get; set; } = HighlightEnabledDefault;

        // Hold or Toggle.
        public string HighlightMode { get; set; } = HighlightModeDefault;

        // InputKey names (see KeyOptions) or None.
        public string KeyboardKey { get; set; } = KeyboardKeyDefault;
        public string ControllerKey { get; set; } = ControllerKeyDefault;

        // Metres from the camera.
        public int HighlightDistance { get; set; } = HighlightDistanceDefault;
        public bool ShowNames { get; set; } = ShowNamesDefault;
    }

    public class TechnicalSettingsSection
    {
        // Always the last entry.
        public bool LoggingEnabled { get; set; } = LoggingEnabledDefault;
    }
}
