using System;
using System.Collections.Generic;
using Pathfinding.Serialization;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200002F RID: 47
	public abstract class MeshNode : GraphNode
	{
		// Token: 0x06000220 RID: 544 RVA: 0x0001131C File Offset: 0x0000F51C
		public MeshNode(AstarPath astar) : base(astar)
		{
		}

		// Token: 0x06000221 RID: 545
		public abstract Int3 GetVertex(int i);

		// Token: 0x06000222 RID: 546
		public abstract int GetVertexCount();

		// Token: 0x06000223 RID: 547
		public abstract Vector3 ClosestPointOnNode(Vector3 p);

		// Token: 0x06000224 RID: 548
		public abstract Vector3 ClosestPointOnNodeXZ(Vector3 p);

		// Token: 0x06000225 RID: 549 RVA: 0x00011328 File Offset: 0x0000F528
		public override void ClearConnections(bool alsoReverse)
		{
			if (alsoReverse && this.connections != null)
			{
				for (int i = 0; i < this.connections.Length; i++)
				{
					this.connections[i].RemoveConnection(this);
				}
			}
			this.connections = null;
			this.connectionCosts = null;
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0001137C File Offset: 0x0000F57C
		public override void GetConnections(GraphNodeDelegate del)
		{
			if (this.connections == null)
			{
				return;
			}
			for (int i = 0; i < this.connections.Length; i++)
			{
				del(this.connections[i]);
			}
		}

		// Token: 0x06000227 RID: 551 RVA: 0x000113BC File Offset: 0x0000F5BC
		public override void FloodFill(Stack<GraphNode> stack, uint region)
		{
			if (this.connections == null)
			{
				return;
			}
			for (int i = 0; i < this.connections.Length; i++)
			{
				GraphNode graphNode = this.connections[i];
				if (graphNode.Area != region)
				{
					graphNode.Area = region;
					stack.Push(graphNode);
				}
			}
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00011414 File Offset: 0x0000F614
		public override bool ContainsConnection(GraphNode node)
		{
			for (int i = 0; i < this.connections.Length; i++)
			{
				if (this.connections[i] == node)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0001144C File Offset: 0x0000F64C
		public override void UpdateRecursiveG(Path path, PathNode pathNode, PathHandler handler)
		{
			base.UpdateG(path, pathNode);
			handler.PushNode(pathNode);
			for (int i = 0; i < this.connections.Length; i++)
			{
				GraphNode graphNode = this.connections[i];
				PathNode pathNode2 = handler.GetPathNode(graphNode);
				if (pathNode2.parent == pathNode && pathNode2.pathID == handler.PathID)
				{
					graphNode.UpdateRecursiveG(path, pathNode2, handler);
				}
			}
		}

		// Token: 0x0600022A RID: 554 RVA: 0x000114B8 File Offset: 0x0000F6B8
		public override void AddConnection(GraphNode node, uint cost)
		{
			if (this.connections != null)
			{
				for (int i = 0; i < this.connections.Length; i++)
				{
					if (this.connections[i] == node)
					{
						this.connectionCosts[i] = cost;
						return;
					}
				}
			}
			int num = (this.connections == null) ? 0 : this.connections.Length;
			GraphNode[] array = new GraphNode[num + 1];
			uint[] array2 = new uint[num + 1];
			for (int j = 0; j < num; j++)
			{
				array[j] = this.connections[j];
				array2[j] = this.connectionCosts[j];
			}
			array[num] = node;
			array2[num] = cost;
			this.connections = array;
			this.connectionCosts = array2;
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00011574 File Offset: 0x0000F774
		public override void RemoveConnection(GraphNode node)
		{
			if (this.connections == null)
			{
				return;
			}
			for (int i = 0; i < this.connections.Length; i++)
			{
				if (this.connections[i] == node)
				{
					int num = this.connections.Length;
					GraphNode[] array = new GraphNode[num - 1];
					uint[] array2 = new uint[num - 1];
					for (int j = 0; j < i; j++)
					{
						array[j] = this.connections[j];
						array2[j] = this.connectionCosts[j];
					}
					for (int k = i + 1; k < num; k++)
					{
						array[k - 1] = this.connections[k];
						array2[k - 1] = this.connectionCosts[k];
					}
					this.connections = array;
					this.connectionCosts = array2;
					return;
				}
			}
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00011644 File Offset: 0x0000F844
		public virtual bool ContainsPoint(Int3 p)
		{
			bool flag = false;
			int vertexCount = this.GetVertexCount();
			int i = 0;
			int i2 = vertexCount - 1;
			while (i < vertexCount)
			{
				if (((this.GetVertex(i).z <= p.z && p.z < this.GetVertex(i2).z) || (this.GetVertex(i2).z <= p.z && p.z < this.GetVertex(i).z)) && p.x < (this.GetVertex(i2).x - this.GetVertex(i).x) * (p.z - this.GetVertex(i).z) / (this.GetVertex(i2).z - this.GetVertex(i).z) + this.GetVertex(i).x)
				{
					flag = !flag;
				}
				i2 = i++;
			}
			return flag;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00011764 File Offset: 0x0000F964
		public override void SerializeReferences(GraphSerializationContext ctx)
		{
			if (this.connections == null)
			{
				ctx.writer.Write(-1);
			}
			else
			{
				ctx.writer.Write(this.connections.Length);
				for (int i = 0; i < this.connections.Length; i++)
				{
					ctx.writer.Write(ctx.GetNodeIdentifier(this.connections[i]));
					ctx.writer.Write(this.connectionCosts[i]);
				}
			}
		}

		// Token: 0x0600022E RID: 558 RVA: 0x000117E8 File Offset: 0x0000F9E8
		public override void DeserializeReferences(GraphSerializationContext ctx)
		{
			int num = ctx.reader.ReadInt32();
			if (num == -1)
			{
				this.connections = null;
				this.connectionCosts = null;
			}
			else
			{
				this.connections = new GraphNode[num];
				this.connectionCosts = new uint[num];
				for (int i = 0; i < num; i++)
				{
					this.connections[i] = ctx.GetNodeFromIdentifier(ctx.reader.ReadInt32());
					this.connectionCosts[i] = ctx.reader.ReadUInt32();
				}
			}
		}

		// Token: 0x04000181 RID: 385
		public GraphNode[] connections;

		// Token: 0x04000182 RID: 386
		public uint[] connectionCosts;
	}
}
