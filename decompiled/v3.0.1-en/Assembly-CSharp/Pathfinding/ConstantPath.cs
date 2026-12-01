using System;
using System.Collections.Generic;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x020000B5 RID: 181
	public class ConstantPath : Path
	{
		// Token: 0x060006BE RID: 1726 RVA: 0x00040374 File Offset: 0x0003E574
		public ConstantPath()
		{
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x0004037C File Offset: 0x0003E57C
		[Obsolete("Please use the Construct method instead")]
		public ConstantPath(Vector3 start, OnPathDelegate callbackDelegate)
		{
			throw new Exception("This constructor is obsolete, please use the Construct method instead");
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x00040390 File Offset: 0x0003E590
		[Obsolete("Please use the Construct method instead")]
		public ConstantPath(Vector3 start, int maxGScore, OnPathDelegate callbackDelegate)
		{
			throw new Exception("This constructor is obsolete, please use the Construct method instead");
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x000403A4 File Offset: 0x0003E5A4
		public static ConstantPath Construct(Vector3 start, int maxGScore, OnPathDelegate callback = null)
		{
			ConstantPath path = PathPool<ConstantPath>.GetPath();
			path.Setup(start, maxGScore, callback);
			return path;
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x000403C4 File Offset: 0x0003E5C4
		protected void Setup(Vector3 start, int maxGScore, OnPathDelegate callback)
		{
			this.callback = callback;
			this.startPoint = start;
			this.originalStartPoint = this.startPoint;
			this.endingCondition = new EndingConditionDistance(this, maxGScore);
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x000403F0 File Offset: 0x0003E5F0
		public override void OnEnterPool()
		{
			base.OnEnterPool();
			if (this.allNodes != null)
			{
				ListPool<GraphNode>.Release(this.allNodes);
			}
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x00040410 File Offset: 0x0003E610
		protected override void Recycle()
		{
			PathPool<ConstantPath>.Recycle(this);
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x00040418 File Offset: 0x0003E618
		public override void Reset()
		{
			base.Reset();
			this.allNodes = ListPool<GraphNode>.Claim();
			this.endingCondition = null;
			this.originalStartPoint = Vector3.zero;
			this.startPoint = Vector3.zero;
			this.startNode = null;
			this.heuristic = Heuristic.None;
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x00040464 File Offset: 0x0003E664
		public override void Prepare()
		{
			this.nnConstraint.tags = this.enabledTags;
			this.startNode = AstarPath.active.GetNearest(this.startPoint, this.nnConstraint).node;
			if (this.startNode == null)
			{
				base.Error();
				base.LogError("Could not find close node to the start point");
				return;
			}
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x000404C4 File Offset: 0x0003E6C4
		public override void Initialize()
		{
			PathNode pathNode = this.pathHandler.GetPathNode(this.startNode);
			pathNode.node = this.startNode;
			pathNode.pathID = this.pathHandler.PathID;
			pathNode.parent = null;
			pathNode.cost = 0U;
			pathNode.G = base.GetTraversalCost(this.startNode);
			pathNode.H = base.CalculateHScore(this.startNode);
			this.startNode.Open(this, pathNode, this.pathHandler);
			this.searchedNodes++;
			pathNode.flag1 = true;
			this.allNodes.Add(this.startNode);
			if (this.pathHandler.HeapEmpty())
			{
				base.CompleteState = PathCompleteState.Complete;
				return;
			}
			this.currentR = this.pathHandler.PopNode();
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x00040594 File Offset: 0x0003E794
		public override void Cleanup()
		{
			int count = this.allNodes.Count;
			for (int i = 0; i < count; i++)
			{
				this.pathHandler.GetPathNode(this.allNodes[i]).flag1 = false;
			}
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x000405DC File Offset: 0x0003E7DC
		public override void CalculateStep(long targetTick)
		{
			int num = 0;
			while (base.CompleteState == PathCompleteState.NotCalculated)
			{
				this.searchedNodes++;
				if (this.endingCondition.TargetFound(this.currentR))
				{
					base.CompleteState = PathCompleteState.Complete;
					break;
				}
				if (!this.currentR.flag1)
				{
					this.allNodes.Add(this.currentR.node);
					this.currentR.flag1 = true;
				}
				this.currentR.node.Open(this, this.currentR, this.pathHandler);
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

		// Token: 0x04000542 RID: 1346
		public GraphNode startNode;

		// Token: 0x04000543 RID: 1347
		public Vector3 startPoint;

		// Token: 0x04000544 RID: 1348
		public Vector3 originalStartPoint;

		// Token: 0x04000545 RID: 1349
		public List<GraphNode> allNodes;

		// Token: 0x04000546 RID: 1350
		public PathEndingCondition endingCondition;
	}
}
