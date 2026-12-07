using System.Collections.Generic;
using Nemesis.Core;
using Nemesis.Diagnostics;
using Nemesis.UI;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace Nemesis.Missions;

// NEM-FEATURE: The speaking lord: his voice, an icon + name above his head and the portrait + words side panel | gate: Campaign.Current; setting:SpeakerNameEnabled (name, Battle mode), setting:SpeakerPortraitEnabled (side panel, Battle mode, general taunts)
[DefaultView]
public class NemesisMissionView : MissionView
{
    private const string LayerName = "Nemesis";
    private const int LayerOrder = 100;
    private const string MovieName = "NemesisMissionHUD";

    private static NemesisMissionView? _instance;

    private GauntletLayer? _layer;
    private GauntletMovieIdentifier? _movie;
    private NemesisMissionVM? _dataSource;

    // The lord who is shouting; set from ActivateNemesis until the countdown ends. Blocks other shouts meanwhile.
    private Agent? _speaker;
    private SoundEvent? _soundEvent;
    private float _shoutTimeLeft;

    // Voice lines that outlast their countdown keep playing; they are released when they stop.
    private readonly List<SoundEvent> _finishingSounds = [];

    internal static NemesisMissionView? Instance => _instance;

    // True while Nemesis shows this agent's name above his head. Called every frame by the name labels
    // (Nemesis's own and All Heroes Are Visible In Battle's): no allocation.
    internal static bool IsSpeakerNameShown(Agent agent)
    {
        NemesisMissionView? view = _instance;

        return view != null && agent != null && agent == view._speaker && view._dataSource != null && view._shoutTimeLeft > 0f
               && view.Mission != null && view.Mission.Mode == MissionMode.Battle && ModSettings.SpeakerNameEnabled;
    }

    // Only campaign missions get the layer (replaces the old delayed screen init).
    public override void OnMissionScreenInitialize()
    {
        base.OnMissionScreenInitialize();

        if (Campaign.Current == null)
            return;

        _dataSource = new NemesisMissionVM();
        _layer = new GauntletLayer(LayerName, LayerOrder);
        _movie = _layer.LoadMovie(MovieName, _dataSource);
        MissionScreen.AddLayer(_layer);
        _instance = this;
    }

    public override void OnMissionScreenTick(float dt)
    {
        base.OnMissionScreenTick(dt);

        ReleaseFinishedSounds();

        if (_speaker == null)
            return;

        // Real frame time, so the countdown lasts as long as before.
        _shoutTimeLeft -= dt;
        if (_shoutTimeLeft <= 0f)
        {
            EndShout();
            return;
        }

        if (Agent.Main == null)
            return;

        if (!_speaker.IsActive())
        {
            // The lord fell while speaking: stop his voice and hide him.
            ReleaseSound(_soundEvent);
            _soundEvent = null;
            HideSpeaker();
            return;
        }

        // The voice follows the moving lord.
        _soundEvent?.SetPosition(_speaker.Position);

        UpdateSpeakerName();
    }

    internal void ActivateNemesis(Agent agent, ShoutAction action)
    {
        if (agent == null || Hero.MainHero == null || Mission == null || _dataSource == null)
            return;

        // One speaker at a time.
        if (_speaker != null || _soundEvent != null)
            return;

        Hero? hero = MissionHelpers.GetAgentHero(agent);
        if (hero == null)
            return;

        if (!NemesisVoices.TryPickVoice(agent, hero, action, out string eventName, out float duration, out string subtitle))
        {
            NemLog.Debug(hero.Name + " has no culture; no voice for " + action + ".");
            return;
        }

        _speaker = agent;
        _shoutTimeLeft = duration;

        int relation = CharacterRelationManager.GetHeroRelation(Hero.MainHero, hero);
        if (NemLog.IsDebugEnabled) NemLog.Debug(hero.Name + " (" + hero.StringId + ", relation " + relation + ") shouts " + eventName + ".");

        _soundEvent = SoundEvent.CreateEvent(SoundEvent.GetEventIdFromString(eventName), Mission.Scene);
        _soundEvent.SetPosition(agent.Position);
        _soundEvent.Play();

        if (Mission.Mode == MissionMode.Battle)
        {
            _dataSource.Color = RelationHelper.GetColorByRelation(relation);
            _dataSource.HeroName = hero.Name.ToString();

            // Portrait + words only for general taunts.
            if (action == ShoutAction.General && ModSettings.SpeakerPortraitEnabled)
            {
                if (hero.CharacterObject != null)
                    _dataSource.ImageIdentifier = new CharacterImageIdentifierVM(CharacterCode.CreateFrom(hero.CharacterObject));

                _dataSource.VoiceLineText = subtitle;
                _dataSource.IsVisibleImage = true;
            }
            else
            {
                _dataSource.IsVisibleImage = false;
            }
        }

        // The lord looks at the player while shouting.
        if (Agent.Main != null)
            agent.AgentVisuals?.SetLookDirection(Agent.Main.GetEyeGlobalPosition());
    }

    private void UpdateSpeakerName()
    {
        if (_dataSource == null || _speaker == null || Agent.Main == null)
            return;

        if (Mission.Mode != MissionMode.Battle || !ModSettings.SpeakerNameEnabled)
        {
            _dataSource.IsVisible = false;
            return;
        }

        Vec3 position = _speaker.Position;
        position.z = _speaker.GetEyeGlobalPosition().z + (_speaker.HasMount && _speaker.MountAgent != null ? NemesisBalance.HeadLabelOffsetMounted : NemesisBalance.HeadLabelOffset);

        float screenX = 0f;
        float screenY = 0f;
        float depth = 0f;
        MBWindowManager.WorldToScreen(MissionScreen.CombatCamera, position, ref screenX, ref screenY, ref depth);

        // Behind the camera.
        if (depth <= 0f)
        {
            _dataSource.IsVisible = false;
            return;
        }

        _dataSource.IsVisible = true;
        _dataSource.ScreenPositionX = screenX - NemesisBalance.SpeakerScreenOffsetX;
        _dataSource.ScreenPositionY = screenY;

        // Fades out with distance; font and icon shrink.
        float distance = Agent.Main.Position.Distance(_speaker.Position);
        if (distance > NemesisBalance.SpeakerFadeDistance)
            distance = NemesisBalance.SpeakerFadeDistance;

        _dataSource.AlphaFactor = (NemesisBalance.SpeakerFadeDistance - distance) / NemesisBalance.SpeakerFadeDistance;

        int sizeIndex = GetSizeIndex(distance);
        int iconSize = NemesisBalance.SpeakerIconSizes[sizeIndex];
        _dataSource.FontSize = NemesisBalance.SpeakerFontSizes[sizeIndex];
        _dataSource.Width = iconSize;
        _dataSource.Height = iconSize;
    }

    private static int GetSizeIndex(float distance)
    {
        float[] distances = NemesisBalance.SpeakerSizeDistances;
        for (int i = 0; i < distances.Length; i++)
        {
            if (distance < distances[i])
                return i;
        }

        return distances.Length;
    }

    // The countdown ended: hide the speaker and allow the next shout. A voice that is still playing finishes.
    private void EndShout()
    {
        HideSpeaker();

        if (_soundEvent != null && _soundEvent.IsPlaying())
            _finishingSounds.Add(_soundEvent);
        else
            ReleaseSound(_soundEvent);

        _soundEvent = null;
        _speaker = null;
        _shoutTimeLeft = 0f;
    }

    private void HideSpeaker()
    {
        if (_dataSource == null)
            return;

        _dataSource.IsVisible = false;
        _dataSource.IsVisibleImage = false;
    }

    private void ReleaseFinishedSounds()
    {
        for (int i = _finishingSounds.Count - 1; i >= 0; i--)
        {
            SoundEvent sound = _finishingSounds[i];
            if (sound.IsPlaying())
                continue;

            ReleaseSound(sound);
            _finishingSounds.RemoveAt(i);
        }
    }

    // Release also stops a sound that is still playing.
    private static void ReleaseSound(SoundEvent? sound) => sound?.Release();

    private void ReleaseAllSounds()
    {
        ReleaseSound(_soundEvent);
        _soundEvent = null;

        for (int i = 0; i < _finishingSounds.Count; i++)
            ReleaseSound(_finishingSounds[i]);

        _finishingSounds.Clear();
        _speaker = null;
        _shoutTimeLeft = 0f;
    }

    protected override void OnEndMission()
    {
        ReleaseAllSounds();
        base.OnEndMission();
    }

    public override void OnRemoveBehavior()
    {
        ReleaseAllSounds();
        ReleaseInstance();
        base.OnRemoveBehavior();
    }

    public override void OnMissionScreenFinalize()
    {
        ReleaseAllSounds();

        if (_layer != null)
        {
            if (_movie != null)
                _layer.ReleaseMovie(_movie);

            MissionScreen.RemoveLayer(_layer);
        }

        _dataSource?.OnFinalize();
        _layer = null;
        _movie = null;
        _dataSource = null;
        ReleaseInstance();

        base.OnMissionScreenFinalize();
    }

    // The static reference must not keep a finished mission alive.
    private void ReleaseInstance()
    {
        if (_instance == this)
            _instance = null;
    }
}
