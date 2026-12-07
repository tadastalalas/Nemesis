using TaleWorlds.Localization;

namespace Nemesis.Core;

// Voice-line subtitles are data, not code: _Module\ModuleData\module_strings.xml (GameText "nem_voice_<voice>_general").
internal static class Texts
{
    #region Settings
    public static readonly TextObject ModName = new(Ids.ModName);
    #endregion

    internal static class Ids
    {
        #region Settings
        public const string ModName = "{=NEM_16LehwG}Nemesis";
        public const string GroupTaunts = "{=NEM_J85Y0im}Lord taunts";
        public const string LordTaunts = "{=NEM_nQyLR1I}Lord Taunts";
        public const string LordTauntsHint = "{=NEM_t2kaGhc}Enemy lords in battle shout taunts and insults at you when you are near and they can see you. [Default: enabled]";
        public const string HitReactions = "{=NEM_tfgPEhm}Hit Reactions";
        public const string HitReactionsHint = "{=NEM_MpiQkTq}Enemy lords shout when you hit them, block them or wound their horse, and when you or your horse are hit or you block an attack near them. [Default: enabled]";
        public const string TournamentReactions = "{=NEM_LcwkvVk}Tournament Reactions";
        public const string TournamentReactionsHint = "{=NEM_cUOL9MI}Lords you face in your tournament matches react to hits and blocks too, half as often as in battle. [Default: enabled]";
        public const string SpeakerName = "{=NEM_ZafpmuF}Speaker Name";
        public const string SpeakerNameHint = "{=NEM_BOImtZL}Shows an icon and the name of the speaking lord above his head, in the colour of his relation with you. [Default: enabled]";
        public const string SpeakerPortrait = "{=NEM_WC8Tox1}Speaker Portrait And Text";
        public const string SpeakerPortraitHint = "{=NEM_bvkm9DB}Shows the portrait, the name and the words of a taunting lord on the left side of the screen. [Default: enabled]";
        public const string GroupRelations = "{=NEM_KOcPkwp}Relations";
        public const string TrueNobleOpinion = "{=NEM_dZ59537}True Noble Opinion";
        public const string TrueNobleOpinionHint = "{=NEM_Z1c813M}Every lord has his own relation with you. Without it, the game uses the clan leader's relation for the whole clan. [Default: enabled]";
        public const string PrisonerReleaseBonus = "{=NEM_GJ5Alch}Prisoner Release Bonus";
        public const string PrisonerReleaseBonusHint = "{=NEM_jgBAE9J}A captured lord you let go in conversation gains 5 more relation with you, on top of the game's own bonus. [Default: enabled]";
        public const string GroupHighlight = "{=NEM_N8CIdCJ}Hero highlight";
        public const string HeroHighlight = "{=NEM_w8Rj1H9}Hero Highlight";
        public const string HeroHighlightHint = "{=NEM_IV7t4gE}Outlines heroes in battle in their role colour while the highlight key is held or toggled. Ignored while All Heroes Are Visible In Battle is enabled: its highlight is used instead. [Default: enabled]";
        public const string HighlightMode = "{=NEM_paXGfpT}Highlight Mode";
        public const string HighlightModeHint = "{=NEM_WcisrDZ}Hold: highlights only while the key is held. Toggle: press once to turn on, press again to turn off. [Default: Hold]";
        public const string ModeHold = "{=NEM_eg2lucb}Hold";
        public const string ModeToggle = "{=NEM_CeRLoN1}Toggle";
        public const string KeyboardKey = "{=NEM_hPrEwaj}Keyboard Key";
        public const string KeyboardKeyHint = "{=NEM_eCpmUAn}Keyboard / mouse key that triggers the highlight. Works at the same time as the controller button. [Default: Left Alt]";
        public const string ControllerKey = "{=NEM_vmz5oMa}Controller Button";
        public const string ControllerKeyHint = "{=NEM_5rjyHHx}Controller button that triggers the highlight. None avoids clashing with vanilla combat bindings. [Default: None]";
        public const string HighlightDistance = "{=NEM_apiu6Vn}Highlight Distance";
        public const string HighlightDistanceHint = "{=NEM_Enu4Cbi}Heroes further than this from the camera are not outlined. [Default: 30]";
        public const string ShowNames = "{=NEM_L5RpCky}Show Names";
        public const string ShowNamesHint = "{=NEM_mewAaNf}Show the hero's name above their head while highlighted, in the same colour as the outline. [Default: enabled]";
        public const string GroupTechnical = "{=NEM_YvJuS4A}Technical settings";
        public const string LoggingEnabled = "{=NEM_EPgfBuj}Logging for debugging";
        public const string LoggingEnabledHint = "{=NEM_cOm2InX}Logging for debugging (English only). [Default: disabled]";
        #endregion

        #region Keyboard keys
        public const string KeyNone = "{=NEM_o4ZF9Qh}None";
        public const string KeyLeftAlt = "{=NEM_zOqyyAb}Left Alt";
        public const string KeyRightAlt = "{=NEM_lequXA4}Right Alt";
        public const string KeyLeftCtrl = "{=NEM_QdroNOb}Left Ctrl";
        public const string KeyRightCtrl = "{=NEM_IEHHt6j}Right Ctrl";
        public const string KeyLeftShift = "{=NEM_YBuCfbG}Left Shift";
        public const string KeyRightShift = "{=NEM_cuYhUIO}Right Shift";
        public const string KeyCapsLock = "{=NEM_3ujeHBv}Caps Lock";
        public const string KeyTilde = "{=NEM_ei0zJoG}Tilde (~)";
        public const string KeySpace = "{=NEM_LJCidZ3}Space";
        public const string KeyMiddleMouse = "{=NEM_cO2KePR}Middle Mouse Button";
        public const string KeyMouse4 = "{=NEM_mozXjGC}Mouse Button 4";
        public const string KeyMouse5 = "{=NEM_GAcZlri}Mouse Button 5";
        #endregion

        #region Controller buttons
        public const string PadLeftBumper = "{=NEM_ENPZWte}Left Bumper (LB)";
        public const string PadRightBumper = "{=NEM_KfIp8Sx}Right Bumper (RB)";
        public const string PadLeftTrigger = "{=NEM_aHdaJR8}Left Trigger (LT)";
        public const string PadRightTrigger = "{=NEM_9JHJ1EE}Right Trigger (RT)";
        public const string PadLeftStick = "{=NEM_oGPdjkW}Left Stick Click (L3)";
        public const string PadRightStick = "{=NEM_QqkV6o2}Right Stick Click (R3)";
        public const string PadView = "{=NEM_yDPwAuG}View / Back";
        public const string PadMenu = "{=NEM_l3btXlP}Menu / Start";
        public const string PadDPadUp = "{=NEM_Bx4zCGO}D-Pad Up";
        public const string PadDPadDown = "{=NEM_kbQ04B0}D-Pad Down";
        public const string PadDPadLeft = "{=NEM_5MZvzqF}D-Pad Left";
        public const string PadDPadRight = "{=NEM_viwHpzv}D-Pad Right";
        public const string PadFaceUp = "{=NEM_Ss0fYJO}Face Up (Y)";
        public const string PadFaceDown = "{=NEM_b1pzTR2}Face Down (A)";
        public const string PadFaceLeft = "{=NEM_n9oHHHQ}Face Left (X)";
        public const string PadFaceRight = "{=NEM_Pd00e5H}Face Right (B)";
        #endregion
    }
}
