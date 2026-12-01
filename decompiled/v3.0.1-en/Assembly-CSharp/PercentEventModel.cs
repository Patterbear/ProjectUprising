using System;

// Token: 0x020008FF RID: 2303
[Serializable]
public class PercentEventModel
{
	// Token: 0x04004A98 RID: 19096
	public float percentage;

	// Token: 0x04004A99 RID: 19097
	public float chance;

	// Token: 0x04004A9A RID: 19098
	public PercentEventModel.eEventType eventType;

	// Token: 0x02000900 RID: 2304
	public enum eEventType
	{
		// Token: 0x04004A9C RID: 19100
		DropHealth,
		// Token: 0x04004A9D RID: 19101
		DropMana,
		// Token: 0x04004A9E RID: 19102
		DropHealthAndMana
	}
}
