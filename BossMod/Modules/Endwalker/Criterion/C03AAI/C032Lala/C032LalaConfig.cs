namespace BossMod.Endwalker.VariantCriterion.C03AAI.C032Lala;

[ConfigKey("encounter.c032lala")]
[ConfigDisplay(Order = 819, Parent = typeof(EndwalkerConfig))]
public class C032LalaConfig : ConfigNode
{
    [PropertyDisplay("平面炸弹战术的另一种解法")]
    public bool PlanarTacticsReverse;
}
