namespace Nemesis.Core;

// What a lord shouts about. The values are part of the sound event names (f1_onhit_11, m3_haha_2): never change them.
internal enum ShoutAction
{
    None = 0,
    General = 1,
    Laugh = 2,
    PlayerHit = 11,
    PlayerBlocked = 12,
    PlayerHorseHit = 13,
    LordHit = 21,
    LordBlocked = 22,
    LordHorseHit = 23
}
