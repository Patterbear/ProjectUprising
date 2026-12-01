using System;
using System.Collections.Generic;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000050 RID: 80
	public class GraphUpdateObject
	{
		// Token: 0x06000360 RID: 864 RVA: 0x00018BAC File Offset: 0x00016DAC
		public GraphUpdateObject()
		{
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00018BDC File Offset: 0x00016DDC
		public GraphUpdateObject(Bounds b)
		{
			this.bounds = b;
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00018C20 File Offset: 0x00016E20
		public virtual void WillUpdateNode(GraphNode node)
		{
			if (this.trackChangedNodes && node != null)
			{
				if (this.changedNodes == null)
				{
					this.changedNodes = ListPool<GraphNode>.Claim();
					this.backupData = ListPool<ulong>.Claim();
					this.backupPositionData = ListPool<Int3>.Claim();
				}
				this.changedNodes.Add(node);
				this.backupPositionData.Add(node.position);
				this.backupData.Add((ulong)node.Penalty << 32 | (ulong)node.Flags);
			}
		}

		// Token: 0x06000363 RID: 867 RVA: 0x00018CA4 File Offset: 0x00016EA4
		public virtual void RevertFromBackup()
		{
			if (!this.trackChangedNodes)
			{
				throw new InvalidOperationException("Changed nodes have not been tracked, cannot revert from backup");
			}
			if (this.changedNodes == null)
			{
				return;
			}
			throw new NotSupportedException("Positions not supported yet");
		}

		// Token: 0x06000364 RID: 868 RVA: 0x00018CE0 File Offset: 0x00016EE0
		public virtual void Apply(GraphNode node)
		{
			if (this.shape == null || this.shape.Contains(node))
			{
				node.Penalty = (uint)((ulong)node.Penalty + (ulong)((long)this.addPenalty));
				if (this.modifyWalkability)
				{
					node.Walkable = this.setWalkability;
				}
				if (this.modifyTag)
				{
					node.Tag = (uint)this.setTag;
				}
			}
		}

		// Token: 0x04000268 RID: 616
		public Bounds bounds;

		// Token: 0x04000269 RID: 617
		public bool requiresFloodFill = true;

		// Token: 0x0400026A RID: 618
		public bool updatePhysics = true;

		// Token: 0x0400026B RID: 619
		public bool resetPenaltyOnPhysics = true;

		// Token: 0x0400026C RID: 620
		public bool updateErosion = true;

		// Token: 0x0400026D RID: 621
		public NNConstraint nnConstraint = NNConstraint.None;

		// Token: 0x0400026E RID: 622
		public int addPenalty;

		// Token: 0x0400026F RID: 623
		public bool modifyWalkability;

		// Token: 0x04000270 RID: 624
		public bool setWalkability;

		// Token: 0x04000271 RID: 625
		public bool modifyTag;

		// Token: 0x04000272 RID: 626
		public int setTag;

		// Token: 0x04000273 RID: 627
		public bool trackChangedNodes;

		// Token: 0x04000274 RID: 628
		private List<GraphNode> changedNodes;

		// Token: 0x04000275 RID: 629
		private List<ulong> backupData;

		// Token: 0x04000276 RID: 630
		private List<Int3> backupPositionData;

		// Token: 0x04000277 RID: 631
		public GraphUpdateShape shape;
	}
}
