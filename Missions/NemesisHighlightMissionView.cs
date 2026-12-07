using System.Collections.Generic;
using Nemesis.Compat;
using Nemesis.Core;
using Nemesis.Data;
using Nemesis.UI;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace Nemesis.Missions;

// NEM-FEATURE: Hero highlight - outlines heroes in role colours and shows their names while the highlight key is held/toggled (port of All Heroes Are Visible In Battle; keep in sync) | gate: Campaign.Current, AHAVIB not active, setting:HighlightEnabled, HighlightMode, KeyboardKey, ControllerKey, HighlightDistance, ShowNames
[DefaultView]
public class NemesisHighlightMissionView : MissionView
{
    private const string LayerName = "NemesisHeroNameLabels";
    private const int LayerOrder = 1;
    private const string MovieName = "NemesisHeroNameLabels";

    private readonly List<Agent> _contouredAgents = [];
    private readonly List<Agent> _desiredAgents = [];
    private readonly List<uint> _desiredColors = [];
    private readonly List<string> _desiredColorHex = [];
    private bool _highlightActive;
    private bool _toggledOn;
    private float _refreshTimer;
    private GauntletLayer? _layer;
    private GauntletMovieIdentifier? _movie;
    private HeroNameLabelsVM? _labelsVM;

    // Campaign only; nothing at all while All Heroes Are Visible In Battle is active (its own highlight is used).
    public override void OnMissionScreenInitialize()
    {
        base.OnMissionScreenInitialize();

        if (Campaign.Current == null || AhavibCompat.IsAhavibActive)
            return;

        _labelsVM = new HeroNameLabelsVM();
        _layer = new GauntletLayer(LayerName, LayerOrder);
        _movie = _layer.LoadMovie(MovieName, _labelsVM);
        MissionScreen.AddLayer(_layer);
    }

    public override void OnMissionScreenTick(float dt)
    {
        base.OnMissionScreenTick(dt);

        if (_labelsVM == null)
            return;

        if (Mission == null || !MissionHelpers.IsCombatMode(Mission.Mode) || !ModSettings.HighlightEnabled)
        {
            _toggledOn = false;

            if (_highlightActive)
                ClearContours();

            return;
        }

        InputKey keyboardKey = ModSettings.KeyboardKey;
        InputKey controllerKey = ModSettings.ControllerKey;
        bool shouldHighlight;

        if (ModSettings.HighlightMode == HighlightModeType.Toggle)
        {
            if (IsKeyPressed(keyboardKey) || IsKeyPressed(controllerKey))
                _toggledOn = !_toggledOn;

            shouldHighlight = _toggledOn;
        }
        else
        {
            shouldHighlight = IsKeyDown(keyboardKey) || IsKeyDown(controllerKey);
        }

        if (!shouldHighlight)
        {
            if (_highlightActive)
                ClearContours();

            return;
        }

        _refreshTimer -= dt;

        if (!_highlightActive || _refreshTimer <= 0f)
        {
            _refreshTimer = NemesisBalance.HighlightRefreshInterval;
            float distance = ModSettings.HighlightDistance;
            RefreshContours(distance * distance);
            _highlightActive = true;
        }

        if (_layer == null)
            return;

        if (!ModSettings.ShowNames)
        {
            if (_labelsVM.IsEnabled)
                _labelsVM.Clear();

            return;
        }

        _labelsVM.IsEnabled = true;
        _labelsVM.UpdatePositions(MissionScreen.CombatCamera);
    }

    private static bool IsKeyDown(InputKey key) => key != InputKey.Invalid && TaleWorlds.InputSystem.Input.IsKeyDown(key);

    private static bool IsKeyPressed(InputKey key) => key != InputKey.Invalid && TaleWorlds.InputSystem.Input.IsKeyPressed(key);

    private void RefreshContours(float distanceSquared)
    {
        NemesisMissionLogic? logic = NemesisMissionLogic.Instance;

        _desiredAgents.Clear();
        _desiredColors.Clear();
        _desiredColorHex.Clear();

        if (logic != null)
        {
            Vec3? origin = GetHighlightOrigin();
            CollectAgents(logic.MissionCompanionAgents, NemesisBalance.CompanionColor, NemesisBalance.CompanionHex, origin, distanceSquared);
            CollectAgents(logic.MissionFriendlyLordAgents, NemesisBalance.FriendlyLordColor, NemesisBalance.FriendlyLordHex, origin, distanceSquared);
            CollectAgents(logic.MissionEnemyLordAgents, NemesisBalance.EnemyLordColor, NemesisBalance.EnemyLordHex, origin, distanceSquared);
            CollectAgents(logic.MissionFormationCaptainAgents, NemesisBalance.CaptainColor, NemesisBalance.CaptainHex, origin, distanceSquared);
            CollectAgent(logic.MissionArmyGeneralAgent, NemesisBalance.GeneralColor, NemesisBalance.GeneralHex, origin, distanceSquared);
        }

        for (int i = _contouredAgents.Count - 1; i >= 0; i--)
        {
            Agent agent = _contouredAgents[i];

            if (_desiredAgents.Contains(agent))
                continue;

            SetContour(agent, null);
            _contouredAgents.RemoveAt(i);
        }

        for (int i = 0; i < _desiredAgents.Count; i++)
        {
            Agent agent = _desiredAgents[i];
            SetContour(agent, _desiredColors[i]);

            if (!_contouredAgents.Contains(agent))
                _contouredAgents.Add(agent);
        }

        if (ModSettings.ShowNames)
            _labelsVM?.Sync(_desiredAgents, _desiredColorHex);
    }

    // The render camera position works with any camera mod (RTS Camera, photo mode, spectator).
    private Vec3? GetHighlightOrigin()
    {
        Scene? scene = Mission?.Scene;

        if (scene != null)
            return scene.LastFinalRenderCameraPosition;

        return Agent.Main != null ? Agent.Main.Position : null;
    }

    private void CollectAgents(List<Agent> agents, uint color, string colorHex, Vec3? origin, float distanceSquared)
    {
        for (int i = 0; i < agents.Count; i++)
            CollectAgent(agents[i], color, colorHex, origin, distanceSquared);
    }

    private void CollectAgent(Agent? agent, uint color, string colorHex, Vec3? origin, float distanceSquared)
    {
        if (agent == null || agent == Agent.Main || !agent.IsActive())
            return;

        if (origin.HasValue && agent.Position.DistanceSquared(origin.Value) > distanceSquared)
            return;

        if (_desiredAgents.Contains(agent))
            return;

        _desiredAgents.Add(agent);
        _desiredColors.Add(color);
        _desiredColorHex.Add(colorHex);
    }

    private static void SetContour(Agent agent, uint? color)
    {
        MBAgentVisuals visuals = agent.AgentVisuals;

        if (visuals != null && visuals.IsValid())
            visuals.SetContourColor(color);
    }

    private void ClearContours()
    {
        for (int i = 0; i < _contouredAgents.Count; i++)
            SetContour(_contouredAgents[i], null);

        _labelsVM?.Clear();
        _contouredAgents.Clear();
        _highlightActive = false;
        _toggledOn = false;
        _refreshTimer = 0f;
    }

    public override void OnMissionModeChange(MissionMode oldMissionMode, bool atStart)
    {
        base.OnMissionModeChange(oldMissionMode, atStart);

        if (MissionHelpers.IsCombatMode(oldMissionMode) && !MissionHelpers.IsCombatMode(Mission.Mode))
            ClearContours();
    }

    public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
    {
        base.OnAgentRemoved(affectedAgent, affectorAgent, agentState, blow);

        if (affectedAgent == null)
            return;

        int index = _contouredAgents.IndexOf(affectedAgent);

        if (index < 0)
            return;

        SetContour(affectedAgent, null);   // no IsActive() gate - State is already Killed/Unconscious here
        _contouredAgents.RemoveAt(index);
    }

    public override void OnMissionScreenFinalize()
    {
        ClearContours();

        if (_layer != null)
        {
            if (_movie != null)
                _layer.ReleaseMovie(_movie);

            MissionScreen.RemoveLayer(_layer);
        }

        _labelsVM?.OnFinalize();
        _layer = null;
        _movie = null;
        _labelsVM = null;
        base.OnMissionScreenFinalize();
    }
}
