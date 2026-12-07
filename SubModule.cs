using HarmonyLib;
using Nemesis.Compat;
using Nemesis.Core;
using Nemesis.Diagnostics;
using Nemesis.Missions;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace Nemesis;

public class SubModule : MBSubModuleBase
{
    protected override void OnSubModuleLoad()
    {
        base.OnSubModuleLoad();

        Harmony harmony = new(ModInfo.HarmonyId);
        // Assembly passed explicitly: the no-argument PatchAll() takes it from the call stack, which under the
        // module loader can be the loader's assembly, so no patch would be applied.
        harmony.PatchAll(typeof(SubModule).Assembly);
    }

    protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
    {
        base.OnGameStart(game, gameStarterObject);
        ModSettings.Reload();
        AhavibCompat.TryRegister();
        NemLog.Debug(ModInfo.ModuleId + " v" + typeof(SubModule).Assembly.GetName().Version + " loaded.");
    }

    // NemesisMissionView and NemesisHighlightMissionView are created by the game through [DefaultView].
    public override void OnMissionBehaviorInitialize(Mission mission)
    {
        base.OnMissionBehaviorInitialize(mission);

        if (mission == null || Campaign.Current == null)
            return;

        mission.AddMissionBehavior(new NemesisMissionLogic());
    }
}
