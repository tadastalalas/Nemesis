using Nemesis.Core;
using Nemesis.Data;
using TaleWorlds.InputSystem;

namespace Nemesis.Mcm;

// Created by McmBridge.Load. Reads the live values, players change them in the middle of a game.
internal sealed class McmSettingsReader : McmBridge
{
    internal override bool HasSettings() => MCMSettings.Instance != null;

    internal override bool LordTauntsEnabled() => MCMSettings.Instance?.LordTauntsEnabled ?? ModConfiguration.LordTauntsEnabledDefault;

    internal override bool HitReactionsEnabled() => MCMSettings.Instance?.HitReactionsEnabled ?? ModConfiguration.HitReactionsEnabledDefault;

    internal override bool TournamentReactionsEnabled() => MCMSettings.Instance?.TournamentReactionsEnabled ?? ModConfiguration.TournamentReactionsEnabledDefault;

    internal override bool SpeakerNameEnabled() => MCMSettings.Instance?.SpeakerNameEnabled ?? ModConfiguration.SpeakerNameEnabledDefault;

    internal override bool SpeakerPortraitEnabled() => MCMSettings.Instance?.SpeakerPortraitEnabled ?? ModConfiguration.SpeakerPortraitEnabledDefault;

    internal override bool TrueNobleOpinionEnabled() => MCMSettings.Instance?.TrueNobleOpinionEnabled ?? ModConfiguration.TrueNobleOpinionEnabledDefault;

    internal override bool PrisonerReleaseBonusEnabled() => MCMSettings.Instance?.PrisonerReleaseBonusEnabled ?? ModConfiguration.PrisonerReleaseBonusEnabledDefault;

    internal override bool HighlightEnabled() => MCMSettings.Instance?.HighlightEnabled ?? ModConfiguration.HighlightEnabledDefault;

    internal override HighlightModeType? HighlightMode() => MCMSettings.Instance?.HighlightMode?.SelectedValue?.Mode;

    internal override InputKey? KeyboardKey() => MCMSettings.Instance?.KeyboardKey?.SelectedValue?.Key;

    internal override InputKey? ControllerKey() => MCMSettings.Instance?.ControllerKey?.SelectedValue?.Key;

    internal override int HighlightDistance() => MCMSettings.Instance?.HighlightDistance ?? ModConfiguration.HighlightDistanceDefault;

    internal override bool ShowNames() => MCMSettings.Instance?.ShowNames ?? ModConfiguration.ShowNamesDefault;

    internal override bool LoggingEnabled() => MCMSettings.Instance?.LoggingEnabled ?? ModConfiguration.LoggingEnabledDefault;
}
