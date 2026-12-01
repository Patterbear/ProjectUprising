using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000023 RID: 35
	[AddComponentMenu("Pathfinding/Link")]
	public class NodeLink : GraphModifier
	{
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600019E RID: 414 RVA: 0x0000EC10 File Offset: 0x0000CE10
		public Transform Start
		{
			get
			{
				return base.transform;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600019F RID: 415 RVA: 0x0000EC18 File Offset: 0x0000CE18
		public Transform End
		{
			get
			{
				return this.end;
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000EC20 File Offset: 0x0000CE20
		public override void OnPostScan()
		{
			if (AstarPath.active.isScanning)
			{
				this.InternalOnPostScan();
			}
			else
			{
				AstarPath.active.AddWorkItem(new AstarPath.AstarWorkItem(delegate(bool force)
				{
					this.InternalOnPostScan();
					return true;
				}));
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000EC58 File Offset: 0x0000CE58
		public void InternalOnPostScan()
		{
			this.Apply();
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000EC60 File Offset: 0x0000CE60
		public override void OnGraphsPostUpdate()
		{
			if (!AstarPath.active.isScanning)
			{
				AstarPath.active.AddWorkItem(new AstarPath.AstarWorkItem(delegate(bool force)
				{
					this.InternalOnPostScan();
					return true;
				}));
			}
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000EC98 File Offset: 0x0000CE98
		public virtual void Apply()
		{
			if (this.Start == null || this.End == null || AstarPath.active == null)
			{
				return;
			}
			GraphNode node = AstarPath.active.GetNearest(this.Start.position).node;
			GraphNode node2 = AstarPath.active.GetNearest(this.End.position).node;
			if (node == null || node2 == null)
			{
				return;
			}
			if (this.deleteConnection)
			{
				node.RemoveConnection(node2);
				if (!this.oneWay)
				{
					node2.RemoveConnection(node);
				}
			}
			else
			{
				uint cost = (uint)Math.Round((double)((float)(node.position - node2.position).costMagnitude * this.costFactor));
				node.AddConnection(node2, cost);
				if (!this.oneWay)
				{
					node2.AddConnection(node, cost);
				}
			}
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0000ED90 File Offset: 0x0000CF90
		public void OnDrawGizmos()
		{
			if (this.Start == null || this.End == null)
			{
				return;
			}
			Vector3 position = this.Start.position;
			Vector3 position2 = this.End.position;
			Gizmos.color = ((!this.deleteConnection) ? Color.green : Color.red);
			this.DrawGizmoBezier(position, position2);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000EE00 File Offset: 0x0000D000
		private void DrawGizmoBezier(Vector3 p1, Vector3 p2)
		{
			Vector3 vector = p2 - p1;
			if (vector == Vector3.zero)
			{
				return;
			}
			Vector3 rhs = Vector3.Cross(Vector3.up, vector);
			Vector3 vector2 = Vector3.Cross(vector, rhs).normalized;
			vector2 *= vector.magnitude * 0.1f;
			Vector3 p3 = p1 + vector2;
			Vector3 p4 = p2 + vector2;
			Vector3 from = p1;
			for (int i = 1; i <= 20; i++)
			{
				float t = (float)i / 20f;
				Vector3 vector3 = AstarMath.CubicBezier(p1, p3, p4, p2, t);
				Gizmos.DrawLine(from, vector3);
				from = vector3;
			}
		}

		// Token: 0x04000145 RID: 325
		public Transform end;

		// Token: 0x04000146 RID: 326
		public float costFactor = 1f;

		// Token: 0x04000147 RID: 327
		public bool oneWay;

		// Token: 0x04000148 RID: 328
		public bool deleteConnection;
	}
}
