using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x020000B8 RID: 184
	public class FloodPath : Path
	{
		// Token: 0x060006D1 RID: 1745 RVA: 0x000407B0 File Offset: 0x0003E9B0
		[Obsolete("Please use the Construct method instead")]
		public FloodPath(Vector3 start, OnPathDelegate callbackDelegate)
		{
			this.Setup(start, callbackDelegate);
			this.heuristic = Heuristic.None;
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x000407C8 File Offset: 0x0003E9C8
		public FloodPath()
		{
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x000407D0 File Offset: 0x0003E9D0
		public bool HasPathTo(GraphNode node)
		{
			return this.parents != null && this.parents.ContainsKey(node);
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x000407EC File Offset: 0x0003E9EC
		public GraphNode GetParent(GraphNode node)
		{
			return this.parents[node];
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x000407FC File Offset: 0x0003E9FC
		public static FloodPath Construct(Vector3 start, OnPathDelegate callback = null)
		{
			FloodPath path = PathPool<FloodPath>.GetPath();
			path.Setup(start, callback);
			return path;
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x00040818 File Offset: 0x0003EA18
		protected void Setup(Vector3 start, OnPathDelegate callback)
		{
			this.callback = callback;
			this.originalStartPoint = start;
			this.startPoint = start;
			this.heuristic = Heuristic.None;
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x00040838 File Offset: 0x0003EA38
		public override void Reset()
		{
			base.Reset();
			this.originalStartPoint = Vector3.zero;
			this.startPoint = Vector3.zero;
			this.startNode = null;
			this.parents = new Dictionary<GraphNode, GraphNode>();
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x00040874 File Offset: 0x0003EA74
		protected override void Recycle()
		{
			PathPool<FloodPath>.Recycle(this);
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x0004087C File Offset: 0x0003EA7C
		public override void Prepare()
		{
			this.nnConstraint.tags = this.enabledTags;
			NNInfo nearest = AstarPath.active.GetNearest(this.originalStartPoint, this.nnConstraint);
			this.startPoint = nearest.clampedPosition;
			this.startNode = nearest.node;
			if (this.startNode == null)
			{
				base.Error();
				base.LogError("Couldn't find a close node to the start point");
				return;
			}
			if (!this.startNode.Walkable)
			{
				base.Error();
				base.LogError("The node closest to the start point is not walkable");
				return;
			}
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0004090C File Offset: 0x0003EB0C
		public override void Initialize()
		{
			PathNode pathNode = this.pathHandler.GetPathNode(this.startNode);
			pathNode.node = this.startNode;
			pathNode.pathID = this.pathHandler.PathID;
			pathNode.parent = null;
			pathNode.cost = 0U;
			pathNode.G = base.GetTraversalCost(this.startNode);
			pathNode.H = base.CalculateHScore(this.startNode);
			this.parents[this.startNode] = null;
			this.startNode.Open(this, pathNode, this.pathHandler);
			this.searchedNodes++;
			if (this.pathHandler.HeapEmpty())
			{
				base.CompleteState = PathCompleteState.Complete;
			}
			this.currentR = this.pathHandler.PopNode();
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x000409D8 File Offset: 0x0003EBD8
		public override void CalculateStep(long targetTick)
		{
			int num = 0;
			while (base.CompleteState == PathCompleteState.NotCalculated)
			{
				this.searchedNodes++;
				this.currentR.node.Open(this, this.currentR, this.pathHandler);
				this.parents[this.currentR.node] = this.currentR.parent.node;
				if (this.pathHandler.HeapEmpty())
				{
					base.CompleteState = PathCompleteState.Complete;
					break;
				}
				this.currentR = this.pathHandler.PopNode();
				if (num > 500)
				{
					if (DateTime.UtcNow.Ticks >= targetTick)
					{
						return;
					}
					num = 0;
					if (this.searchedNodes > 1000000)
					{
						throw new Exception("Probable infinite loop. Over 1,000,000 nodes searched");
					}
				}
				num++;
			}
		}

		// Token: 0x04000548 RID: 1352
		public Vector3 originalStartPoint;

		// Token: 0x04000549 RID: 1353
		public Vector3 startPoint;

		// Token: 0x0400054A RID: 1354
		public GraphNode startNode;

		// Token: 0x0400054B RID: 1355
		protected Dictionary<GraphNode, GraphNode> parents;
	}
}
