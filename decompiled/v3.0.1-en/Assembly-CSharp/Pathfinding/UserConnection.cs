using System;
using Pathfinding.Serialization.JsonFx;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000047 RID: 71
	public class UserConnection
	{
		// Token: 0x04000237 RID: 567
		public Vector3 p1;

		// Token: 0x04000238 RID: 568
		public Vector3 p2;

		// Token: 0x04000239 RID: 569
		public ConnectionType type;

		// Token: 0x0400023A RID: 570
		[JsonName("doOverCost")]
		public bool doOverrideCost;

		// Token: 0x0400023B RID: 571
		[JsonName("overCost")]
		public int overrideCost;

		// Token: 0x0400023C RID: 572
		public bool oneWay;

		// Token: 0x0400023D RID: 573
		public bool enable = true;

		// Token: 0x0400023E RID: 574
		public float width;

		// Token: 0x0400023F RID: 575
		[JsonName("doOverWalkable")]
		public bool doOverrideWalkability = true;

		// Token: 0x04000240 RID: 576
		[JsonName("doOverCost")]
		public bool doOverridePenalty;

		// Token: 0x04000241 RID: 577
		[JsonName("overPenalty")]
		public uint overridePenalty;
	}
}
