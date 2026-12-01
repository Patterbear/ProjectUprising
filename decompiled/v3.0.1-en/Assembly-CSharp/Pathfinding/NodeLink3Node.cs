using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000025 RID: 37
	public class NodeLink3Node : PointNode
	{
		// Token: 0x060001BD RID: 445 RVA: 0x0000F880 File Offset: 0x0000DA80
		public NodeLink3Node(AstarPath active) : base(active)
		{
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000F88C File Offset: 0x0000DA8C
		public override bool GetPortal(GraphNode other, List<Vector3> left, List<Vector3> right, bool backwards)
		{
			if (this.connections.Length < 2)
			{
				return false;
			}
			if (this.connections.Length != 2)
			{
				throw new Exception("Invalid NodeLink3Node. Expected 2 connections, found " + this.connections.Length);
			}
			if (left != null)
			{
				left.Add(this.portalA);
				right.Add(this.portalB);
			}
			return true;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000F8F4 File Offset: 0x0000DAF4
		public GraphNode GetOther(GraphNode a)
		{
			if (this.connections.Length < 2)
			{
				return null;
			}
			if (this.connections.Length != 2)
			{
				throw new Exception("Invalid NodeLink3Node. Expected 2 connections, found " + this.connections.Length);
			}
			return (a != this.connections[0]) ? (this.connections[0] as NodeLink3Node).GetOtherInternal(this) : (this.connections[1] as NodeLink3Node).GetOtherInternal(this);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000F978 File Offset: 0x0000DB78
		private GraphNode GetOtherInternal(GraphNode a)
		{
			if (this.connections.Length < 2)
			{
				return null;
			}
			return (a != this.connections[0]) ? this.connections[0] : this.connections[1];
		}

		// Token: 0x04000156 RID: 342
		public NodeLink3 link;

		// Token: 0x04000157 RID: 343
		public Vector3 portalA;

		// Token: 0x04000158 RID: 344
		public Vector3 portalB;
	}
}
