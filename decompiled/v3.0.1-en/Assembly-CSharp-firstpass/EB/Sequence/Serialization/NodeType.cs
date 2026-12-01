using System;

namespace EB.Sequence.Serialization
{
	// Token: 0x02000462 RID: 1122
	[Serializable]
	public enum NodeType
	{
		// Token: 0x04001271 RID: 4721
		None,
		// Token: 0x04001272 RID: 4722
		Event,
		// Token: 0x04001273 RID: 4723
		Action,
		// Token: 0x04001274 RID: 4724
		Condition,
		// Token: 0x04001275 RID: 4725
		Variable
	}
}
