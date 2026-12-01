using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200004C RID: 76
	public struct NNInfo
	{
		// Token: 0x06000352 RID: 850 RVA: 0x00018A34 File Offset: 0x00016C34
		public NNInfo(GraphNode node)
		{
			this.node = node;
			this.constrainedNode = null;
			this.constClampedPosition = Vector3.zero;
			if (node != null)
			{
				this.clampedPosition = (Vector3)node.position;
			}
			else
			{
				this.clampedPosition = Vector3.zero;
			}
		}

		// Token: 0x06000353 RID: 851 RVA: 0x00018A84 File Offset: 0x00016C84
		public void SetConstrained(GraphNode constrainedNode, Vector3 clampedPosition)
		{
			this.constrainedNode = constrainedNode;
			this.constClampedPosition = clampedPosition;
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00018A94 File Offset: 0x00016C94
		public void UpdateInfo()
		{
			if (this.node != null)
			{
				this.clampedPosition = (Vector3)this.node.position;
			}
			else
			{
				this.clampedPosition = Vector3.zero;
			}
			if (this.constrainedNode != null)
			{
				this.constClampedPosition = (Vector3)this.constrainedNode.position;
			}
			else
			{
				this.constClampedPosition = Vector3.zero;
			}
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00018B04 File Offset: 0x00016D04
		public static explicit operator Vector3(NNInfo ob)
		{
			return ob.clampedPosition;
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00018B10 File Offset: 0x00016D10
		public static explicit operator GraphNode(NNInfo ob)
		{
			return ob.node;
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00018B1C File Offset: 0x00016D1C
		public static explicit operator NNInfo(GraphNode ob)
		{
			return new NNInfo(ob);
		}

		// Token: 0x04000260 RID: 608
		public GraphNode node;

		// Token: 0x04000261 RID: 609
		public GraphNode constrainedNode;

		// Token: 0x04000262 RID: 610
		public Vector3 clampedPosition;

		// Token: 0x04000263 RID: 611
		public Vector3 constClampedPosition;
	}
}
