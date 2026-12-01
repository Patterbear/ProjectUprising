using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000009 RID: 9
	public class RichSpecial : RichPathPart
	{
		// Token: 0x0600003E RID: 62 RVA: 0x0000511C File Offset: 0x0000331C
		public override void OnEnterPool()
		{
			this.nodeLink = null;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00005128 File Offset: 0x00003328
		public RichSpecial Initialize(NodeLink2 nodeLink, GraphNode first)
		{
			this.nodeLink = nodeLink;
			if (first == nodeLink.StartNode)
			{
				this.first = nodeLink.StartTransform;
				this.second = nodeLink.EndTransform;
				this.reverse = false;
			}
			else
			{
				this.first = nodeLink.EndTransform;
				this.second = nodeLink.StartTransform;
				this.reverse = true;
			}
			return this;
		}

		// Token: 0x04000059 RID: 89
		public NodeLink2 nodeLink;

		// Token: 0x0400005A RID: 90
		public Transform first;

		// Token: 0x0400005B RID: 91
		public Transform second;

		// Token: 0x0400005C RID: 92
		public bool reverse;
	}
}
