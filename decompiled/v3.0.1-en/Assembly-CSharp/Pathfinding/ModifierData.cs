using System;

namespace Pathfinding
{
	// Token: 0x020000A2 RID: 162
	[Flags]
	public enum ModifierData
	{
		// Token: 0x040004BC RID: 1212
		All = -1,
		// Token: 0x040004BD RID: 1213
		StrictNodePath = 1,
		// Token: 0x040004BE RID: 1214
		NodePath = 2,
		// Token: 0x040004BF RID: 1215
		StrictVectorPath = 4,
		// Token: 0x040004C0 RID: 1216
		VectorPath = 8,
		// Token: 0x040004C1 RID: 1217
		Original = 16,
		// Token: 0x040004C2 RID: 1218
		None = 0,
		// Token: 0x040004C3 RID: 1219
		Nodes = 3,
		// Token: 0x040004C4 RID: 1220
		Vector = 12
	}
}
