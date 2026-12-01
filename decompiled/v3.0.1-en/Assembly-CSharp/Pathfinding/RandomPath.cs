using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x020000BD RID: 189
	public class RandomPath : ABPath
	{
		// Token: 0x060006F8 RID: 1784 RVA: 0x0004217C File Offset: 0x0004037C
		public RandomPath()
		{
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00042190 File Offset: 0x00040390
		public RandomPath(Vector3 start, int length, OnPathDelegate callback = null)
		{
			throw new Exception("This constructor is obsolete. Please use the pooling API and the Setup methods");
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x000421B0 File Offset: 0x000403B0
		public override void Reset()
		{
			base.Reset();
			this.searchLength = 5000;
			this.spread = 5000;
			this.uniform = true;
			this.aimStrength = 0f;
			this.chosenNodeR = null;
			this.maxGScoreNodeR = null;
			this.maxGScore = 0;
			this.aim = Vector3.zero;
			this.nodesEvaluatedRep = 0;
			this.hasEndPoint = false;
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x0004221C File Offset: 0x0004041C
		protected override void Recycle()
		{
			PathPool<RandomPath>.Recycle(this);
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x00042224 File Offset: 0x00040424
		public static RandomPath Construct(Vector3 start, int length, OnPathDelegate callback = null)
		{
			RandomPath path = PathPool<RandomPath>.GetPath();
			path.Setup(start, length, callback);
			return path;
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x00042244 File Offset: 0x00040444
		protected RandomPath Setup(Vector3 start, int length, OnPathDelegate callback)
		{
			this.callback = callback;
			this.searchLength = length;
			this.originalStartPoint = start;
			this.originalEndPoint = Vector3.zero;
			this.startPoint = start;
			this.endPoint = Vector3.zero;
			this.startIntPoint = (Int3)start;
			this.hasEndPoint = false;
			return this;
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00042298 File Offset: 0x00040498
		public override void ReturnPath()
		{
			if (this.path != null && this.path.Count > 0)
			{
				this.endNode = this.path[this.path.Count - 1];
				this.endPoint = (Vector3)this.endNode.position;
				this.originalEndPoint = this.endPoint;
				this.hTarget = this.endNode.position;
			}
			if (this.callback != null)
			{
				this.callback(this);
			}
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x0004232C File Offset: 0x0004052C
		public override void Prepare()
		{
			this.nnConstraint.tags = this.enabledTags;
			NNInfo nearest = AstarPath.active.GetNearest(this.startPoint, this.nnConstraint, this.startHint);
			this.startPoint = nearest.clampedPosition;
			this.endPoint = this.startPoint;
			this.startIntPoint = (Int3)this.startPoint;
			this.hTarget = (Int3)this.aim;
			this.startNode = nearest.node;
			this.endNode = this.startNode;
			if (this.startNode == null || this.endNode == null)
			{
				base.LogError("Couldn't find close nodes to the start point");
				base.Error();
				return;
			}
			if (!this.startNode.Walkable)
			{
				base.LogError("The node closest to the start point is not walkable");
				base.Error();
				return;
			}
			this.heuristicScale = this.aimStrength;
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x00042414 File Offset: 0x00040614
		public override void Initialize()
		{
			PathNode pathNode = this.pathHandler.GetPathNode(this.startNode);
			pathNode.node = this.startNode;
			if (this.searchLength + this.spread <= 0)
			{
				base.CompleteState = PathCompleteState.Complete;
				this.Trace(pathNode);
				return;
			}
			pathNode.pathID = this.pathID;
			pathNode.parent = null;
			pathNode.cost = 0U;
			pathNode.G = base.GetTraversalCost(this.startNode);
			pathNode.H = base.CalculateHScore(this.startNode);
			this.startNode.Open(this, pathNode, this.pathHandler);
			this.searchedNodes++;
			if (this.pathHandler.HeapEmpty())
			{
				base.LogError("No open points, the start node didn't open any nodes");
				base.Error();
				return;
			}
			this.currentR = this.pathHandler.PopNode();
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x000424F4 File Offset: 0x000406F4
		public override void CalculateStep(long targetTick)
		{
			int num = 0;
			while (base.CompleteState == PathCompleteState.NotCalculated)
			{
				this.searchedNodes++;
				if ((ulong)this.currentR.G >= (ulong)((long)this.searchLength))
				{
					this.nodesEvaluatedRep++;
					if (this.chosenNodeR == null)
					{
						this.chosenNodeR = this.currentR;
					}
					else if (this.rnd.NextDouble() <= (double)(1f / (float)this.nodesEvaluatedRep))
					{
						this.chosenNodeR = this.currentR;
					}
					if ((ulong)this.currentR.G >= (ulong)((long)(this.searchLength + this.spread)))
					{
						base.CompleteState = PathCompleteState.Complete;
						break;
					}
				}
				else if ((ulong)this.currentR.G > (ulong)((long)this.maxGScore))
				{
					this.maxGScore = (int)this.currentR.G;
					this.maxGScoreNodeR = this.currentR;
				}
				this.currentR.node.Open(this, this.currentR, this.pathHandler);
				if (this.pathHandler.HeapEmpty())
				{
					if (this.chosenNodeR != null)
					{
						base.CompleteState = PathCompleteState.Complete;
					}
					else if (this.maxGScoreNodeR != null)
					{
						this.chosenNodeR = this.maxGScoreNodeR;
						base.CompleteState = PathCompleteState.Complete;
					}
					else
					{
						base.LogError("Not a single node found to search");
						base.Error();
					}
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
			if (base.CompleteState == PathCompleteState.Complete)
			{
				this.Trace(this.chosenNodeR);
			}
		}

		// Token: 0x04000563 RID: 1379
		public int searchLength;

		// Token: 0x04000564 RID: 1380
		public int spread;

		// Token: 0x04000565 RID: 1381
		public bool uniform;

		// Token: 0x04000566 RID: 1382
		public float aimStrength;

		// Token: 0x04000567 RID: 1383
		private PathNode chosenNodeR;

		// Token: 0x04000568 RID: 1384
		private PathNode maxGScoreNodeR;

		// Token: 0x04000569 RID: 1385
		private int maxGScore;

		// Token: 0x0400056A RID: 1386
		public Vector3 aim;

		// Token: 0x0400056B RID: 1387
		private int nodesEvaluatedRep;

		// Token: 0x0400056C RID: 1388
		private System.Random rnd = new System.Random();
	}
}
