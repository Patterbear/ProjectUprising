using System;

namespace Pathfinding
{
	// Token: 0x02000072 RID: 114
	public class QuadtreeNode : GraphNode
	{
		// Token: 0x060004A8 RID: 1192 RVA: 0x0002670C File Offset: 0x0002490C
		public QuadtreeNode(AstarPath astar) : base(astar)
		{
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00026718 File Offset: 0x00024918
		public void SetPosition(Int3 value)
		{
			this.position = value;
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00026724 File Offset: 0x00024924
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

		// Token: 0x060004AB RID: 1195 RVA: 0x00026764 File Offset: 0x00024964
		public override void AddConnection(GraphNode node, uint cost)
		{
			throw new NotImplementedException("QuadTree Nodes do not have support for adding manual connections");
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00026770 File Offset: 0x00024970
		public override void RemoveConnection(GraphNode node)
		{
			throw new NotImplementedException("QuadTree Nodes do not have support for adding manual connections");
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0002677C File Offset: 0x0002497C
		public override void ClearConnections(bool alsoReverse)
		{
			if (alsoReverse)
			{
				for (int i = 0; i < this.connections.Length; i++)
				{
					this.connections[i].RemoveConnection(this);
				}
			}
			this.connections = null;
			this.connectionCosts = null;
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x000267C4 File Offset: 0x000249C4
		public override void Open(Path path, PathNode pathNode, PathHandler handler)
		{
			if (this.connections == null)
			{
				return;
			}
			for (int i = 0; i < this.connections.Length; i++)
			{
				GraphNode graphNode = this.connections[i];
				if (path.CanTraverse(graphNode))
				{
					PathNode pathNode2 = handler.GetPathNode(graphNode);
					if (pathNode2.pathID != handler.PathID)
					{
						pathNode2.node = graphNode;
						pathNode2.parent = pathNode;
						pathNode2.pathID = handler.PathID;
						pathNode2.cost = this.connectionCosts[i];
						pathNode2.H = path.CalculateHScore(graphNode);
						graphNode.UpdateG(path, pathNode2);
						handler.PushNode(pathNode2);
					}
					else
					{
						uint num = this.connectionCosts[i];
						if (pathNode.G + num + path.GetTraversalCost(graphNode) < pathNode2.G)
						{
							pathNode2.cost = num;
							pathNode2.parent = pathNode;
							graphNode.UpdateRecursiveG(path, pathNode2, handler);
						}
						else if (pathNode2.G + num + path.GetTraversalCost(this) < pathNode.G && graphNode.ContainsConnection(this))
						{
							pathNode.parent = pathNode2;
							pathNode.cost = num;
							this.UpdateRecursiveG(path, pathNode, handler);
						}
					}
				}
			}
		}

		// Token: 0x04000364 RID: 868
		public GraphNode[] connections;

		// Token: 0x04000365 RID: 869
		public uint[] connectionCosts;
	}
}
