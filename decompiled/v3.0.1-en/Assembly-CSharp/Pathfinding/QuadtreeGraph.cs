using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000071 RID: 113
	public class QuadtreeGraph : NavGraph
	{
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x00025F84 File Offset: 0x00024184
		// (set) Token: 0x06000499 RID: 1177 RVA: 0x00025F8C File Offset: 0x0002418C
		public int Width { get; protected set; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x00025F98 File Offset: 0x00024198
		// (set) Token: 0x0600049B RID: 1179 RVA: 0x00025FA0 File Offset: 0x000241A0
		public int Height { get; protected set; }

		// Token: 0x0600049C RID: 1180 RVA: 0x00025FAC File Offset: 0x000241AC
		public override void GetNodes(GraphNodeDelegateCancelable del)
		{
			if (this.root == null)
			{
				return;
			}
			this.root.GetNodes(del);
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00025FC8 File Offset: 0x000241C8
		public bool CheckCollision(int x, int y)
		{
			Vector3 position = this.LocalToWorldPosition(x, y, 1);
			return !Physics.CheckSphere(position, this.nodeSize * 1.4142f, this.layerMask);
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00026004 File Offset: 0x00024204
		public int CheckNode(int xs, int ys, int width)
		{
			Debug.Log(string.Concat(new object[]
			{
				"Checking Node ",
				xs,
				" ",
				ys,
				" width: ",
				width
			}));
			bool flag = this.map[xs + ys * this.Width];
			for (int i = xs; i < xs + width; i++)
			{
				for (int j = ys; j < ys + width; j++)
				{
					if (this.map[i + j * this.Width] != flag)
					{
						return -1;
					}
				}
			}
			return (!flag) ? 0 : 1;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x000260BC File Offset: 0x000242BC
		public override void ScanInternal(OnScanStatus statusCallback)
		{
			this.Width = 1 << this.editorWidthLog2;
			this.Height = 1 << this.editorHeightLog2;
			this.map = new BitArray(this.Width * this.Height);
			for (int i = 0; i < this.Width; i++)
			{
				for (int j = 0; j < this.Height; j++)
				{
					this.map.Set(i + j * this.Width, this.CheckCollision(i, j));
				}
			}
			QuadtreeNodeHolder holder = new QuadtreeNodeHolder();
			this.CreateNodeRec(holder, 0, 0, 0);
			this.root = holder;
			this.RecalculateConnectionsRec(this.root, 0, 0, 0);
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00026174 File Offset: 0x00024374
		public void RecalculateConnectionsRec(QuadtreeNodeHolder holder, int depth, int x, int y)
		{
			if (holder.node != null)
			{
				this.RecalculateConnections(holder, depth, x, y);
			}
			else
			{
				int num = 1 << Math.Min(this.editorHeightLog2, this.editorWidthLog2) - depth;
				this.RecalculateConnectionsRec(holder.c0, depth + 1, x, y);
				this.RecalculateConnectionsRec(holder.c1, depth + 1, x + num / 2, y);
				this.RecalculateConnectionsRec(holder.c2, depth + 1, x + num / 2, y + num / 2);
				this.RecalculateConnectionsRec(holder.c3, depth + 1, x, y + num / 2);
			}
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00026210 File Offset: 0x00024410
		public Vector3 LocalToWorldPosition(int x, int y, int width)
		{
			return new Vector3(((float)x + (float)width * 0.5f) * this.nodeSize, 0f, ((float)y + (float)width * 0.5f) * this.nodeSize);
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x0002624C File Offset: 0x0002444C
		public void CreateNodeRec(QuadtreeNodeHolder holder, int depth, int x, int y)
		{
			int num = 1 << Math.Min(this.editorHeightLog2, this.editorWidthLog2) - depth;
			int num2;
			if (depth < this.minDepth)
			{
				num2 = -1;
			}
			else
			{
				num2 = this.CheckNode(x, y, num);
			}
			if (num2 == 1 || num2 == 0 || num == 1)
			{
				QuadtreeNode quadtreeNode = new QuadtreeNode(this.active);
				quadtreeNode.SetPosition((Int3)this.LocalToWorldPosition(x, y, num));
				quadtreeNode.Walkable = (num2 == 1);
				holder.node = quadtreeNode;
			}
			else
			{
				holder.c0 = new QuadtreeNodeHolder();
				holder.c1 = new QuadtreeNodeHolder();
				holder.c2 = new QuadtreeNodeHolder();
				holder.c3 = new QuadtreeNodeHolder();
				this.CreateNodeRec(holder.c0, depth + 1, x, y);
				this.CreateNodeRec(holder.c1, depth + 1, x + num / 2, y);
				this.CreateNodeRec(holder.c2, depth + 1, x + num / 2, y + num / 2);
				this.CreateNodeRec(holder.c3, depth + 1, x, y + num / 2);
			}
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00026360 File Offset: 0x00024560
		public void RecalculateConnections(QuadtreeNodeHolder holder, int depth, int x, int y)
		{
			if (this.root == null)
			{
				throw new InvalidOperationException("Graph contains no nodes");
			}
			if (holder.node == null)
			{
				throw new ArgumentException("No leaf node specified. Holder has no node.");
			}
			int num = 1 << Math.Min(this.editorHeightLog2, this.editorWidthLog2) - depth;
			List<QuadtreeNode> list = new List<QuadtreeNode>();
			List<QuadtreeNode> arr = list;
			QuadtreeNodeHolder holder2 = this.root;
			int depth2 = 0;
			int x2 = 0;
			int y2 = 0;
			IntRect intRect = new IntRect(x, y, x + num, y + num);
			this.AddNeighboursRec(arr, holder2, depth2, x2, y2, intRect.Expand(0), holder.node);
			holder.node.connections = list.ToArray();
			holder.node.connectionCosts = new uint[list.Count];
			for (int i = 0; i < list.Count; i++)
			{
				uint costMagnitude = (uint)(list[i].position - holder.node.position).costMagnitude;
				holder.node.connectionCosts[i] = costMagnitude;
			}
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0002645C File Offset: 0x0002465C
		public void AddNeighboursRec(List<QuadtreeNode> arr, QuadtreeNodeHolder holder, int depth, int x, int y, IntRect bounds, QuadtreeNode dontInclude)
		{
			int num = 1 << Math.Min(this.editorHeightLog2, this.editorWidthLog2) - depth;
			IntRect a = new IntRect(x, y, x + num, y + num);
			if (!IntRect.Intersects(a, bounds))
			{
				return;
			}
			if (holder.node != null)
			{
				if (holder.node != dontInclude)
				{
					arr.Add(holder.node);
				}
			}
			else
			{
				this.AddNeighboursRec(arr, holder.c0, depth + 1, x, y, bounds, dontInclude);
				this.AddNeighboursRec(arr, holder.c1, depth + 1, x + num / 2, y, bounds, dontInclude);
				this.AddNeighboursRec(arr, holder.c2, depth + 1, x + num / 2, y + num / 2, bounds, dontInclude);
				this.AddNeighboursRec(arr, holder.c3, depth + 1, x, y + num / 2, bounds, dontInclude);
			}
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0002653C File Offset: 0x0002473C
		public QuadtreeNode QueryPoint(int qx, int qy)
		{
			if (this.root == null)
			{
				return null;
			}
			QuadtreeNodeHolder quadtreeNodeHolder = this.root;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			while (quadtreeNodeHolder.node == null)
			{
				int num4 = 1 << Math.Min(this.editorHeightLog2, this.editorWidthLog2) - num;
				if (qx >= num2 + num4 / 2)
				{
					num2 += num4 / 2;
					if (qy >= num3 + num4 / 2)
					{
						num3 += num4 / 2;
						quadtreeNodeHolder = quadtreeNodeHolder.c2;
					}
					else
					{
						quadtreeNodeHolder = quadtreeNodeHolder.c1;
					}
				}
				else if (qy >= num3 + num4 / 2)
				{
					num3 += num4 / 2;
					quadtreeNodeHolder = quadtreeNodeHolder.c3;
				}
				else
				{
					quadtreeNodeHolder = quadtreeNodeHolder.c0;
				}
				num++;
			}
			return quadtreeNodeHolder.node;
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x000265FC File Offset: 0x000247FC
		public override void OnDrawGizmos(bool drawNodes)
		{
			base.OnDrawGizmos(drawNodes);
			if (!drawNodes)
			{
				return;
			}
			if (this.root != null)
			{
				this.DrawRec(this.root, 0, 0, 0, Vector3.zero);
			}
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00026638 File Offset: 0x00024838
		public void DrawRec(QuadtreeNodeHolder h, int depth, int x, int y, Vector3 parentPos)
		{
			int num = 1 << Math.Min(this.editorHeightLog2, this.editorWidthLog2) - depth;
			Vector3 vector = this.LocalToWorldPosition(x, y, num);
			Debug.DrawLine(vector, parentPos, Color.red);
			if (h.node != null)
			{
				Debug.DrawRay(vector, Vector3.down, (!h.node.Walkable) ? Color.yellow : Color.green);
			}
			else
			{
				this.DrawRec(h.c0, depth + 1, x, y, vector);
				this.DrawRec(h.c1, depth + 1, x + num / 2, y, vector);
				this.DrawRec(h.c2, depth + 1, x + num / 2, y + num / 2, vector);
				this.DrawRec(h.c3, depth + 1, x, y + num / 2, vector);
			}
		}

		// Token: 0x0400035A RID: 858
		public int editorWidthLog2 = 6;

		// Token: 0x0400035B RID: 859
		public int editorHeightLog2 = 6;

		// Token: 0x0400035C RID: 860
		public LayerMask layerMask = -1;

		// Token: 0x0400035D RID: 861
		public float nodeSize = 1f;

		// Token: 0x0400035E RID: 862
		public int minDepth = 3;

		// Token: 0x0400035F RID: 863
		private QuadtreeNodeHolder root;

		// Token: 0x04000360 RID: 864
		public Vector3 center;

		// Token: 0x04000361 RID: 865
		private BitArray map;
	}
}
