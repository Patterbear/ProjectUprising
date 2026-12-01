using System;
using UnityEngine;

namespace Pathfinding.RVO
{
	// Token: 0x02000035 RID: 53
	public class ObstacleVertex
	{
		// Token: 0x040001E5 RID: 485
		public bool convex;

		// Token: 0x040001E6 RID: 486
		public Vector3 position;

		// Token: 0x040001E7 RID: 487
		public Vector2 dir;

		// Token: 0x040001E8 RID: 488
		public Vector3 pushAwayDir;

		// Token: 0x040001E9 RID: 489
		public bool isActive = true;

		// Token: 0x040001EA RID: 490
		public float height;

		// Token: 0x040001EB RID: 491
		public bool split;

		// Token: 0x040001EC RID: 492
		public bool thin;

		// Token: 0x040001ED RID: 493
		public ObstacleVertex next;

		// Token: 0x040001EE RID: 494
		public ObstacleVertex prev;
	}
}
