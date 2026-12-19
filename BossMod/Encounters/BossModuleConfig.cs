using Dalamud.Interface;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BossMod;

[ConfigDisplay(Name = "Boss模块和雷达", Order = 1)]
public sealed class BossModuleConfig : ConfigNode
{
    public bool RadarResize;

    public override void DrawCustom(UITree tree, WorldState ws)
    {
        if (UIMisc.M3Button("Recenter Window"))
        {
            Service.BossModWindow?.RecenterWindow();
        }
    }

    [SectionStart("Boss modules", icon: FontAwesomeIcon.PuzzlePiece)]
    // boss module settings
    [PropertyCombo(["Dummy (dev work only)", "Work in progress", "Contributed", "Verified", "AI support"])]
    [PropertyDisplay("Minimal maturity for the module to be loaded", tooltip: "Some modules will have the \"WIP\" status and will not automatically load unless you change this")]
    public BossModuleInfo.Maturity MinMaturity = BossModuleInfo.Maturity.WIP;

    // Modules explicitly disabled from Supported fights. Primary actor OIDs are used as unique module IDs.
    public uint[] DisabledModuleOIDs = [];
    [JsonIgnore]
    internal HashSet<uint>? _disabledModuleOIDs;

    [PropertyDisplay("允许模块自动使用技能", tooltip: "示例：模块可以在击退发生前自动使用防击退技能")]
    public bool AllowAutomaticActions = true;

    [PropertyDisplay("在任务搜索器中标记已支持的副本", tooltip: "在已有模块支持的副本（普通与高难任务）的等级要求旁显示「BMR」标签。\n颜色表示该副本可加载首领模块中的最低成熟度：红 = 开发中，蓝 = 已贡献，绿 = 已验证，金 = 支持AI。")]
    public bool ShowDutyFinderIndicator = true;

    [PropertyDisplay("Maximum load distance", tooltip: "A boss module loads only when its boss is within this many yalms of you. Outside duties, a loaded module also unloads once its boss is farther away than this. Values below 100 y are treated as 100 y.", format: "%.0f y")]
    [PropertySlider(100f, 500f, Speed = 0.1f, Logarithmic = true)]
    public float MaxLoadDistance = 500f;

    [SectionStart("Radar window", icon: FontAwesomeIcon.WindowMaximize)]
    // radar window settings
    [PropertyDisplay("启用雷达", separator: true)]
    public bool EnableRadar = true;

    [PropertyDisplay("Show testing radar and hint window", tooltip: "Useful for configuring your radar and hint windows without being inside of a boss encounter", separator: true, depends: nameof(EnableRadar))]
    public bool ShowDemo = false;

    [PropertyDisplay("锁定雷达和提示窗口的移动和鼠标交互")]
    public bool Lock = false;

    [PropertyDisplay("雷达窗口透明背景", tooltip: "在场地之外点击会穿透。拖动场地可移动雷达，右键场地可将雷达重新居中。锁定雷达后所有点击都会穿透。透明效果仅在游戏显示器上生效。")]
    public bool TrishaMode = true;

    [PropertyDisplay("为雷达中的场地添加不透明背景")]
    public bool OpaqueArenaBackground = true;

    [PropertyDisplay("Radar arena scale factor", tooltip: "Scale of the arena inside of the radar window", format: "%.2fx")]
    [PropertySlider(0.1f, 10f, Speed = 0.1f, Logarithmic = true)]
    public float ArenaScale = 1f;

    [PropertyDisplay("Rotate radar to match camera orientation")]
    public bool RotateArena = true;

    [PropertyDisplay("如果旋转地图关闭，则将地图旋转 180°")]
    public bool FlipArena = false;

    [PropertyDisplay("Give radar extra space for rotations", tooltip: "Extra space on the sides of the radar, so its edges aren't clipped while it rotates with your camera, and so the cardinal directions have room.", format: "%.2fx")]
    [PropertySlider(1f, 2f, Speed = 0.1f, Logarithmic = true)]
    public float SlackForRotations = 1.5f;

    [SectionStart("Radar contents", icon: FontAwesomeIcon.MapMarkedAlt)]
    [PropertyDisplay("Show arena border in radar")]
    public bool ShowBorder = true;

    [PropertyDisplay("Change arena border color if player is at risk", tooltip: "Draws the arena border in the Enemy color while you stand where a mechanic is likely to hit you.", depends: nameof(ShowBorder))]
    public bool ShowBorderRisk = true;

    [PropertyDisplay("Show outlines and shadows on various radar markings")]
    public bool ShowOutlinesAndShadows = true;

    [PropertyDisplay("Radar element thickness scale factor", tooltip: "Globally scales the outline thickness of radar elements", format: "%.2fx")]
    [PropertySlider(0.1f, 10f, Speed = 0.1f, Logarithmic = true)]
    public float ThicknessScale = 1f;

    [PropertyDisplay("Actor triangle scale factor", format: "%.2fx")]
    [PropertySlider(0.1f, 10f, Speed = 0.1f)]
    public float ActorScale = 1f;

    [PropertyDisplay("在雷达中显示方位名称")]
    public bool ShowCardinals = false;

    [PropertyDisplay("方位名称字体大小", depends: nameof(ShowCardinals))]
    [PropertySlider(0.1f, 100f, Speed = 1f)]
    public float CardinalsFontSize = 17f;

    [PropertyDisplay("在雷达上显示场景标记")]
    public bool ShowWaymarks = false;

    [PropertyDisplay("场景标记字体大小", depends: nameof(ShowWaymarks))]
    [PropertySlider(0.1f, 100f, Speed = 1f)]
    public float WaymarkFontSize = 22f;

    [PropertyDisplay("在雷达上显示信号（“攻击”、“止步”、“禁止”和形状标记）")]
    public bool ShowSigns = false;

    [PropertyDisplay("始终显示所有存活的队员")]
    public bool ShowIrrelevantPlayers = false;

    [PropertyDisplay("在雷达上为未着色的玩家按职能着色")]
    public bool ColorPlayersBasedOnRole = false;

    [PropertyDisplay("始终显示焦点目标的队友", separator: true)]
    public bool ShowFocusTargetPlayer = false;

    [PropertyDisplay("Show melee range indicator")]
    public bool ShowMeleeRangeIndicator = false;

    [SectionStart("Hints", icon: FontAwesomeIcon.CommentDots)]
    // hint window settings
    [PropertyDisplay("开怪前显示机制提示弹窗", tooltip: "在开怪前显示该战斗的专属提示。单个战斗可永久隐藏，之后可在该战斗的配置窗口中重新启用。")]
    public bool ShowPrePullHints = true;

    [PropertyDisplay("Show text hints in separate window", tooltip: "Separates the radar window from the hints window, allowing you to reposition the hints window")]
    public bool HintsInSeparateWindow = false;

    [PropertyDisplay("Make separate hints window transparent", depends: nameof(HintsInSeparateWindow))]
    public bool HintsInSeparateWindowTransparent = false;

    [PropertyDisplay("显示机制序列和计时提示")]
    public bool ShowMechanicTimers = true;

    [PropertyDisplay("显示团队范围提示")]
    public bool ShowGlobalHints = true;

    [PropertyDisplay("显示玩家提示和警告", separator: true)]
    public bool ShowPlayerHints = true;

    [PropertyDisplay("Bold hint text")]
    public bool BoldHintText = false;

    [PropertyDisplay("文字描边", tooltip: "为提示文字添加深色描边，以便在游戏画面上更清晰地辨认。")]
    public HintOutline HintTextOutline = HintOutline.Off;

    // Persisted separately from module-specific config so every encounter can support "Never show again". Primary actor OIDs are used as unique module IDs.
    public uint[] SuppressedPrePullHintOIDs = [];

    [JsonIgnore]
    internal HashSet<uint>? _suppressedPrePullHintOIDs;

    [SectionStart("3D world projection", icon: FontAwesomeIcon.Cube)]
    [PropertyDisplay("Enable projecting radar into the 3D world")]
    public bool ProjectRadarInto3DWorld = false;

    [PropertyDisplay("Stream-safe world overlays", tooltip: "Draw world overlays through Dalamud instead of the native game UI, for capture tools such as Masked Carnivale. Overlays may appear above the game HUD.", depends: nameof(ProjectRadarInto3DWorld))]
    public bool StreamSafeWorldOverlays = true;

    [PropertyDisplay("Show actor triangles in the 3D world", tooltip: "Show ordinary actor triangles. Mechanic markers, including knockback destinations, remain visible when this is disabled.", depends: nameof(ProjectRadarInto3DWorld))]
    public bool ShowActorTrianglesIn3DWorld = true;

    [PropertyDisplay("Include drawing arena outline into the 3D world", tooltip: "If projecting the radar into the 3D world is enabled, the outline can also be drawn", depends: nameof(ProjectRadarInto3DWorld))]
    public bool EnableArenaOutlineIn3DWorld = true;

    [PropertyDisplay("Allow drawing text and icon billboards into the 3D world", tooltip: "If projecting the radar into the 3D world is enabled, text and icons can also be drawn", depends: nameof(ProjectRadarInto3DWorld))]
    public bool EnableTextIconBillboards = true;

    [PropertyDisplay("Billboard height offset", tooltip: "How many yalms billboards should appear above ground. Includes gazes, text and icons.", depends: nameof(EnableTextIconBillboards), format: "%.1f y")]
    [PropertySlider(0f, 20f, Speed = 0.1f, Logarithmic = true)]
    public float BillboardHeightOffset = 5f;

    public enum HintOutline { Off, Subtle, Strong }

    [PropertyDisplay("Text billboard font size", tooltip: "Change text size of 3D world billboards", depends: nameof(EnableTextIconBillboards))]
    [PropertySlider(17f, 250f, Speed = 0.5f, Logarithmic = true)]
    public float TextBillboardFontSize = 110f;

    [PropertyDisplay("Icon billboard font size", tooltip: "Change icon size of 3D world billboards", separator: true, depends: nameof(EnableTextIconBillboards))]
    [PropertySlider(17f, 250f, Speed = 0.5f, Logarithmic = true)]
    public float IconBillboardFontSize = 110f;

    [SectionStart("Screen and world", icon: FontAwesomeIcon.Desktop)]
    [PropertyDisplay("Pulse screen edges when player is at risk", tooltip: "A glow pulses in the risky arena border color (Enemy color) while a player warning is active. Works independently of the radar and 3D projection settings.")]
    public bool ShowScreenRiskBorder = false;

    [PropertyDisplay("Screen danger pulse intensity", depends: nameof(ShowScreenRiskBorder))]
    [PropertySlider(0f, 10f, Speed = 0.1f)]
    public float ScreenRiskBorderIntensity = 2.5f;

    // misc. settings
    [PropertyDisplay("在游戏中显示移动提示", tooltip: "使用较少，但可以在游戏中显示箭头，指示在某些机制中移动的位置")]
    public bool ShowWorldArrows = false;

    public override void Deserialize(JsonElement j, JsonSerializerOptions ser)
    {
        base.Deserialize(j, ser);
        _disabledModuleOIDs = null;
        _expansionEnabledStates = null;
        _categoryEnabledStates = null;
        _suppressedPrePullHintOIDs = null;
    }

    public bool IsModuleEnabled(uint primaryActorOID) => !DisabledModuleOIDSet().Contains(primaryActorOID);

    public bool IncludeInSupportedFightControls(BossModuleRegistry.Info info)
        => info.Maturity != BossModuleInfo.Maturity.Dummy || MinMaturity == BossModuleInfo.Maturity.Dummy;

    public void SetModuleEnabled(uint primaryActorOID, bool enabled)
    {
        var set = DisabledModuleOIDSet();
        var disabled = set.Contains(primaryActorOID);
        if (enabled == !disabled)
        {
            return;
        }

        if (enabled)
        {
            set.Remove(primaryActorOID);
        }
        else
        {
            set.Add(primaryActorOID);
        }

        PersistDisabledModuleOIDs(set);
        Modified.Fire();
    }

    public void SetModulesEnabled(List<uint> primaryActorOIDs, bool enabled)
    {
        var set = DisabledModuleOIDSet();
        var changed = false;
        var count = primaryActorOIDs.Count;
        for (var i = 0; i < count; ++i)
        {
            changed |= enabled ? set.Remove(primaryActorOIDs[i]) : set.Add(primaryActorOIDs[i]);
        }

        if (changed)
        {
            PersistDisabledModuleOIDs(set);
            Modified.Fire();
        }
    }

    public (bool anyEnabled, bool allEnabled) ModulesEnabledState(List<uint> primaryActorOIDs)
    {
        var set = DisabledModuleOIDSet();
        var anyEnabled = false;
        var allEnabled = true;
        var count = primaryActorOIDs.Count;
        for (var i = 0; i < count; ++i)
        {
            var enabled = !set.Contains(primaryActorOIDs[i]);
            anyEnabled |= enabled;
            allEnabled &= enabled;
        }
        return (anyEnabled, count > 0 && allEnabled);
    }

    public void SetExpansionEnabled(BossModuleInfo.Expansion expansion, bool enabled)
    {
        var set = DisabledModuleOIDSet();
        var changed = false;
        foreach (var info in BossModuleRegistry.RegisteredModules.Values)
        {
            if (info.Expansion != expansion || !IncludeInSupportedFightControls(info))
            {
                continue;
            }
            changed |= enabled ? set.Remove(info.PrimaryActorOID) : set.Add(info.PrimaryActorOID);
        }

        if (changed)
        {
            PersistDisabledModuleOIDs(set);
            Modified.Fire();
        }
    }

    public void SetCategoryEnabled(BossModuleInfo.Category category, bool enabled)
    {
        var set = DisabledModuleOIDSet();
        var changed = false;
        foreach (var info in BossModuleRegistry.RegisteredModules.Values)
        {
            if (info.Category != category || !IncludeInSupportedFightControls(info))
            {
                continue;
            }
            changed |= enabled ? set.Remove(info.PrimaryActorOID) : set.Add(info.PrimaryActorOID);
        }

        if (changed)
        {
            PersistDisabledModuleOIDs(set);
            Modified.Fire();
        }
    }

    [JsonIgnore] internal (bool anyEnabled, bool allEnabled)[]? _expansionEnabledStates;
    [JsonIgnore] internal (bool anyEnabled, bool allEnabled)[]? _categoryEnabledStates;
    [JsonIgnore] internal bool _cachedIncludeDummy;

    private void EnsureEnabledStateCaches()
    {
        var includeDummy = MinMaturity == BossModuleInfo.Maturity.Dummy;
        if (_expansionEnabledStates != null && _categoryEnabledStates != null && _cachedIncludeDummy == includeDummy)
        {
            return;
        }
        _cachedIncludeDummy = includeDummy;

        const int expCount = (int)BossModuleInfo.Expansion.Count;
        const int catCount = (int)BossModuleInfo.Category.Count;
        var expStates = new (bool anyEnabled, bool allEnabled)[expCount];
        var catStates = new (bool anyEnabled, bool allEnabled)[catCount];
        Span<bool> expAny = stackalloc bool[expCount];
        Span<bool> catAny = stackalloc bool[catCount];
        for (var i = 0; i < expCount; ++i)
        {
            expStates[i] = (false, true);
        }
        for (var i = 0; i < catCount; ++i)
        {
            catStates[i] = (false, true);
        }

        var set = DisabledModuleOIDSet();
        foreach (var info in BossModuleRegistry.RegisteredModules.Values)
        {
            if (!IncludeInSupportedFightControls(info))
            {
                continue;
            }
            var enabled = !set.Contains(info.PrimaryActorOID);
            var ei = (int)info.Expansion;
            if ((uint)ei < (uint)expCount)
            {
                expAny[ei] = true;
                expStates[ei].anyEnabled |= enabled;
                expStates[ei].allEnabled &= enabled;
            }
            var ci = (int)info.Category;
            if ((uint)ci < (uint)catCount)
            {
                catAny[ci] = true;
                catStates[ci].anyEnabled |= enabled;
                catStates[ci].allEnabled &= enabled;
            }
        }

        for (var i = 0; i < expCount; ++i)
        {
            if (!expAny[i])
            {
                expStates[i].allEnabled = false;
            }
        }
        for (var i = 0; i < catCount; ++i)
        {
            if (!catAny[i])
            {
                catStates[i].allEnabled = false;
            }
        }

        _expansionEnabledStates = expStates;
        _categoryEnabledStates = catStates;
    }

    public (bool anyEnabled, bool allEnabled) ExpansionEnabledState(BossModuleInfo.Expansion expansion)
    {
        EnsureEnabledStateCaches();
        var states = _expansionEnabledStates!;
        var idx = (int)expansion;
        return (uint)idx < (uint)states.Length ? states[idx] : default;
    }

    public (bool anyEnabled, bool allEnabled) CategoryEnabledState(BossModuleInfo.Category category)
    {
        EnsureEnabledStateCaches();
        var states = _categoryEnabledStates!;
        var idx = (int)category;
        return (uint)idx < (uint)states.Length ? states[idx] : default;
    }

    private HashSet<uint> DisabledModuleOIDSet()
    {
        if (_disabledModuleOIDs != null)
        {
            return _disabledModuleOIDs;
        }

        var len = DisabledModuleOIDs.Length;
        var set = new HashSet<uint>(len);
        for (var i = 0; i < len; ++i)
        {
            set.Add(DisabledModuleOIDs[i]);
        }
        return _disabledModuleOIDs = set;
    }

    private void PersistDisabledModuleOIDs(HashSet<uint> set)
    {
        var persisted = new uint[set.Count];
        set.CopyTo(persisted);
        Array.Sort(persisted);
        DisabledModuleOIDs = persisted;
        _expansionEnabledStates = null;
        _categoryEnabledStates = null;
    }

    public bool ShowPrePullHintsFor(uint primaryActorOID) => !SuppressedPrePullHintOIDSet().Contains(primaryActorOID);

    public void SetShowPrePullHintsFor(uint primaryActorOID, bool show)
    {
        var set = SuppressedPrePullHintOIDSet();
        var suppressed = set.Contains(primaryActorOID);
        if (show == !suppressed)
        {
            return;
        }

        if (show)
        {
            set.Remove(primaryActorOID);
        }
        else
        {
            set.Add(primaryActorOID);
        }

        var persisted = new uint[set.Count];
        set.CopyTo(persisted);
        Array.Sort(persisted);
        SuppressedPrePullHintOIDs = persisted;
        Modified.Fire();
    }

    private HashSet<uint> SuppressedPrePullHintOIDSet()
    {
        if (_suppressedPrePullHintOIDs != null)
        {
            return _suppressedPrePullHintOIDs;
        }

        var len = SuppressedPrePullHintOIDs.Length;
        var set = new HashSet<uint>(len);
        for (var i = 0; i < len; ++i)
        {
            set.Add(SuppressedPrePullHintOIDs[i]);
        }
        return _suppressedPrePullHintOIDs = set;
    }
}
