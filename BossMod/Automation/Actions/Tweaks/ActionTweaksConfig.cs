using Dalamud.Interface;

namespace BossMod;

[ConfigKey("actions.tweaks")]
[ConfigDisplay(Name = "技能调整", Order = 4)]
public sealed class ActionTweaksConfig : ConfigNode
{
    [SectionStart("Actions", icon: FontAwesomeIcon.Bolt)]
    // TODO: consider exposing max-delay to config; 0 would mean 'remove all delay', max-value would mean 'disable'
    [PropertyDisplay("移除瞬发技能因延迟引起的额外动画锁定延迟（请阅读提示！）", tooltip: "请不要与XivAlexander或NoClippy一起使用——如果检测到这些工具，它应会自动禁用，但请务必先检查！")]
    public bool RemoveAnimationLockDelay = false;

    [PropertyDisplay("Animation lock max. simulated delay (read tooltip!)", tooltip: "Configures the maximum simulated delay in milliseconds when using animation lock removal - this is required and cannot be reduced to zero. 20ms allows triple-weaving; 26ms or more prevents it. The minimum of 20ms has been accepted by FFLogs and should not cause issues with your logs.", depends: nameof(RemoveAnimationLockDelay))]
    [PropertySlider(20, 50, Speed = 0.1f)]
    public int AnimationLockDelayMax = 20;

    [PropertyDisplay("Remove extra framerate-induced cooldown delay", tooltip: "Adjusts cooldowns and animation locks so queued actions go off immediately, whatever your framerate")]
    public bool RemoveCooldownDelay = false;

    [PropertyDisplay("Use custom queueing for manually pressed actions", tooltip: "Sends the actions you press through BossMod's own queue, so they don't clash with the actions BossMod presses itself (cooldown plans, automovement) and can't make you triple-weave or drift your GCD.\nRequired for smart ability targeting, dash safety on manual dashes, the camera-aligned dash options and the pre-pull safeguards in the job sections.\nActions pressed by Rotation Solver Reborn don't go through this queue.")]
    public bool UseManualQueue2 = false;

    public enum ModifierKey
    {
        [PropertyDisplay("无")]
        None,
        [PropertyDisplay("控制")]
        Ctrl,
        [PropertyDisplay("Alt")]
        Alt,
        [PropertyDisplay("Shift")]
        Shift,
        [PropertyDisplay("左右键同时按下")]
        M12
    }

    [PropertyDisplay("Automatically manage auto attacks", tooltip: "This setting prevents starting autos early during countdown, starts them automatically at pull, when switching targets and when using any actions that don't explicitly cancel autos.")]
    public bool AutoAutos = false;

    [PropertyDisplay("Automatically dismount to execute actions")]
    public bool AutoDismount = true;

    [PropertyDisplay("当目标死亡时自动打断读条")]
    public bool CancelCastOnDeadTarget = false;

    [SectionStart("Movement", icon: FontAwesomeIcon.Running)]
    [PropertyDisplay("Prevent movement while casting", tooltip: "Ignored while Rotation Solver Reborn's autorotation is active", tags: ["slidecast"])]
    public bool PreventMovingWhileCasting = false;

    [PropertyDisplay("Hold to allow movement while casting", tooltip: "While this is held, you can move even though movement while casting is prevented.", tags: ["slidecast"], depends: nameof(PreventMovingWhileCasting))]
    public ModifierKey MoveEscapeHatch = ModifierKey.None;

    [PropertyDisplay("Pyretic safety threshold", tooltip: "Prevents movement, and the actions BossMod presses (custom queueing, cooldown plans, automovement), when pyretic-like mechanics are imminent. Set to 0 to disable, otherwise increase the threshold depending on your ping.", format: "%.2f s")]
    [PropertySlider(0, 10, Speed = 0.01f)]
    public float PyreticThreshold = 1.0f;

    public bool SmartTargeting = false;

    [PropertyDisplay("Auto misdirection threshold", tooltip: "Prevents movement under misdirection if the angle between normal and misdirected movement is greater than this threshold. Set to 180 to disable.", format: "%.0f°")]
    [PropertySlider(0, 180)]
    public float MisdirectionThreshold = 180f;

    [PropertyDisplay("使用技能后恢复角色面向")]
    public bool RestoreRotation = false;

    [PropertyDisplay("Try to prevent dashing into AOEs", tooltip: "Stops BossMod from pressing a targeted dash (like WAR Onslaught) from a cooldown plan or automovement if it would move you into a dangerous area. May not work as expected in instances that do not have modules.\n\nThis option will also apply to manually pressed dashes if you have \"Use custom queueing for manually pressed actions\" enabled.")]
    public bool DashSafety = true;

    [PropertyDisplay("Apply to all dashes, not just gap closers", tooltip: "Includes backdashes (e.g. SAM Yaten), teleports (e.g. NIN Shukuchi), and fixed-length dashes (e.g. DRG Elusive Jump)", depends: nameof(DashSafety))]
    public bool DashSafetyExtra = true;

    [SectionStart("Targeting", icon: FontAwesomeIcon.Crosshairs)]
    [PropertyDisplay("Use actions on mouseover target")]
    public bool PreferMouseover = false;

    [PropertyDisplay("Allow forbidding targets", tooltip: "Some modules want to prevent attacking certain targets, for example to prevent an early enrage. Blocks the actions BossMod presses (including custom queueing), stops auto-attacks and cancels casts at forbidden targets. Auto-attacks and cast cancelling also apply while automovement is active, even with this off.")]
    public bool PreventForbiddenTargets2 = false;

    public enum GroundTargetingMode
    {
        [PropertyDisplay("通过额外点击手动选择位置（正常游戏行为）")]
        Manual,

        [PropertyDisplay("在当前鼠标位置施放")]
        AtCursor,

        [PropertyDisplay("在选定目标的位置施放")]
        AtTarget
    }
    [PropertyDisplay("地面目标技能的自动目标选择")]
    public GroundTargetingMode GTMode = GroundTargetingMode.Manual;

    public bool ActivateAnticheat = true;

    private static bool _rsrEnabled;
    private static long _rsrNextCheck;

    internal static bool IsRSREnabled()
    {
        var now = Environment.TickCount64;
        if (now < _rsrNextCheck)
        {
            return _rsrEnabled;
        }

        _rsrNextCheck = now + 1000;
        _rsrEnabled = false;
        try
        {
            const string rsrName = "Rotation Solver Reborn";
            foreach (var p in Service.PluginInterface.InstalledPlugins)
            {
                if ((p.Name.Equals(rsrName, StringComparison.OrdinalIgnoreCase) || p.InternalName.Equals(rsrName, StringComparison.OrdinalIgnoreCase)) && p.IsLoaded)
                {
                    _rsrEnabled = true;
                    break;
                }
            }
        }
        catch
        {

        }
        return _rsrEnabled;
    }
}
