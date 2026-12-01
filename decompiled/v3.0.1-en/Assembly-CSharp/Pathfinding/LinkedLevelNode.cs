using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000066 RID: 102
	public class LinkedLevelNode
	{
		// Token: 0x04000311 RID: 785
		public Vector3 position;

		// Token: 0x04000312 RID: 786
		public bool walkable;

		// Token: 0x04000313 RID: 787
		public RaycastHit hit;

		// Token: 0x04000314 RID: 788
		public float height;

		// Token: 0x04000315 RID: 789
		public LinkedLevelNode next;
	}
}
