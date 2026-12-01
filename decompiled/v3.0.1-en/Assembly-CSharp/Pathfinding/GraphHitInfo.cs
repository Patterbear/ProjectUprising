using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000049 RID: 73
	public struct GraphHitInfo
	{
		// Token: 0x06000348 RID: 840 RVA: 0x00018884 File Offset: 0x00016A84
		public GraphHitInfo(Vector3 point)
		{
			this.tangentOrigin = Vector3.zero;
			this.origin = Vector3.zero;
			this.point = point;
			this.node = null;
			this.tangent = Vector3.zero;
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000349 RID: 841 RVA: 0x000188B8 File Offset: 0x00016AB8
		public float distance
		{
			get
			{
				return (this.point - this.origin).magnitude;
			}
		}

		// Token: 0x04000252 RID: 594
		public Vector3 origin;

		// Token: 0x04000253 RID: 595
		public Vector3 point;

		// Token: 0x04000254 RID: 596
		public GraphNode node;

		// Token: 0x04000255 RID: 597
		public Vector3 tangentOrigin;

		// Token: 0x04000256 RID: 598
		public Vector3 tangent;
	}
}
