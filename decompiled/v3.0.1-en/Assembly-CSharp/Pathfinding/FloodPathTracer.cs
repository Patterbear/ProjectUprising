using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x020000BA RID: 186
	public class FloodPathTracer : ABPath
	{
		// Token: 0x060006DE RID: 1758 RVA: 0x00040AF8 File Offset: 0x0003ECF8
		[Obsolete("Use the Construct method instead")]
		public FloodPathTracer(Vector3 start, FloodPath flood, OnPathDelegate callbackDelegate)
		{
			throw new Exception("This constructor is obsolete");
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00040B0C File Offset: 0x0003ED0C
		public FloodPathTracer()
		{
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x00040B14 File Offset: 0x0003ED14
		public static FloodPathTracer Construct(Vector3 start, FloodPath flood, OnPathDelegate callback = null)
		{
			FloodPathTracer path = PathPool<FloodPathTracer>.GetPath();
			path.Setup(start, flood, callback);
			return path;
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x00040B34 File Offset: 0x0003ED34
		protected void Setup(Vector3 start, FloodPath flood, OnPathDelegate callback)
		{
			this.flood = flood;
			if (flood == null || flood.GetState() < PathState.Returned)
			{
				throw new ArgumentException("You must supply a calculated FloodPath to the 'flood' argument");
			}
			base.Setup(start, flood.originalStartPoint, callback);
			this.nnConstraint = new FloodPathConstraint(flood);
			this.hasEndPoint = false;
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x00040B88 File Offset: 0x0003ED88
		public override void Reset()
		{
			base.Reset();
			this.flood = null;
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00040B98 File Offset: 0x0003ED98
		protected override void Recycle()
		{
			PathPool<FloodPathTracer>.Recycle(this);
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00040BA0 File Offset: 0x0003EDA0
		public override void Initialize()
		{
			if (this.startNode != null && this.flood.HasPathTo(this.startNode))
			{
				this.Trace(this.startNode);
				base.CompleteState = PathCompleteState.Complete;
			}
			else
			{
				base.Error();
				base.LogError("Could not find valid start node");
			}
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00040BF8 File Offset: 0x0003EDF8
		public override void CalculateStep(long targetTick)
		{
			if (!base.IsDone())
			{
				base.Error();
				base.LogError("Something went wrong. At this point the path should be completed");
			}
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x00040C18 File Offset: 0x0003EE18
		public void Trace(GraphNode from)
		{
			GraphNode graphNode = from;
			int num = 0;
			while (graphNode != null)
			{
				this.path.Add(graphNode);
				this.vectorPath.Add((Vector3)graphNode.position);
				graphNode = this.flood.GetParent(graphNode);
				num++;
				if (num > 1024)
				{
					Debug.LogWarning("Inifinity loop? >1024 node path. Remove this message if you really have that long paths (FloodPathTracer.cs, Trace function)");
					break;
				}
			}
		}

		// Token: 0x0400054D RID: 1357
		protected FloodPath flood;
	}
}
