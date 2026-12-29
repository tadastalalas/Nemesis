using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;
using MCM.Common;
using Nemesis.Core;
using Nemesis.Data;

namespace Nemesis.Mcm;

// Compiled into Nemesis.MCM.dll (Mcm.targets), which is loaded only when MCM is active. MCM types belong only in this folder.
internal class MCMSettings : AttributeGlobalSettings<MCMSettings>
{
    // Changing the Id resets every player's saved settings.
    private const string SettingsId = ModInfo.ModuleId;
    private const string SaveFormat = "json2";
    private const string DistanceFormat = "0 m";

    public override string Id => SettingsId;

    public override string DisplayName => Texts.ModName.ToString();

    public override string FolderName => ModInfo.ModuleId;

    public override string FormatType => SaveFormat;

    [SettingPropertyBool(Texts.Ids.LordTaunts, Order = 0, RequireRestart = false, HintText = Texts.Ids.LordTauntsHint)]
    [SettingPropertyGroup(Texts.Ids.GroupTaunts, GroupOrder = 0)]
    public bool LordTauntsEnabled { get; set; } = ModConfiguration.LordTauntsEnabledDefault;

    [SettingPropertyBool(Texts.Ids.HitReactions, Order = 1, RequireRestart = false, HintText = Texts.Ids.HitReactionsHint)]
    [SettingPropertyGroup(Texts.Ids.GroupTaunts, GroupOrder = 0)]
    public bool HitReactionsEnabled { get; set; } = ModConfiguration.HitReactionsEnabledDefault;

    [SettingPropertyBool(Texts.Ids.TournamentReactions, Order = 2, RequireRestart = false, HintText = Texts.Ids.TournamentReactionsHint)]
    [SettingPropertyGroup(Texts.Ids.GroupTaunts, GroupOrder = 0)]
    public bool TournamentReactionsEnabled { get; set; } = ModConfiguration.TournamentReactionsEnabledDefault;

    [SettingPropertyBool(Texts.Ids.SpeakerName, Order = 3, RequireRestart = false, HintText = Texts.Ids.SpeakerNameHint)]
    [SettingPropertyGroup(Texts.Ids.GroupTaunts, GroupOrder = 0)]
    public bool SpeakerNameEnabled { get; set; } = ModConfiguration.SpeakerNameEnabledDefault;

    [SettingPropertyBool(Texts.Ids.SpeakerPortrait, Order = 4, RequireRestart = false, HintText = Texts.Ids.SpeakerPortraitHint)]
    [SettingPropertyGroup(Texts.Ids.GroupTaunts, GroupOrder = 0)]
    public bool SpeakerPortraitEnabled { get; set; } = ModConfiguration.SpeakerPortraitEnabledDefault;

    [SettingPropertyBool(Texts.Ids.TrueNobleOpinion, Order = 0, RequireRestart = false, HintText = Texts.Ids.TrueNobleOpinionHint)]
    [SettingPropertyGroup(Texts.Ids.GroupRelations, GroupOrder = 1)]
    public bool TrueNobleOpinionEnabled { get; set; } = ModConfiguration.TrueNobleOpinionEnabledDefault;

    [SettingPropertyBool(Texts.Ids.PrisonerReleaseBonus, Order = 1, RequireRestart = false, HintText = Texts.Ids.PrisonerReleaseBonusHint)]
    [SettingPropertyGroup(Texts.Ids.GroupRelations, GroupOrder = 1)]
    public bool PrisonerReleaseBonusEnabled { get; set; } = ModConfiguration.PrisonerReleaseBonusEnabledDefault;

    [SettingPropertyBool(Texts.Ids.HeroHighlight, Order = 0, RequireRestart = false, HintText = Texts.Ids.HeroHighlightHint)]
    [SettingPropertyGroup(Texts.Ids.GroupHighlight, GroupOrder = 2)]
    public bool HighlightEnabled { get; set; } = ModConfiguration.HighlightEnabledDefault;

    [SettingPropertyDropdown(Texts.Ids.HighlightMode, Order = 1, RequireRestart = false, HintText = Texts.Ids.HighlightModeHint)]
    [SettingPropertyGroup(Texts.Ids.GroupHighlight, GroupOrder = 2)]
    public Dropdown<HighlightModeOption> HighlightMode { get; set; } = new Dropdown<HighlightModeOption>(HighlightModeOption.All, HighlightModeOption.IndexOf(ModConfiguration.HighlightModeDefault));

    [SettingPropertyDropdown(Texts.Ids.KeyboardKey, Order = 2, RequireRestart = false, HintText = Texts.Ids.KeyboardKeyHint)]
    [SettingPropertyGroup(Texts.Ids.GroupHighlight, GroupOrder = 2)]
    public Dropdown<KeyOption> KeyboardKey { get; set; } = new Dropdown<KeyOption>(KeyOptions.Keyboard, KeyOptions.IndexOf(KeyOptions.Keyboard, ModConfiguration.KeyboardKeyDefault));

    [SettingPropertyDropdown(Texts.Ids.ControllerKey, Order = 3, RequireRestart = false, HintText = Texts.Ids.ControllerKeyHint)]
    [SettingPropertyGroup(Texts.Ids.GroupHighlight, GroupOrder = 2)]
    public Dropdown<KeyOption> ControllerKey { get; set; } = new Dropdown<KeyOption>(KeyOptions.Controller, KeyOptions.IndexOf(KeyOptions.Controller, ModConfiguration.ControllerKeyDefault));

    [SettingPropertyInteger(Texts.Ids.HighlightDistance, ModConfiguration.HighlightDistanceMin, ModConfiguration.HighlightDistanceMax, DistanceFormat, Order = 4, RequireRestart = false, HintText = Texts.Ids.HighlightDistanceHint)]
    [SettingPropertyGroup(Texts.Ids.GroupHighlight, GroupOrder = 2)]
    public int HighlightDistance { get; set; } = ModConfiguration.HighlightDistanceDefault;

    [SettingPropertyBool(Texts.Ids.ShowNames, Order = 5, RequireRestart = false, HintText = Texts.Ids.ShowNamesHint)]
    [SettingPropertyGroup(Texts.Ids.GroupHighlight, GroupOrder = 2)]
    public bool ShowNames { get; set; } = ModConfiguration.ShowNamesDefault;

    // "Technical settings" is always the last group and "Logging for debugging" its last entry.
    [SettingPropertyBool(Texts.Ids.LoggingEnabled, Order = 0, RequireRestart = false, HintText = Texts.Ids.LoggingEnabledHint)]
    [SettingPropertyGroup(Texts.Ids.GroupTechnical, GroupOrder = 3)]
    public bool LoggingEnabled { get; set; } = ModConfiguration.LoggingEnabledDefault;
}
