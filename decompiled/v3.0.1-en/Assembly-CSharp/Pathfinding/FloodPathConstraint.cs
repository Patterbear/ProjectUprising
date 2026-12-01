using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x020000B9 RID: 185
	public class FloodPathConstraint : NNConstraint
	{
		// Token: 0x060006DC RID: 1756 RVA: 0x00040AB8 File Offset: 0x0003ECB8
		public FloodPathConstraint(FloodPath path)
		{
			if (path == null)
			{
				Debug.LogWarning("FloodPathConstraint should not be used with a NULL path");
			}
			this.path = path;
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00040AD8 File Offset: 0x0003ECD8
		public override bool Suitable(GraphNode node)
		{
			return base.Suitable(node) && this.path.HasPathTo(node);
		}

		// Token: 0x0400054C RID: 1356
		private FloodPath path;
	}
}
