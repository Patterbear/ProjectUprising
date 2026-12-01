using System;
using Pathfinding.Serialization;
using Pathfinding.Serialization.JsonFx;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200005C RID: 92
	public abstract class NavGraph
	{
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000380 RID: 896 RVA: 0x0001937C File Offset: 0x0001757C
		// (set) Token: 0x06000381 RID: 897 RVA: 0x000193C4 File Offset: 0x000175C4
		[JsonMember]
		public Pathfinding.Util.Guid guid
		{
			get
			{
				if (this._sguid == null || this._sguid.Length != 16)
				{
					this._sguid = Pathfinding.Util.Guid.NewGuid().ToByteArray();
				}
				return new Pathfinding.Util.Guid(this._sguid);
			}
			set
			{
				this._sguid = value.ToByteArray();
			}
		}

		// Token: 0x06000382 RID: 898 RVA: 0x000193D4 File Offset: 0x000175D4
		public virtual int CountNodes()
		{
			int count = 0;
			GraphNodeDelegateCancelable del = delegate(GraphNode node)
			{
				count++;
				return true;
			};
			this.GetNodes(del);
			return count;
		}

		// Token: 0x06000383 RID: 899
		public abstract void GetNodes(GraphNodeDelegateCancelable del);

		// Token: 0x06000384 RID: 900 RVA: 0x00019408 File Offset: 0x00017608
		public void SetMatrix(Matrix4x4 m)
		{
			this.matrix = m;
			this.inverseMatrix = m.inverse;
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00019420 File Offset: 0x00017620
		public virtual void CreateNodes(int number)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00019428 File Offset: 0x00017628
		public virtual void RelocateNodes(Matrix4x4 oldMatrix, Matrix4x4 newMatrix)
		{
			Matrix4x4 inverse = oldMatrix.inverse;
			Matrix4x4 m = inverse * newMatrix;
			this.GetNodes(delegate(GraphNode node)
			{
				node.position = (Int3)m.MultiplyPoint((Vector3)node.position);
				return true;
			});
			this.SetMatrix(newMatrix);
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0001946C File Offset: 0x0001766C
		public NNInfo GetNearest(Vector3 position)
		{
			return this.GetNearest(position, NNConstraint.None);
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0001947C File Offset: 0x0001767C
		public NNInfo GetNearest(Vector3 position, NNConstraint constraint)
		{
			return this.GetNearest(position, constraint, null);
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00019488 File Offset: 0x00017688
		public virtual NNInfo GetNearest(Vector3 position, NNConstraint constraint, GraphNode hint)
		{
			float maxDistSqr = (!constraint.constrainDistance) ? float.PositiveInfinity : AstarPath.active.maxNearestNodeDistanceSqr;
			float minDist = float.PositiveInfinity;
			GraphNode minNode = null;
			float minConstDist = float.PositiveInfinity;
			GraphNode minConstNode = null;
			this.GetNodes(delegate(GraphNode node)
			{
				float sqrMagnitude = (position - (Vector3)node.position).sqrMagnitude;
				if (sqrMagnitude < minDist)
				{
					minDist = sqrMagnitude;
					minNode = node;
				}
				if (sqrMagnitude < minConstDist && sqrMagnitude < maxDistSqr && constraint.Suitable(node))
				{
					minConstDist = sqrMagnitude;
					minConstNode = node;
				}
				return true;
			});
			NNInfo result = new NNInfo(minNode);
			result.constrainedNode = minConstNode;
			if (minConstNode != null)
			{
				result.constClampedPosition = (Vector3)minConstNode.position;
			}
			else if (minNode != null)
			{
				result.constrainedNode = minNode;
				result.constClampedPosition = (Vector3)minNode.position;
			}
			return result;
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0001957C File Offset: 0x0001777C
		public virtual NNInfo GetNearestForce(Vector3 position, NNConstraint constraint)
		{
			return this.GetNearest(position, constraint);
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00019588 File Offset: 0x00017788
		public virtual void Awake()
		{
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0001958C File Offset: 0x0001778C
		public void SafeOnDestroy()
		{
			AstarPath.RegisterSafeUpdate(new OnVoidDelegate(this.OnDestroy), false);
		}

		// Token: 0x0600038D RID: 909 RVA: 0x000195A4 File Offset: 0x000177A4
		public virtual void OnDestroy()
		{
			this.GetNodes(delegate(GraphNode node)
			{
				node.Destroy();
				return true;
			});
		}

		// Token: 0x0600038E RID: 910 RVA: 0x000195CC File Offset: 0x000177CC
		public void ScanGraph()
		{
			if (AstarPath.OnPreScan != null)
			{
				AstarPath.OnPreScan(AstarPath.active);
			}
			if (AstarPath.OnGraphPreScan != null)
			{
				AstarPath.OnGraphPreScan(this);
			}
			this.ScanInternal();
			if (AstarPath.OnGraphPostScan != null)
			{
				AstarPath.OnGraphPostScan(this);
			}
			if (AstarPath.OnPostScan != null)
			{
				AstarPath.OnPostScan(AstarPath.active);
			}
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0001963C File Offset: 0x0001783C
		[Obsolete("Please use AstarPath.active.Scan or if you really want this.ScanInternal which has the same functionality as this method had")]
		public void Scan()
		{
			throw new Exception("This method is deprecated. Please use AstarPath.active.Scan or if you really want this.ScanInternal which has the same functionality as this method had.");
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00019648 File Offset: 0x00017848
		public void ScanInternal()
		{
			this.ScanInternal(null);
		}

		// Token: 0x06000391 RID: 913
		public abstract void ScanInternal(OnScanStatus statusCallback);

		// Token: 0x06000392 RID: 914 RVA: 0x00019654 File Offset: 0x00017854
		public virtual Color NodeColor(GraphNode node, PathHandler data)
		{
			Color result = AstarColor.NodeConnection;
			bool flag = false;
			if (node == null)
			{
				return AstarColor.NodeConnection;
			}
			GraphDebugMode debugMode = AstarPath.active.debugMode;
			switch (debugMode)
			{
			case GraphDebugMode.Penalty:
				result = Color.Lerp(AstarColor.ConnectionLowLerp, AstarColor.ConnectionHighLerp, node.Penalty / AstarPath.active.debugRoof);
				flag = true;
				break;
			default:
				if (debugMode == GraphDebugMode.Areas)
				{
					result = AstarColor.GetAreaColor(node.Area);
					flag = true;
				}
				break;
			case GraphDebugMode.Tags:
				result = AstarMath.IntToColor((int)node.Tag, 0.5f);
				flag = true;
				break;
			}
			if (!flag)
			{
				if (data == null)
				{
					return AstarColor.NodeConnection;
				}
				PathNode pathNode = data.GetPathNode(node);
				switch (AstarPath.active.debugMode)
				{
				case GraphDebugMode.G:
					result = Color.Lerp(AstarColor.ConnectionLowLerp, AstarColor.ConnectionHighLerp, pathNode.G / AstarPath.active.debugRoof);
					break;
				case GraphDebugMode.H:
					result = Color.Lerp(AstarColor.ConnectionLowLerp, AstarColor.ConnectionHighLerp, pathNode.H / AstarPath.active.debugRoof);
					break;
				case GraphDebugMode.F:
					result = Color.Lerp(AstarColor.ConnectionLowLerp, AstarColor.ConnectionHighLerp, pathNode.F / AstarPath.active.debugRoof);
					break;
				}
			}
			result.a *= 0.5f;
			return result;
		}

		// Token: 0x06000393 RID: 915 RVA: 0x000197C4 File Offset: 0x000179C4
		public virtual void SerializeExtraInfo(GraphSerializationContext ctx)
		{
		}

		// Token: 0x06000394 RID: 916 RVA: 0x000197C8 File Offset: 0x000179C8
		public virtual void DeserializeExtraInfo(GraphSerializationContext ctx)
		{
		}

		// Token: 0x06000395 RID: 917 RVA: 0x000197CC File Offset: 0x000179CC
		public virtual void PostDeserialization()
		{
		}

		// Token: 0x06000396 RID: 918 RVA: 0x000197D0 File Offset: 0x000179D0
		public bool InSearchTree(GraphNode node, Path path)
		{
			if (path == null || path.pathHandler == null)
			{
				return true;
			}
			PathNode pathNode = path.pathHandler.GetPathNode(node);
			return pathNode.pathID == path.pathID;
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0001980C File Offset: 0x00017A0C
		public virtual void OnDrawGizmos(bool drawNodes)
		{
			if (!drawNodes)
			{
				return;
			}
			PathHandler data = AstarPath.active.debugPathData;
			GraphNode node = null;
			GraphNodeDelegate del = delegate(GraphNode o)
			{
				Gizmos.DrawLine((Vector3)node.position, (Vector3)o.position);
			};
			this.GetNodes(delegate(GraphNode _node)
			{
				node = _node;
				Gizmos.color = this.NodeColor(node, AstarPath.active.debugPathData);
				if (AstarPath.active.showSearchTree && !this.InSearchTree(node, AstarPath.active.debugPath))
				{
					return true;
				}
				PathNode pathNode = (data == null) ? null : data.GetPathNode(node);
				if (AstarPath.active.showSearchTree && pathNode != null && pathNode.parent != null)
				{
					Gizmos.DrawLine((Vector3)node.position, (Vector3)pathNode.parent.node.position);
				}
				else
				{
					node.GetConnections(del);
				}
				return true;
			});
		}

		// Token: 0x040002B2 RID: 690
		public byte[] _sguid;

		// Token: 0x040002B3 RID: 691
		public AstarPath active;

		// Token: 0x040002B4 RID: 692
		[JsonMember]
		public uint initialPenalty;

		// Token: 0x040002B5 RID: 693
		[JsonMember]
		public bool open;

		// Token: 0x040002B6 RID: 694
		public uint graphIndex;

		// Token: 0x040002B7 RID: 695
		[JsonMember]
		public string name;

		// Token: 0x040002B8 RID: 696
		[JsonMember]
		public bool drawGizmos = true;

		// Token: 0x040002B9 RID: 697
		[JsonMember]
		public bool infoScreenOpen;

		// Token: 0x040002BA RID: 698
		[JsonMember]
		public Matrix4x4 matrix;

		// Token: 0x040002BB RID: 699
		public Matrix4x4 inverseMatrix;
	}
}
