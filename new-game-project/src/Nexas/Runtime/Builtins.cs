using System.Collections.Generic;

namespace Nexas.Runtime;

/// <summary>
/// Names of the NeXAS built-ins Majikoi S uses (see re/builtins.md for the evidence).
/// Ids without a known meaning are fn_NNN.
/// </summary>
public static class Builtins
{
    public const int PlayMovie = 3;
    public const int Wait = 5;
    public const int Random = 4;
    public const int JumpScriptB = 64;
    public const int CallLabelA = 65;
    public const int ReturnLabel = 66;
    public const int StringLength = 428;
    public const int WaitButton = 88;
    public const int TransitionB = 127;
    public const int TransitionA = 165;
    public const int MakeButton = 326;
    public const int BgmPlayB = 381;
    public const int SystemVoice = 420;
    public const int SystemVoiceStop = 421;
    public const int SystemVoiceWait = 422;
    public const int CameraZoom = 191;
    public const int ChoiceClear = 12;
    public const int DebugNotice = 29;
    public const int PreloadImage = 35;
    public const int JumpScript = 61;
    public const int CallSystem = 63;
    public const int ChoiceAdd = 86;
    public const int ChoiceShow = 87;
    public const int BeginMessage = 90;
    public const int CloseMessage = 91;
    public const int ShowMessage = 93;
    public const int DebugError = 98;
    public const int ScreenColor = 109;
    
    
    public const int ScreenFade = 177;
    public const int ScreenFlashB = 178;
    public const int ScreenTintA = 179;
    public const int ScreenTintB = 180;
    public const int ScreenShake = 181;
    public const int StandShow = 226;
    public const int StandHide = 228;
    public const int StandSwap = 229;
    public const int StandChange = 230;
    public const int StandsClear = 232;
    public const int StandMotion = 233;
    public const int StandScale = 235;
    public const int StandRotate = 237;
    public const int StandQuake = 243;
    public const int StandShake = 251;
    public const int StandFade = 252;
    public const int StandStopMotionA = 277;
    public const int StandStopMotionB = 278;
    public const int LayerLoadImage = 284;
    public const int LayerLoadSpm = 285;
    public const int LayerLoadNmv = 295;
    public const int LayersClear = 296;
    public const int LayerMove = 297;
    public const int LayerScale = 301;
    public const int LayerRotate = 303;
    public const int LayerRotate3D = 306;
    public const int LayerFade = 318;
    public const int LayerClear = 329;
    public const int LayerFreeze = 353;
    public const int LayerUnfreeze = 354;
    public const int LayerReset = 359;
    public const int LayerResetB = 360;
    public const int BgmPlay = 382;
    public const int BgmFadeOut = 383;
    public const int BgmVolume = 384;
    public const int BgmWait = 387;
    public const int SePlay = 395;
    public const int SeStop = 396;
    public const int SeVolume = 397;
    public const int SeWait = 398;
    public const int SetSpeaker = 425;
    public const int PrepareMessageText = 426;
    public const int TagValue = 427;

    public static readonly IReadOnlyDictionary<int, string> Names = new Dictionary<int, string>
    {
        [3] = "PlayMovie",
        [5] = "Wait",
        [4] = "Random",
        [64] = "JumpScriptB",
        [65] = "CallLabelA",
        [66] = "ReturnLabel",
        [428] = "StringLength",
        [88] = "WaitButton",
        [326] = "MakeButton",
        [381] = "BgmPlayB",
        [420] = "SystemVoice",
        [421] = "SystemVoiceStop",
        [422] = "SystemVoiceWait",
        [191] = "CameraZoom",
        [12] = "ChoiceClear",
        [29] = "DebugNotice",
        [35] = "PreloadImage",
        [61] = "JumpScript",
        [63] = "CallSystem",
        [86] = "ChoiceAdd",
        [87] = "ChoiceShow",
        [90] = "BeginMessage",
        [91] = "CloseMessage",
        [93] = "ShowMessage",
        [98] = "DebugError",
        [109] = "ScreenColor",
        [127] = "TransitionB",
        [165] = "TransitionA",
        [177] = "ScreenFade",
        [178] = "ScreenFlashB",
        [179] = "ScreenTintA",
        [180] = "ScreenTintB",
        [181] = "ScreenShake",
        [226] = "StandShow",
        [228] = "StandHide",
        [229] = "StandSwap",
        [230] = "StandChange",
        [232] = "StandsClear",
        [233] = "StandMotion",
        [235] = "StandScale",
        [237] = "StandRotate",
        [243] = "StandQuake",
        [251] = "StandShake",
        [252] = "StandFade",
        [277] = "StandStopMotionA",
        [278] = "StandStopMotionB",
        [284] = "LayerLoadImage",
        [285] = "LayerLoadSpm",
        [295] = "LayerLoadNmv",
        [296] = "LayersClear",
        [297] = "LayerMove",
        [301] = "LayerScale",
        [303] = "LayerRotate",
        [306] = "LayerRotate3D",
        [318] = "LayerFade",
        [329] = "LayerClear",
        [353] = "LayerFreeze",
        [354] = "LayerUnfreeze",
        [359] = "LayerReset",
        [360] = "LayerResetB",
        [382] = "BgmPlay",
        [383] = "BgmFadeOut",
        [384] = "BgmVolume",
        [387] = "BgmWait",
        [395] = "SePlay",
        [396] = "SeStop",
        [397] = "SeVolume",
        [398] = "SeWait",
        [425] = "SetSpeaker",
        [426] = "PrepareMessageText",
        [427] = "TagValue",
    };

    public static string NameOf(int id) => Names.TryGetValue(id, out string? name) ? name : $"fn_{id:000}";
}
