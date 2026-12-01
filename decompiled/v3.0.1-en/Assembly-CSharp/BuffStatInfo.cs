using System;

// Token: 0x020008F6 RID: 2294
[Serializable]
public class BuffStatInfo
{
	// Token: 0x04004A7B RID: 19067
	public eStatType stat = eStatType.Damage;

	// Token: 0x04004A7C RID: 19068
	public StatModifier.eCombinationType combinationType = StatModifier.eCombinationType.PlusPercent;

	// Token: 0x04004A7D RID: 19069
	public float amountPerStack;
}
