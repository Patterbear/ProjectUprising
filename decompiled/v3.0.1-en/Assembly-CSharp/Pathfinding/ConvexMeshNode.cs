using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200006F RID: 111
	public class ConvexMeshNode : MeshNode
	{
		// Token: 0x06000477 RID: 1143 RVA: 0x0002423C File Offset: 0x0002243C
		public ConvexMeshNode(AstarPath astar) : base(astar)
		{
			this.indices = new int[0];
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00024264 File Offset: 0x00022464
		protected static INavmeshHolder GetNavmeshHolder(uint graphIndex)
		{
			return ConvexMeshNode.navmeshHolders[(int)graphIndex];
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00024270 File Offset: 0x00022470
		public void SetPosition(Int3 p)
		{
			this.position = p;
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x0002427C File Offset: 0x0002247C
		public int GetVertexIndex(int i)
		{
			return this.indices[i];
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00024288 File Offset: 0x00022488
		public override Int3 GetVertex(int i)
		{
			return ConvexMeshNode.GetNavmeshHolder(base.GraphIndex).GetVertex(this.GetVertexIndex(i));
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x000242A4 File Offset: 0x000224A4
		public override int GetVertexCount()
		{
			return this.indices.Length;
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x000242B0 File Offset: 0x000224B0
		public override Vector3 ClosestPointOnNode(Vector3 p)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x000242B8 File Offset: 0x000224B8
		public override Vector3 ClosestPointOnNodeXZ(Vector3 p)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x000242C0 File Offset: 0x000224C0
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

		// Token: 0x06000481 RID: 1153 RVA: 0x00024300 File Offset: 0x00022500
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

		// Token: 0x04000344 RID: 836
		private int[] indices;

		// Token: 0x04000345 RID: 837
		protected static INavmeshHolder[] navmeshHolders = new INavmeshHolder[0];
	}
}
