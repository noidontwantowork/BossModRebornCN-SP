namespace BossMod;

[ConfigKey("actions.pld")]
[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class PLDConfig : ConfigNode
{
    [PropertyDisplay("Prevent use of 'Holy Spirit' too early when in pre-pull", tooltip: "Stops a Holy Spirit you press during the countdown from going off too early. Only works while 'Use custom queueing for manually pressed actions' is on.")]
    public bool ForbidEarlyHolySpirit = true;

    [PropertyDisplay("Prevent use of 'Shield Lob' too early when in pre-pull (if Holy Spirit is not unlocked)", tooltip: "Stops a Shield Lob you press during the countdown from going off too early. Only works while 'Use custom queueing for manually pressed actions' is on.")]
    public bool ForbidEarlyShieldLob = true;

    public enum WingsBehavior : uint
    {
        [PropertyDisplay("游戏默认（角色相对，向后）")]
        Default = 0,

        [PropertyDisplay("角色相对，向前")]
        CharacterForward = 1,

        [PropertyDisplay("镜头相对，向后")]
        CameraBackward = 2,

        [PropertyDisplay("镜头相对，向前")]
        CameraForward = 3,
    }

    [PropertyDisplay("Passage of Arms direction", tooltip: "Only works while 'Use custom queueing for manually pressed actions' is on.")]
    public WingsBehavior Wings = WingsBehavior.Default;
}
