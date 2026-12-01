using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000030 RID: 48
	public abstract class Path
	{
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000230 RID: 560 RVA: 0x000118D8 File Offset: 0x0000FAD8
		// (set) Token: 0x06000231 RID: 561 RVA: 0x000118E0 File Offset: 0x0000FAE0
		public PathCompleteState CompleteState
		{
			get
			{
				return this.pathCompleteState;
			}
			protected set
			{
				this.pathCompleteState = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000232 RID: 562 RVA: 0x000118EC File Offset: 0x0000FAEC
		public bool error
		{
			get
			{
				return this.CompleteState == PathCompleteState.Error;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000233 RID: 563 RVA: 0x000118F8 File Offset: 0x0000FAF8
		public string errorLog
		{
			get
			{
				return this._errorLog;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000234 RID: 564 RVA: 0x00011900 File Offset: 0x0000FB00
		// (set) Token: 0x06000235 RID: 565 RVA: 0x00011908 File Offset: 0x0000FB08
		public int[] tagPenalties
		{
			get
			{
				return this._tagPenalties;
			}
			set
			{
				if (value == null || value.Length != 32)
				{
					this._tagPenalties = new int[0];
				}
				else
				{
					this._tagPenalties = value;
				}
			}
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00011940 File Offset: 0x0000FB40
		public float GetTotalLength()
		{
			if (this.vectorPath == null)
			{
				return float.PositiveInfinity;
			}
			float num = 0f;
			for (int i = 0; i < this.vectorPath.Count - 1; i++)
			{
				num += Vector3.Distance(this.vectorPath[i], this.vectorPath[i + 1]);
			}
			return num;
		}

		// Token: 0x06000237 RID: 567 RVA: 0x000119A8 File Offset: 0x0000FBA8
		public IEnumerator WaitForPath()
		{
			if (this.GetState() == PathState.Created)
			{
				throw new InvalidOperationException("This path has not been started yet");
			}
			while (this.GetState() != PathState.Returned)
			{
				yield return null;
			}
			yield break;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x000119C4 File Offset: 0x0000FBC4
		public uint CalculateHScore(GraphNode node)
		{
			switch (this.heuristic)
			{
			case Heuristic.Manhattan:
			{
				Int3 position = node.position;
				return (uint)((float)(Math.Abs(this.hTarget.x - position.x) + Math.Abs(this.hTarget.y - position.y) + Math.Abs(this.hTarget.z - position.z)) * this.heuristicScale);
			}
			case Heuristic.DiagonalManhattan:
			{
				Int3 @int = this.GetHTarget() - node.position;
				@int.x = Math.Abs(@int.x);
				@int.y = Math.Abs(@int.y);
				@int.z = Math.Abs(@int.z);
				int num = Math.Min(@int.x, @int.z);
				int num2 = Math.Max(@int.x, @int.z);
				return (uint)((float)(14 * num / 10 + (num2 - num) + @int.y) * this.heuristicScale);
			}
			case Heuristic.Euclidean:
				return (uint)((float)(this.GetHTarget() - node.position).costMagnitude * this.heuristicScale);
			default:
				return 0U;
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x00011B04 File Offset: 0x0000FD04
		public uint GetTagPenalty(int tag)
		{
			return (uint)((tag >= this._tagPenalties.Length) ? 0 : this._tagPenalties[tag]);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00011B24 File Offset: 0x0000FD24
		public Int3 GetHTarget()
		{
			return this.hTarget;
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00011B2C File Offset: 0x0000FD2C
		public bool CanTraverse(GraphNode node)
		{
			return node.Walkable && (this.enabledTags >> (int)node.Tag & 1) != 0;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00011B60 File Offset: 0x0000FD60
		public uint GetTraversalCost(GraphNode node)
		{
			return this.GetTagPenalty((int)node.Tag) + node.Penalty;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00011B80 File Offset: 0x0000FD80
		public virtual uint GetConnectionSpecialCost(GraphNode a, GraphNode b, uint currentCost)
		{
			return currentCost;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00011B84 File Offset: 0x0000FD84
		public bool IsDone()
		{
			return this.CompleteState != PathCompleteState.NotCalculated;
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00011B94 File Offset: 0x0000FD94
		public void AdvanceState(PathState s)
		{
			object obj = this.stateLock;
			lock (obj)
			{
				this.state = (PathState)Math.Max((int)this.state, (int)s);
			}
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00011BE8 File Offset: 0x0000FDE8
		public PathState GetState()
		{
			return this.state;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00011BF0 File Offset: 0x0000FDF0
		public void LogError(string msg)
		{
			if (AstarPath.isEditor || AstarPath.active.logPathResults != PathLog.None)
			{
				this._errorLog += msg;
			}
			if (AstarPath.active.logPathResults != PathLog.None && AstarPath.active.logPathResults != PathLog.InGame)
			{
				Debug.LogWarning(msg);
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00011C50 File Offset: 0x0000FE50
		public void ForceLogError(string msg)
		{
			this.Error();
			this._errorLog += msg;
			Debug.LogError(msg);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00011C70 File Offset: 0x0000FE70
		public void Log(string msg)
		{
			if (AstarPath.isEditor || AstarPath.active.logPathResults != PathLog.None)
			{
				this._errorLog += msg;
			}
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00011CA0 File Offset: 0x0000FEA0
		public void Error()
		{
			this.CompleteState = PathCompleteState.Error;
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00011CAC File Offset: 0x0000FEAC
		private void ErrorCheck()
		{
			if (!this.hasBeenReset)
			{
				throw new Exception("The path has never been reset. Use pooling API or call Reset() after creating the path with the default constructor.");
			}
			if (this.recycled)
			{
				throw new Exception("The path is currently in a path pool. Are you sending the path for calculation twice?");
			}
			if (this.pathHandler == null)
			{
				throw new Exception("Field pathHandler is not set. Please report this bug.");
			}
			if (this.GetState() > PathState.Processing)
			{
				throw new Exception("This path has already been processed. Do not request a path with the same path object twice.");
			}
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00011D14 File Offset: 0x0000FF14
		public virtual void OnEnterPool()
		{
			if (this.vectorPath != null)
			{
				ListPool<Vector3>.Release(this.vectorPath);
			}
			if (this.path != null)
			{
				ListPool<GraphNode>.Release(this.path);
			}
			this.vectorPath = null;
			this.path = null;
			this.callback = null;
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00011D64 File Offset: 0x0000FF64
		public virtual void Reset()
		{
			if (AstarPath.active == null)
			{
				throw new NullReferenceException("No AstarPath object found in the scene. Make sure there is one or do not create paths in Awake");
			}
			this.hasBeenReset = true;
			this.state = PathState.Created;
			this.releasedNotSilent = false;
			this.pathHandler = null;
			this.callback = null;
			this._errorLog = string.Empty;
			this.pathCompleteState = PathCompleteState.NotCalculated;
			this.path = ListPool<GraphNode>.Claim();
			this.vectorPath = ListPool<Vector3>.Claim();
			this.currentR = null;
			this.duration = 0f;
			this.searchIterations = 0;
			this.searchedNodes = 0;
			this.nnConstraint = PathNNConstraint.Default;
			this.next = null;
			this.radius = 0;
			this.walkabilityMask = -1;
			this.height = 0;
			this.turnRadius = 0;
			this.speed = 0;
			this.heuristic = AstarPath.active.heuristic;
			this.heuristicScale = AstarPath.active.heuristicScale;
			this.pathID = 0;
			this.enabledTags = -1;
			this.tagPenalties = null;
			this.callTime = DateTime.UtcNow;
			this.pathID = AstarPath.active.GetNextPathID();
			this.hTarget = Int3.zero;
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00011E88 File Offset: 0x00010088
		protected bool HasExceededTime(int searchedNodes, long targetTime)
		{
			return DateTime.UtcNow.Ticks >= targetTime;
		}

		// Token: 0x06000249 RID: 585
		protected abstract void Recycle();

		// Token: 0x0600024A RID: 586 RVA: 0x00011EA8 File Offset: 0x000100A8
		public void Claim(object o)
		{
			if (o == null)
			{
				throw new ArgumentNullException("o");
			}
			if (this.claimed.Contains(o))
			{
				throw new ArgumentException("You have already claimed the path with that object (" + o.ToString() + "). Are you claiming the path with the same object twice?");
			}
			this.claimed.Add(o);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00011F00 File Offset: 0x00010100
		public void ReleaseSilent(object o)
		{
			if (o == null)
			{
				throw new ArgumentNullException("o");
			}
			for (int i = 0; i < this.claimed.Count; i++)
			{
				if (this.claimed[i] == o)
				{
					this.claimed.RemoveAt(i);
					if (this.releasedNotSilent && this.claimed.Count == 0)
					{
						this.Recycle();
					}
					return;
				}
			}
			if (this.claimed.Count == 0)
			{
				throw new ArgumentException("You are releasing a path which is not claimed at all (most likely it has been pooled already). Are you releasing the path with the same object (" + o.ToString() + ") twice?");
			}
			throw new ArgumentException("You are releasing a path which has not been claimed with this object (" + o.ToString() + "). Are you releasing the path with the same object twice?");
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00011FC0 File Offset: 0x000101C0
		public void Release(object o)
		{
			if (o == null)
			{
				throw new ArgumentNullException("o");
			}
			for (int i = 0; i < this.claimed.Count; i++)
			{
				if (this.claimed[i] == o)
				{
					this.claimed.RemoveAt(i);
					this.releasedNotSilent = true;
					if (this.claimed.Count == 0)
					{
						this.Recycle();
					}
					return;
				}
			}
			if (this.claimed.Count == 0)
			{
				throw new ArgumentException("You are releasing a path which is not claimed at all (most likely it has been pooled already). Are you releasing the path with the same object (" + o.ToString() + ") twice?");
			}
			throw new ArgumentException("You are releasing a path which has not been claimed with this object (" + o.ToString() + "). Are you releasing the path with the same object twice?");
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0001207C File Offset: 0x0001027C
		protected virtual void Trace(PathNode from)
		{
			int num = 0;
			PathNode pathNode = from;
			while (pathNode != null)
			{
				pathNode = pathNode.parent;
				num++;
				if (num > 1024)
				{
					Debug.LogWarning("Inifinity loop? >1024 node path. Remove this message if you really have that long paths (Path.cs, Trace function)");
					break;
				}
			}
			if (this.path.Capacity < num)
			{
				this.path.Capacity = num;
			}
			if (this.vectorPath.Capacity < num)
			{
				this.vectorPath.Capacity = num;
			}
			pathNode = from;
			for (int i = 0; i < num; i++)
			{
				this.path.Add(pathNode.node);
				pathNode = pathNode.parent;
			}
			int num2 = num / 2;
			for (int j = 0; j < num2; j++)
			{
				GraphNode value = this.path[j];
				this.path[j] = this.path[num - j - 1];
				this.path[num - j - 1] = value;
			}
			for (int k = 0; k < num; k++)
			{
				this.vectorPath.Add((Vector3)this.path[k].position);
			}
		}

		// Token: 0x0600024E RID: 590 RVA: 0x000121B8 File Offset: 0x000103B8
		public virtual string DebugString(PathLog logMode)
		{
			if (logMode == PathLog.None || (!this.error && logMode == PathLog.OnlyErrors))
			{
				return string.Empty;
			}
			StringBuilder debugStringBuilder = this.pathHandler.DebugStringBuilder;
			debugStringBuilder.Length = 0;
			debugStringBuilder.Append((!this.error) ? "Path Completed : " : "Path Failed : ");
			debugStringBuilder.Append("Computation Time ");
			debugStringBuilder.Append(this.duration.ToString((logMode != PathLog.Heavy) ? "0.00 ms " : "0.000 ms "));
			debugStringBuilder.Append("Searched Nodes ");
			debugStringBuilder.Append(this.searchedNodes);
			if (!this.error)
			{
				debugStringBuilder.Append(" Path Length ");
				debugStringBuilder.Append((this.path != null) ? this.path.Count.ToString() : "Null");
				if (logMode == PathLog.Heavy)
				{
					debugStringBuilder.Append("\nSearch Iterations " + this.searchIterations);
				}
			}
			if (this.error)
			{
				debugStringBuilder.Append("\nError: ");
				debugStringBuilder.Append(this.errorLog);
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

		// Token: 0x0600024F RID: 591 RVA: 0x0001236C File Offset: 0x0001056C
		public virtual void ReturnPath()
		{
			if (this.callback != null)
			{
				this.callback(this);
			}
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00012388 File Offset: 0x00010588
		public void PrepareBase(PathHandler pathHandler)
		{
			if (pathHandler.PathID > this.pathID)
			{
				pathHandler.ClearPathIDs();
			}
			this.pathHandler = pathHandler;
			pathHandler.InitializeForPath(this);
			try
			{
				this.ErrorCheck();
			}
			catch (Exception ex)
			{
				this.ForceLogError(string.Concat(new object[]
				{
					"Exception in path ",
					this.pathID,
					"\n",
					ex.ToString()
				}));
			}
		}

		// Token: 0x06000251 RID: 593
		public abstract void Prepare();

		// Token: 0x06000252 RID: 594 RVA: 0x00012420 File Offset: 0x00010620
		public virtual void Cleanup()
		{
		}

		// Token: 0x06000253 RID: 595
		public abstract void Initialize();

		// Token: 0x06000254 RID: 596
		public abstract void CalculateStep(long targetTick);

		// Token: 0x04000183 RID: 387
		public PathHandler pathHandler;

		// Token: 0x04000184 RID: 388
		public OnPathDelegate callback;

		// Token: 0x04000185 RID: 389
		private PathState state;

		// Token: 0x04000186 RID: 390
		private object stateLock = new object();

		// Token: 0x04000187 RID: 391
		private PathCompleteState pathCompleteState;

		// Token: 0x04000188 RID: 392
		private string _errorLog = string.Empty;

		// Token: 0x04000189 RID: 393
		private GraphNode[] _path;

		// Token: 0x0400018A RID: 394
		private Vector3[] _vectorPath;

		// Token: 0x0400018B RID: 395
		public List<GraphNode> path;

		// Token: 0x0400018C RID: 396
		public List<Vector3> vectorPath;

		// Token: 0x0400018D RID: 397
		protected float maxFrameTime;

		// Token: 0x0400018E RID: 398
		protected PathNode currentR;

		// Token: 0x0400018F RID: 399
		public float duration;

		// Token: 0x04000190 RID: 400
		public int searchIterations;

		// Token: 0x04000191 RID: 401
		public int searchedNodes;

		// Token: 0x04000192 RID: 402
		public DateTime callTime;

		// Token: 0x04000193 RID: 403
		public bool recycled;

		// Token: 0x04000194 RID: 404
		protected bool hasBeenReset;

		// Token: 0x04000195 RID: 405
		public NNConstraint nnConstraint = PathNNConstraint.Default;

		// Token: 0x04000196 RID: 406
		public Path next;

		// Token: 0x04000197 RID: 407
		public int radius;

		// Token: 0x04000198 RID: 408
		public int walkabilityMask = -1;

		// Token: 0x04000199 RID: 409
		public int height;

		// Token: 0x0400019A RID: 410
		public int turnRadius;

		// Token: 0x0400019B RID: 411
		public int speed;

		// Token: 0x0400019C RID: 412
		public Heuristic heuristic;

		// Token: 0x0400019D RID: 413
		public float heuristicScale = 1f;

		// Token: 0x0400019E RID: 414
		public ushort pathID;

		// Token: 0x0400019F RID: 415
		protected Int3 hTarget;

		// Token: 0x040001A0 RID: 416
		public int enabledTags = -1;

		// Token: 0x040001A1 RID: 417
		protected int[] _tagPenalties = new int[0];

		// Token: 0x040001A2 RID: 418
		private List<object> claimed = new List<object>();

		// Token: 0x040001A3 RID: 419
		private bool releasedNotSilent;
	}
}
