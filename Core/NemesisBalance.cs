using TaleWorlds.Library;

namespace Nemesis.Core;

// Every gameplay number of the mod. Player toggles live in ModConfiguration, not here.
internal static class NemesisBalance
{
    #region Lord taunts
    // Random time between two general shouts of the same lord, in seconds.
    internal const float GeneralShoutIntervalMin = 15f;
    internal const float GeneralShoutIntervalMax = 45f;

    // A lord shouts a general taunt only when the player is closer than this (metres) and in his line of sight.
    internal const float GeneralShoutRange = 30f;

    // Lords this close to the player (metres) may react to hits the player takes, deals or blocks.
    internal const float NearbyLordRange = 20f;

    // Damage above this counts as a hit; exactly 0 counts as a block.
    internal const int HitDamageThreshold = 5;
    internal const int HorseHitDamageThreshold = 10;

    // Chance (out of ChanceRollMax) that a lord reacts to a hit or a block.
    internal const int ReactionChance = 70;
    // Laugh (ShoutAction.Laugh): no hit raises it today.
    internal const int LaughReactionChance = 80;
    internal const int DefaultReactionChance = 100;
    internal const int ChanceRollMax = 100;
    // Less talking in tournaments: the chance is divided by this.
    internal const int TournamentChanceDivisor = 2;

    // How long a shout blocks the next one and shows the speaker (seconds). Longer voice lines finish playing anyway.
    internal const float GeneralShoutDuration = 6.5f;
    internal const float LaughDuration = 3f;
    internal const float OnHitShoutDuration = 4f;

    // Voice files: pitch variants per voice (-p1 .. -p4, 0 = unchanged) and general lines per voice (1..100).
    internal const int PitchVariantCount = 5;
    internal const int VoiceLinesPerCategory = 100;

    // Line of sight ray (metres).
    internal const float LineOfSightRayOffset = 0.01f;
    internal const float LineOfSightRayThickness = 0.01f;
    #endregion

    #region Speaker name and hero name labels
    // Height of a name above the eyes (metres).
    internal const float HeadLabelOffset = 0.6f;
    internal const float HeadLabelOffsetMounted = 0.8f;

    // The speaker icon + name starts this far left of the head point (screen units).
    internal const float SpeakerScreenOffsetX = 30f;

    // The speaker name fades out linearly up to this distance from the player (metres).
    internal const float SpeakerFadeDistance = 100f;

    // Font and icon size by distance from the player: below SpeakerSizeDistances[i] -> SpeakerFontSizes[i] / SpeakerIconSizes[i];
    // farther than the last distance -> the last size.
    internal static readonly float[] SpeakerSizeDistances = [10f, 15f, 20f, 25f, 30f, 35f, 40f, 50f, 60f, 70f, 80f, 90f, 100f];
    internal static readonly int[] SpeakerFontSizes = [20, 19, 18, 17, 16, 15, 14, 13, 12, 11, 10, 9, 8, 7];
    internal static readonly int[] SpeakerIconSizes = [25, 24, 23, 22, 21, 20, 19, 18, 17, 16, 15, 14, 13, 12];
    #endregion

    #region Relations
    // Relation colour: the first i with relation < RelationColorUpperBounds[i] gives RelationColors[i]
    // (upper bound 1 = exactly 0, 101 = up to 100). Above every bound -> RelationColorDefault.
    internal static readonly int[] RelationColorUpperBounds = [-80, -60, -40, -20, 0, 1, 20, 40, 60, 80, 101];
    internal static readonly string[] RelationColors =
    [
        "#C93421FF", "#D47052FF", "#E3A38BFF", "#F3D2C2FF", "#F9F0EBFF",
        "#FFFFFFFF",
        "#EDF4ECFF", "#BED9BBFF", "#93C090FF", "#72B074FF", "#419550FF"
    ];
    internal const string RelationColorDefault = "#FFFFFFFF";

    // Extra relation when the player lets a captured lord go in conversation (vanilla gives its own +4 too).
    internal const int PrisonerReleaseRelationBonus = 5;
    internal const int RelationMin = -100;
    internal const int RelationMax = 100;
    #endregion

    #region Hero highlight (port of All Heroes Are Visible In Battle; keep in sync)
    internal const float RescanInterval = 20f;
    // The first scan of a mission runs this long after combat starts (seconds).
    internal const float FirstRescanDelay = 1f;
    internal const float HighlightRefreshInterval = 0.25f;

    internal static readonly uint CompanionColor = new Color(0f, 0.85f, 0.1f).ToUnsignedInteger();
    internal static readonly uint FriendlyLordColor = new Color(1f, 1f, 0f).ToUnsignedInteger();
    internal static readonly uint EnemyLordColor = new Color(1f, 0f, 0f).ToUnsignedInteger();
    internal static readonly uint CaptainColor = new Color(0.2f, 0.4f, 1f).ToUnsignedInteger();
    internal static readonly uint GeneralColor = new Color(0f, 1f, 1f).ToUnsignedInteger();

    internal const string CompanionHex = "#00D91AFF";
    internal const string FriendlyLordHex = "#FFFF00FF";
    internal const string EnemyLordHex = "#FF0000FF";
    internal const string CaptainHex = "#3366FFFF";
    internal const string GeneralHex = "#00FFFFFF";
    #endregion
}
