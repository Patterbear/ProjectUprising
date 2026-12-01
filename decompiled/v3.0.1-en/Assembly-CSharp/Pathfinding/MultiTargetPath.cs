using System;
using System.Collections.Generic;
using System.Text;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x020000BB RID: 187
	public class MultiTargetPath : ABPath
	{
		// Token: 0x060006E7 RID: 1767 RVA: 0x00040C84 File Offset: 0x0003EE84
		public MultiTargetPath()
		{
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00040CB4 File Offset: 0x0003EEB4
		[Obsolete("Please use the Construct method instead")]
		public MultiTargetPath(Vector3[] startPoints, Vector3 target, OnPathDelegate[] callbackDelegates, OnPathDelegate callbackDelegate = null) : this(target, startPoints, callbackDelegates, callbackDelegate)
		{
			this.inverted = true;
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x00040CC8 File Offset: 0x0003EEC8
		[Obsolete("Please use the Construct method instead")]
		public MultiTargetPath(Vector3 start, Vector3[] targets, OnPathDelegate[] callbackDelegates, OnPathDelegate callbackDelegate = null)
		{
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x00040CF8 File Offset: 0x0003EEF8
		public static MultiTargetPath Construct(Vector3[] startPoints, Vector3 target, OnPathDelegate[] callbackDelegates, OnPathDelegate callback = null)
		{
			MultiTargetPath multiTargetPath = MultiTargetPath.Construct(target, startPoints, callbackDelegates, callback);
			multiTargetPath.inverted = true;
			return multiTargetPath;
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x00040D18 File Offset: 0x0003EF18
		public static MultiTargetPath Construct(Vector3 start, Vector3[] targets, OnPathDelegate[] callbackDelegates, OnPathDelegate callback = null)
		{
			MultiTargetPath path = PathPool<MultiTargetPath>.GetPath();
			path.Setup(start, targets, callbackDelegates, callback);
			return path;
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x00040D38 File Offset: 0x0003EF38
		protected void Setup(Vector3 start, Vector3[] targets, OnPathDelegate[] callbackDelegates, OnPathDelegate callback)
		{
			this.inverted = false;
			this.callback = callback;
			this.callbacks = callbackDelegates;
			this.targetPoints = targets;
			this.originalStartPoint = start;
			this.startPoint = start;
			this.startIntPoint = (Int3)start;
			if (targets.Length == 0)
			{
				base.Error();
				base.LogError("No targets were assigned to the MultiTargetPath");
				return;
			}
			this.endPoint = targets[0];
			this.originalTargetPoints = new Vector3[this.targetPoints.Length];
			for (int i = 0; i < this.targetPoints.Length; i++)
			{
				this.originalTargetPoints[i] = this.targetPoints[i];
			}
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00040DF8 File Offset: 0x0003EFF8
		protected override void Recycle()
		{
			PathPool<MultiTargetPath>.Recycle(this);
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x00040E00 File Offset: 0x0003F000
		public override void OnEnterPool()
		{
			if (this.vectorPaths != null)
			{
				for (int i = 0; i < this.vectorPaths.Length; i++)
				{
					if (this.vectorPaths[i] != null)
					{
						ListPool<Vector3>.Release(this.vectorPaths[i]);
					}
				}
			}
			this.vectorPaths = null;
			this.vectorPath = null;
			if (this.nodePaths != null)
			{
				for (int j = 0; j < this.nodePaths.Length; j++)
				{
					if (this.nodePaths[j] != null)
					{
						ListPool<GraphNode>.Release(this.nodePaths[j]);
					}
				}
			}
			this.nodePaths = null;
			this.path = null;
			base.OnEnterPool();
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x00040EAC File Offset: 0x0003F0AC
		public override void ReturnPath()
		{
			if (base.error)
			{
				if (this.callbacks != null)
				{
					for (int i = 0; i < this.callbacks.Length; i++)
					{
						if (this.callbacks[i] != null)
						{
							this.callbacks[i](this);
						}
					}
				}
				if (this.callback != null)
				{
					this.callback(this);
				}
				return;
			}
			bool flag = false;
			Vector3 originalStartPoint = this.originalStartPoint;
			Vector3 startPoint = this.startPoint;
			GraphNode startNode = this.startNode;
			for (int j = 0; j < this.nodePaths.Length; j++)
			{
				this.path = this.nodePaths[j];
				if (this.path != null)
				{
					base.CompleteState = PathCompleteState.Complete;
					flag = true;
				}
				else
				{
					base.CompleteState = PathCompleteState.Error;
				}
				if (this.callbacks != null && this.callbacks[j] != null)
				{
					this.vectorPath = this.vectorPaths[j];
					if (this.inverted)
					{
						this.endPoint = startPoint;
						this.endNode = startNode;
						this.startNode = this.targetNodes[j];
						this.startPoint = this.targetPoints[j];
						this.originalEndPoint = originalStartPoint;
						this.originalStartPoint = this.originalTargetPoints[j];
					}
					else
					{
						this.endPoint = this.targetPoints[j];
						this.originalEndPoint = this.originalTargetPoints[j];
						this.endNode = this.targetNodes[j];
					}
					this.callbacks[j](this);
					this.vectorPaths[j] = this.vectorPath;
				}
			}
			if (flag)
			{
				base.CompleteState = PathCompleteState.Complete;
				if (!this.pathsForAll)
				{
					this.path = this.nodePaths[this.chosenTarget];
					this.vectorPath = this.vectorPaths[this.chosenTarget];
					if (this.inverted)
					{
						this.endPoint = startPoint;
						this.endNode = startNode;
						this.startNode = this.targetNodes[this.chosenTarget];
						this.startPoint = this.targetPoints[this.chosenTarget];
						this.originalEndPoint = originalStartPoint;
						this.originalStartPoint = this.originalTargetPoints[this.chosenTarget];
					}
					else
					{
						this.endPoint = this.targetPoints[this.chosenTarget];
						this.originalEndPoint = this.originalTargetPoints[this.chosenTarget];
						this.endNode = this.targetNodes[this.chosenTarget];
					}
				}
			}
			else
			{
				base.CompleteState = PathCompleteState.Error;
			}
			if (this.callback != null)
			{
				this.callback(this);
			}
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x00041188 File Offset: 0x0003F388
		public void FoundTarget(PathNode nodeR, int i)
		{
			nodeR.flag1 = false;
			this.Trace(nodeR);
			this.vectorPaths[i] = this.vectorPath;
			this.nodePaths[i] = this.path;
			this.vectorPath = ListPool<Vector3>.Claim();
			this.path = ListPool<GraphNode>.Claim();
			this.targetsFound[i] = true;
			this.targetNodeCount--;
			if (!this.pathsForAll)
			{
				base.CompleteState = PathCompleteState.Complete;
				this.chosenTarget = i;
				this.targetNodeCount = 0;
				return;
			}
			if (this.targetNodeCount <= 0)
			{
				base.CompleteState = PathCompleteState.Complete;
				return;
			}
			if (this.heuristicMode == MultiTargetPath.HeuristicMode.MovingAverage)
			{
				Vector3 vector = Vector3.zero;
				int num = 0;
				for (int j = 0; j < this.targetPoints.Length; j++)
				{
					if (!this.targetsFound[j])
					{
						vector += (Vector3)this.targetNodes[j].position;
						num++;
					}
				}
				if (num > 0)
				{
					vector /= (float)num;
				}
				this.hTarget = (Int3)vector;
				this.RebuildOpenList();
			}
			else if (this.heuristicMode == MultiTargetPath.HeuristicMode.MovingMidpoint)
			{
				Vector3 vector2 = Vector3.zero;
				Vector3 vector3 = Vector3.zero;
				bool flag = false;
				for (int k = 0; k < this.targetPoints.Length; k++)
				{
					if (!this.targetsFound[k])
					{
						if (!flag)
						{
							vector2 = (Vector3)this.targetNodes[k].position;
							vector3 = (Vector3)this.targetNodes[k].position;
							flag = true;
						}
						else
						{
							vector2 = Vector3.Min((Vector3)this.targetNodes[k].position, vector2);
							vector3 = Vector3.Max((Vector3)this.targetNodes[k].position, vector3);
						}
					}
				}
				Int3 hTarget = (Int3)((vector2 + vector3) * 0.5f);
				this.hTarget = hTarget;
				this.RebuildOpenList();
			}
			else if (this.heuristicMode == MultiTargetPath.HeuristicMode.Sequential && this.sequentialTarget == i)
			{
				float num2 = 0f;
				for (int l = 0; l < this.targetPoints.Length; l++)
				{
					if (!this.targetsFound[l])
					{
						float sqrMagnitude = (this.targetNodes[l].position - this.startNode.position).sqrMagnitude;
						if (sqrMagnitude > num2)
						{
							num2 = sqrMagnitude;
							this.hTarget = (Int3)this.targetPoints[l];
							this.sequentialTarget = l;
						}
					}
				}
				this.RebuildOpenList();
			}
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x0004142C File Offset: 0x0003F62C
		protected void RebuildOpenList()
		{
			BinaryHeapM heap = this.pathHandler.GetHeap();
			for (int i = 1; i < heap.numberOfItems; i++)
			{
				PathNode node = heap.GetNode(i);
				node.H = base.CalculateHScore(node.node);
			}
			this.pathHandler.RebuildHeap();
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00041484 File Offset: 0x0003F684
		public override void Prepare()
		{
			this.nnConstraint.tags = this.enabledTags;
			NNInfo nearest = AstarPath.active.GetNearest(this.startPoint, this.nnConstraint, this.startHint);
			this.startNode = nearest.node;
			if (this.startNode == null)
			{
				base.LogError("Could not find start node for multi target path");
				base.Error();
				return;
			}
			if (!this.startNode.Walkable)
			{
				base.LogError("Nearest node to the start point is not walkable");
				base.Error();
				return;
			}
			PathNNConstraint pathNNConstraint = this.nnConstraint as PathNNConstraint;
			if (pathNNConstraint != null)
			{
				pathNNConstraint.SetStart(nearest.node);
			}
			this.vectorPaths = new List<Vector3>[this.targetPoints.Length];
			this.nodePaths = new List<GraphNode>[this.targetPoints.Length];
			this.targetNodes = new GraphNode[this.targetPoints.Length];
			this.targetsFound = new bool[this.targetPoints.Length];
			this.targetNodeCount = this.targetPoints.Length;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			for (int i = 0; i < this.targetPoints.Length; i++)
			{
				NNInfo nearest2 = AstarPath.active.GetNearest(this.targetPoints[i], this.nnConstraint);
				this.targetNodes[i] = nearest2.node;
				this.targetPoints[i] = nearest2.clampedPosition;
				if (this.targetNodes[i] != null)
				{
					flag3 = true;
					this.endNode = this.targetNodes[i];
				}
				bool flag4 = false;
				if (nearest2.node != null && nearest2.node.Walkable)
				{
					flag = true;
				}
				else
				{
					flag4 = true;
				}
				if (nearest2.node != null && nearest2.node.Area == this.startNode.Area)
				{
					flag2 = true;
				}
				else
				{
					flag4 = true;
				}
				if (flag4)
				{
					this.targetsFound[i] = true;
					this.targetNodeCount--;
				}
			}
			this.startPoint = nearest.clampedPosition;
			this.startIntPoint = (Int3)this.startPoint;
			if (this.startNode == null || !flag3)
			{
				base.LogError(string.Concat(new string[]
				{
					"Couldn't find close nodes to either the start or the end (start = ",
					(this.startNode == null) ? "not found" : "found",
					" end = ",
					(!flag3) ? "none found" : "at least one found",
					")"
				}));
				base.Error();
				return;
			}
			if (!this.startNode.Walkable)
			{
				base.LogError("The node closest to the start point is not walkable");
				base.Error();
				return;
			}
			if (!flag)
			{
				base.LogError("No target nodes were walkable");
				base.Error();
				return;
			}
			if (!flag2)
			{
				base.LogError("There are no valid paths to the targets");
				base.Error();
				return;
			}
			if (this.pathsForAll)
			{
				if (this.heuristicMode == MultiTargetPath.HeuristicMode.None)
				{
					this.heuristic = Heuristic.None;
					this.heuristicScale = 0f;
				}
				else if (this.heuristicMode == MultiTargetPath.HeuristicMode.Average || this.heuristicMode == MultiTargetPath.HeuristicMode.MovingAverage)
				{
					Vector3 vector = Vector3.zero;
					for (int j = 0; j < this.targetNodes.Length; j++)
					{
						vector += (Vector3)this.targetNodes[j].position;
					}
					vector /= (float)this.targetNodes.Length;
					this.hTarget = (Int3)vector;
				}
				else if (this.heuristicMode == MultiTargetPath.HeuristicMode.Midpoint || this.heuristicMode == MultiTargetPath.HeuristicMode.MovingMidpoint)
				{
					Vector3 vector2 = Vector3.zero;
					Vector3 vector3 = Vector3.zero;
					bool flag5 = false;
					for (int k = 0; k < this.targetPoints.Length; k++)
					{
						if (!this.targetsFound[k])
						{
							if (!flag5)
							{
								vector2 = (Vector3)this.targetNodes[k].position;
								vector3 = (Vector3)this.targetNodes[k].position;
								flag5 = true;
							}
							else
							{
								vector2 = Vector3.Min((Vector3)this.targetNodes[k].position, vector2);
								vector3 = Vector3.Max((Vector3)this.targetNodes[k].position, vector3);
							}
						}
					}
					Vector3 ob = (vector2 + vector3) * 0.5f;
					this.hTarget = (Int3)ob;
				}
				else if (this.heuristicMode == MultiTargetPath.HeuristicMode.Sequential)
				{
					float num = 0f;
					for (int l = 0; l < this.targetNodes.Length; l++)
					{
						if (!this.targetsFound[l])
						{
							float sqrMagnitude = (this.targetNodes[l].position - this.startNode.position).sqrMagnitude;
							if (sqrMagnitude > num)
							{
								num = sqrMagnitude;
								this.hTarget = (Int3)this.targetPoints[l];
								this.sequentialTarget = l;
							}
						}
					}
				}
			}
			else
			{
				this.heuristic = Heuristic.None;
				this.heuristicScale = 0f;
			}
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x000419C0 File Offset: 0x0003FBC0
		public override void Initialize()
		{
			for (int i = 0; i < this.targetNodes.Length; i++)
			{
				if (this.startNode == this.targetNodes[i])
				{
					PathNode pathNode = this.pathHandler.GetPathNode(this.startNode);
					this.FoundTarget(pathNode, i);
				}
				else if (this.targetNodes[i] != null)
				{
					this.pathHandler.GetPathNode(this.targetNodes[i]).flag1 = true;
				}
			}
			AstarPath.OnPathPostSearch = (OnPathDelegate)Delegate.Combine(AstarPath.OnPathPostSearch, new OnPathDelegate(this.ResetFlags));
			if (this.targetNodeCount <= 0)
			{
				base.CompleteState = PathCompleteState.Complete;
				return;
			}
			PathNode pathNode2 = this.pathHandler.GetPathNode(this.startNode);
			pathNode2.node = this.startNode;
			pathNode2.pathID = this.pathID;
			pathNode2.parent = null;
			pathNode2.cost = 0U;
			pathNode2.G = base.GetTraversalCost(this.startNode);
			pathNode2.H = base.CalculateHScore(this.startNode);
			this.startNode.Open(this, pathNode2, this.pathHandler);
			this.searchedNodes++;
			if (this.pathHandler.HeapEmpty())
			{
				base.LogError("No open points, the start node didn't open any nodes");
				base.Error();
				return;
			}
			this.currentR = this.pathHandler.PopNode();
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x00041B24 File Offset: 0x0003FD24
		public void ResetFlags(Path p)
		{
			AstarPath.OnPathPostSearch = (OnPathDelegate)Delegate.Remove(AstarPath.OnPathPostSearch, new OnPathDelegate(this.ResetFlags));
			if (p != this)
			{
				Debug.LogError("This should have been cleared after it was called on 'this' path. Was it not called? Or did the delegate reset not work?");
			}
			for (int i = 0; i < this.targetNodes.Length; i++)
			{
				if (this.targetNodes[i] != null)
				{
					this.pathHandler.GetPathNode(this.targetNodes[i]).flag1 = false;
				}
			}
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x00041BA4 File Offset: 0x0003FDA4
		public override void CalculateStep(long targetTick)
		{
			int num = 0;
			while (base.CompleteState == PathCompleteState.NotCalculated)
			{
				this.searchedNodes++;
				if (this.currentR.flag1)
				{
					for (int i = 0; i < this.targetNodes.Length; i++)
					{
						if (!this.targetsFound[i] && this.currentR.node == this.targetNodes[i])
						{
							this.FoundTarget(this.currentR, i);
							if (base.CompleteState != PathCompleteState.NotCalculated)
							{
								break;
							}
						}
					}
					if (this.targetNodeCount <= 0)
					{
						base.CompleteState = PathCompleteState.Complete;
						break;
					}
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
				}
				num++;
			}
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x00041CC4 File Offset: 0x0003FEC4
		protected override void Trace(PathNode node)
		{
			base.Trace(node);
			if (this.inverted)
			{
				int num = this.path.Count / 2;
				for (int i = 0; i < num; i++)
				{
					GraphNode value = this.path[i];
					this.path[i] = this.path[this.path.Count - i - 1];
					this.path[this.path.Count - i - 1] = value;
				}
				for (int j = 0; j < num; j++)
				{
					Vector3 value2 = this.vectorPath[j];
					this.vectorPath[j] = this.vectorPath[this.vectorPath.Count - j - 1];
					this.vectorPath[this.vectorPath.Count - j - 1] = value2;
				}
			}
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x00041DB4 File Offset: 0x0003FFB4
		public override string DebugString(PathLog logMode)
		{
			if (logMode == PathLog.None || (!base.error && logMode == PathLog.OnlyErrors))
			{
				return string.Empty;
			}
			StringBuilder debugStringBuilder = this.pathHandler.DebugStringBuilder;
			debugStringBuilder.Length = 0;
			debugStringBuilder.Append((!base.error) ? "Path Completed : " : "Path Failed : ");
			debugStringBuilder.Append("Computation Time ");
			debugStringBuilder.Append(this.duration.ToString((logMode != PathLog.Heavy) ? "0.00" : "0.000"));
			debugStringBuilder.Append(" ms Searched Nodes ");
			debugStringBuilder.Append(this.searchedNodes);
			if (!base.error)
			{
				debugStringBuilder.Append("\nLast Found Path Length ");
				debugStringBuilder.Append((this.path != null) ? this.path.Count.ToString() : "Null");
				if (logMode == PathLog.Heavy)
				{
					debugStringBuilder.Append("\nSearch Iterations " + this.searchIterations);
					debugStringBuilder.Append("\nPaths (").Append(this.targetsFound.Length).Append("):");
					for (int i = 0; i < this.targetsFound.Length; i++)
					{
						debugStringBuilder.Append("\n\n\tPath " + i).Append(" Found: ").Append(this.targetsFound[i]);
						GraphNode graphNode = (this.nodePaths[i] != null) ? this.nodePaths[i][this.nodePaths[i].Count - 1] : null;
						debugStringBuilder.Append("\n\t\tLength: ");
						debugStringBuilder.Append(this.nodePaths[i].Count);
						if (graphNode != null)
						{
							PathNode pathNode = this.pathHandler.GetPathNode(this.endNode);
							if (pathNode != null)
							{
								debugStringBuilder.Append("\n\t\tEnd Node");
								debugStringBuilder.Append("\n\t\t\tG: ");
								debugStringBuilder.Append(pathNode.G);
								debugStringBuilder.Append("\n\t\t\tH: ");
								debugStringBuilder.Append(pathNode.H);
								debugStringBuilder.Append("\n\t\t\tF: ");
								debugStringBuilder.Append(pathNode.F);
								debugStringBuilder.Append("\n\t\t\tPoint: ");
								debugStringBuilder.Append(this.endPoint.ToString());
								debugStringBuilder.Append("\n\t\t\tGraph: ");
								debugStringBuilder.Append(this.endNode.GraphIndex);
							}
							else
							{
								debugStringBuilder.Append("\n\t\tEnd Node: Null");
							}
						}
					}
					debugStringBuilder.Append("\nStart Node");
					debugStringBuilder.Append("\n\tPoint: ");
					debugStringBuilder.Append(this.endPoint.ToString());
					debugStringBuilder.Append("\n\tGraph: ");
					debugStringBuilder.Append(this.startNode.GraphIndex);
					debugStringBuilder.Append("\nBinary Heap size at completion: ");
					debugStringBuilder.AppendLine((this.pathHandler.GetHeap() != null) ? (this.pathHandler.GetHeap().numberOfItems - 2).ToString() : "Null");
				}
			}
			if (base.error)
			{
				debugStringBuilder.Append("\nError: ");
				debugStringBuilder.Append(base.errorLog);
				debugStringBuilder.AppendLine();
			}
			if (logMode == PathLog.Heavy && !AstarPath.IsUsingMultithreading)
			{
				debugStringBuilder.Append("\nCallback references ");
				if (this.callback != null)
				{
					debugStringBuilder.Append(this.callback.Target.GetType().FullName).AppendLine();
				}
				else
				{
					debugStringBuilder.AppendLine("NULL");
				}
			}
			debugStringBuilder.Append("\nPath Number ");
			debugStringBuilder.Append(this.pathID);
			return debugStringBuilder.ToString();
		}

		// Token: 0x0400054E RID: 1358
		public OnPathDelegate[] callbacks;

		// Token: 0x0400054F RID: 1359
		public GraphNode[] targetNodes;

		// Token: 0x04000550 RID: 1360
		protected int targetNodeCount;

		// Token: 0x04000551 RID: 1361
		public bool[] targetsFound;

		// Token: 0x04000552 RID: 1362
		public Vector3[] targetPoints;

		// Token: 0x04000553 RID: 1363
		public Vector3[] originalTargetPoints;

		// Token: 0x04000554 RID: 1364
		public List<Vector3>[] vectorPaths;

		// Token: 0x04000555 RID: 1365
		public List<GraphNode>[] nodePaths;

		// Token: 0x04000556 RID: 1366
		public int endsFound;

		// Token: 0x04000557 RID: 1367
		public bool pathsForAll = true;

		// Token: 0x04000558 RID: 1368
		public int chosenTarget = -1;

		// Token: 0x04000559 RID: 1369
		public int sequentialTarget;

		// Token: 0x0400055A RID: 1370
		public MultiTargetPath.HeuristicMode heuristicMode = MultiTargetPath.HeuristicMode.Sequential;

		// Token: 0x0400055B RID: 1371
		public bool inverted = true;

		// Token: 0x020000BC RID: 188
		public enum HeuristicMode
		{
			// Token: 0x0400055D RID: 1373
			None,
			// Token: 0x0400055E RID: 1374
			Average,
			// Token: 0x0400055F RID: 1375
			MovingAverage,
			// Token: 0x04000560 RID: 1376
			Midpoint,
			// Token: 0x04000561 RID: 1377
			MovingMidpoint,
			// Token: 0x04000562 RID: 1378
			Sequential
		}
	}
}
