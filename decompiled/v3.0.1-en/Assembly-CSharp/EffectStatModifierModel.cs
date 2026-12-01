using System;

// Token: 0x02000545 RID: 1349
[EffectModel(typeof(EffectStatModifier), typeof(StatsComponent), "Stat Modifier Effect", "Changes one stat on an entity.", "8AFF14")]
[Serializable]
public class EffectStatModifierModel : EffectModel
{
	// Token: 0x040034CC RID: 13516
	[Parameter("Stat Modifier", "")]
	public StatModifierModel statModifierModel;
}
