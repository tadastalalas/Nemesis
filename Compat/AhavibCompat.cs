using System;
using System.Reflection;
using HarmonyLib;
using Nemesis.Core;
using Nemesis.Diagnostics;
using Nemesis.Missions;
using TaleWorlds.ModuleManager;
using TaleWorlds.MountAndBlade;

namespace Nemesis.Compat;

// NEM-FEATURE: Works with All Heroes Are Visible In Battle - its highlight is used and a speaking lord's name is shown only once | gate: AHAVIB module active
internal static class AhavibCompat
{
    // AHAVIB 1.5.7.1+: public static void AllHeroesAreVisibleInBattle.Api.NameLabels.AddHideCondition(Func<Agent, bool>).
    private const string NameLabelsTypeName = "AllHeroesAreVisibleInBattle.Api.NameLabels";
    private const string AddHideConditionMethodName = "AddHideCondition";

    private static bool? _isActive;
    private static bool _registrationTried;

    // While true, Nemesis's own highlight is off (no outlines, no name labels).
    internal static bool IsAhavibActive => _isActive ??= ModuleHelper.IsModuleActive(ModInfo.AhavibModuleId);

    // Once per session: AHAVIB hides its name label of a lord while Nemesis shows his speaker name.
    internal static void TryRegister()
    {
        if (_registrationTried || !IsAhavibActive)
            return;

        _registrationTried = true;

        // AHAVIB is optional and not referenced at build time.
#pragma warning disable BHA0003
        Type? nameLabels = AccessTools.TypeByName(NameLabelsTypeName);
#pragma warning restore BHA0003
        MethodInfo? addHideCondition = nameLabels == null ? null : AccessTools.Method(nameLabels, AddHideConditionMethodName, [typeof(Func<Agent, bool>)]);

        if (addHideCondition == null)
        {
            NemLog.Warn("All Heroes Are Visible In Battle is active but has no " + NameLabelsTypeName + "." + AddHideConditionMethodName + " (version older than 1.5.7.1). A speaking lord's name can show twice.");
            return;
        }

        try
        {
            addHideCondition.Invoke(null, [new Func<Agent, bool>(NemesisMissionView.IsSpeakerNameShown)]);
            NemLog.Debug("Registered the speaker-name hide condition with All Heroes Are Visible In Battle.");
        }
        catch (Exception ex)
        {
            NemLog.Error("Could not register the speaker-name hide condition with All Heroes Are Visible In Battle.", ex);
        }
    }
}
