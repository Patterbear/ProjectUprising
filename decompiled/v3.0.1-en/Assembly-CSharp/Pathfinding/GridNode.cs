using System;
using System.Collections.Generic;
using Pathfinding.Serialization;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200006B RID: 107
	public class GridNode : GraphNode
	{
		// Token: 0x06000438 RID: 1080 RVA: 0x00022300 File Offset: 0x00020500
		public GridNode(AstarPath astar) : base(astar)
		{
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0002231C File Offset: 0x0002051C
		public static GridGraph GetGridGraph(uint graphIndex)
		{
			return GridNode._gridGraphs[(int)graphIndex];
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x00022328 File Offset: 0x00020528
		public static void SetGridGraph(int graphIndex, GridGraph graph)
		{
			if (GridNode._gridGraphs.Length <= graphIndex)
			{
				GridGraph[] array = new GridGraph[graphIndex + 1];
				for (int i = 0; i < GridNode._gridGraphs.Length; i++)
				{
					array[i] = GridNode._gridGraphs[i];
				}
				GridNode._gridGraphs = array;
			}
			GridNode._gridGraphs[graphIndex] = graph;
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0002237C File Offset: 0x0002057C
		[Obsolete("This method has been deprecated. Please use NodeInGridIndex instead.", true)]
		public int GetIndex()
		{
			return 0;
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x00022380 File Offset: 0x00020580
		public bool GetConnectionInternal(int dir)
		{
			return (this.gridFlags >> dir & 1) != 0;
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00022398 File Offset: 0x00020598
		public void SetConnectionInternal(int dir, bool value)
		{
			this.gridFlags = (ushort)(((int)this.gridFlags & ~(1 << dir)) | ((!value) ? 0 : 1) << (dir & 31));
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x000223D0 File Offset: 0x000205D0
		public void ResetConnectionsInternal()
		{
			this.gridFlags = (ushort)((int)this.gridFlags & -256);
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x000223E8 File Offset: 0x000205E8
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x000223FC File Offset: 0x000205FC
		public bool EdgeNode
		{
			get
			{
				return (this.gridFlags & 1024) != 0;
			}
			set
			{
				this.gridFlags = (ushort)(((int)this.gridFlags & -1025) | ((!value) ? 0 : 1024));
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x00022424 File Offset: 0x00020624
		// (set) Token: 0x06000443 RID: 1091 RVA: 0x00022438 File Offset: 0x00020638
		public bool WalkableErosion
		{
			get
			{
				return (this.gridFlags & 256) != 0;
			}
			set
			{
				this.gridFlags = (ushort)(((int)this.gridFlags & -257) | ((!value) ? 0 : 256));
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x00022460 File Offset: 0x00020660
		// (set) Token: 0x06000445 RID: 1093 RVA: 0x00022474 File Offset: 0x00020674
		public bool TmpWalkable
		{
			get
			{
				return (this.gridFlags & 512) != 0;
			}
			set
			{
				this.gridFlags = (ushort)(((int)this.gridFlags & -513) | ((!value) ? 0 : 512));
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x0002249C File Offset: 0x0002069C
		// (set) Token: 0x06000447 RID: 1095 RVA: 0x000224A4 File Offset: 0x000206A4
		public int NodeInGridIndex
		{
			get
			{
				return this.nodeInGridIndex;
			}
			set
			{
				this.nodeInGridIndex = value;
			}
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x000224B0 File Offset: 0x000206B0
		public override void ClearConnections(bool alsoReverse)
		{
			if (alsoReverse)
			{
				GridGraph gridGraph = GridNode.GetGridGraph(base.GraphIndex);
				for (int i = 0; i < 8; i++)
				{
					GridNode nodeConnection = gridGraph.GetNodeConnection(this, i);
					if (nodeConnection != null)
					{
						nodeConnection.SetConnectionInternal((i >= 4) ? 7 : ((i + 2) % 4), false);
					}
				}
			}
			this.ResetConnectionsInternal();
			if (alsoReverse && this.connections != null)
			{
				for (int j = 0; j < this.connections.Length; j++)
				{
					this.connections[j].RemoveConnection(this);
				}
			}
			this.connections = null;
			this.connectionCosts = null;
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x00022558 File Offset: 0x00020758
		public override void GetConnections(GraphNodeDelegate del)
		{
			GridGraph gridGraph = GridNode.GetGridGraph(base.GraphIndex);
			int[] neighbourOffsets = gridGraph.neighbourOffsets;
			GridNode[] nodes = gridGraph.nodes;
			for (int i = 0; i < 8; i++)
			{
				if (this.GetConnectionInternal(i))
				{
					GridNode gridNode = nodes[this.nodeInGridIndex + neighbourOffsets[i]];
					if (gridNode != null)
					{
						del(gridNode);
					}
				}
			}
			if (this.connections != null)
			{
				for (int j = 0; j < this.connections.Length; j++)
				{
					del(this.connections[j]);
				}
			}
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x000225F4 File Offset: 0x000207F4
		public override bool GetPortal(GraphNode other, List<Vector3> left, List<Vector3> right, bool backwards)
		{
			if (backwards)
			{
				return true;
			}
			GridGraph gridGraph = GridNode.GetGridGraph(base.GraphIndex);
			int[] neighbourOffsets = gridGraph.neighbourOffsets;
			GridNode[] nodes = gridGraph.nodes;
			for (int i = 0; i < 4; i++)
			{
				if (this.GetConnectionInternal(i) && other == nodes[this.nodeInGridIndex + neighbourOffsets[i]])
				{
					Vector3 a = (Vector3)(this.position + other.position) * 0.5f;
					Vector3 vector = Vector3.Cross(gridGraph.collision.up, (Vector3)(other.position - this.position));
					vector.Normalize();
					vector *= gridGraph.nodeSize * 0.5f;
					left.Add(a - vector);
					right.Add(a + vector);
					return true;
				}
			}
			for (int j = 4; j < 8; j++)
			{
				if (this.GetConnectionInternal(j) && other == nodes[this.nodeInGridIndex + neighbourOffsets[j]])
				{
					bool flag = false;
					bool flag2 = false;
					if (this.GetConnectionInternal(j - 4))
					{
						GridNode gridNode = nodes[this.nodeInGridIndex + neighbourOffsets[j - 4]];
						if (gridNode.Walkable && gridNode.GetConnectionInternal((j - 4 + 1) % 4))
						{
							flag = true;
						}
					}
					if (this.GetConnectionInternal((j - 4 + 1) % 4))
					{
						GridNode gridNode2 = nodes[this.nodeInGridIndex + neighbourOffsets[(j - 4 + 1) % 4]];
						if (gridNode2.Walkable && gridNode2.GetConnectionInternal(j - 4))
						{
							flag2 = true;
						}
					}
					Vector3 a2 = (Vector3)(this.position + other.position) * 0.5f;
					Vector3 vector2 = Vector3.Cross(gridGraph.collision.up, (Vector3)(other.position - this.position));
					vector2.Normalize();
					vector2 *= gridGraph.nodeSize * 1.4142f;
					left.Add(a2 - ((!flag2) ? Vector3.zero : vector2));
					right.Add(a2 + ((!flag) ? Vector3.zero : vector2));
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0002284C File Offset: 0x00020A4C
		public override void FloodFill(Stack<GraphNode> stack, uint region)
		{
			GridGraph gridGraph = GridNode.GetGridGraph(base.GraphIndex);
			int[] neighbourOffsets = gridGraph.neighbourOffsets;
			GridNode[] nodes = gridGraph.nodes;
			for (int i = 0; i < 8; i++)
			{
				if (this.GetConnectionInternal(i))
				{
					GridNode gridNode = nodes[this.nodeInGridIndex + neighbourOffsets[i]];
					if (gridNode != null && gridNode.Area != region)
					{
						gridNode.Area = region;
						stack.Push(gridNode);
					}
				}
			}
			if (this.connections != null)
			{
				for (int j = 0; j < this.connections.Length; j++)
				{
					GraphNode graphNode = this.connections[j];
					if (graphNode.Area != region)
					{
						graphNode.Area = region;
						stack.Push(graphNode);
					}
				}
			}
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x00022914 File Offset: 0x00020B14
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

		// Token: 0x0600044D RID: 1101 RVA: 0x000229D0 File Offset: 0x00020BD0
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

		// Token: 0x0600044E RID: 1102 RVA: 0x00022AA0 File Offset: 0x00020CA0
		public override void UpdateRecursiveG(Path path, PathNode pathNode, PathHandler handler)
		{
			GridGraph gridGraph = GridNode.GetGridGraph(base.GraphIndex);
			int[] neighbourOffsets = gridGraph.neighbourOffsets;
			GridNode[] nodes = gridGraph.nodes;
			base.UpdateG(path, pathNode);
			handler.PushNode(pathNode);
			ushort pathID = handler.PathID;
			for (int i = 0; i < 8; i++)
			{
				if (this.GetConnectionInternal(i))
				{
					GridNode gridNode = nodes[this.nodeInGridIndex + neighbourOffsets[i]];
					PathNode pathNode2 = handler.GetPathNode(gridNode);
					if (pathNode2.parent == pathNode && pathNode2.pathID == pathID)
					{
						gridNode.UpdateRecursiveG(path, pathNode2, handler);
					}
				}
			}
			if (this.connections != null)
			{
				for (int j = 0; j < this.connections.Length; j++)
				{
					GraphNode graphNode = this.connections[j];
					PathNode pathNode3 = handler.GetPathNode(graphNode);
					if (pathNode3.parent == pathNode && pathNode3.pathID == pathID)
					{
						graphNode.UpdateRecursiveG(path, pathNode3, handler);
					}
				}
			}
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00022BA0 File Offset: 0x00020DA0
		public override void Open(Path path, PathNode pathNode, PathHandler handler)
		{
			GridGraph gridGraph = GridNode.GetGridGraph(base.GraphIndex);
			int[] neighbourOffsets = gridGraph.neighbourOffsets;
			uint[] neighbourCosts = gridGraph.neighbourCosts;
			GridNode[] nodes = gridGraph.nodes;
			ushort pathID = handler.PathID;
			for (int i = 0; i < 8; i++)
			{
				if (this.GetConnectionInternal(i))
				{
					GridNode gridNode = nodes[this.nodeInGridIndex + neighbourOffsets[i]];
					if (path.CanTraverse(gridNode))
					{
						PathNode pathNode2 = handler.GetPathNode(gridNode);
						if (pathNode2.pathID != pathID)
						{
							pathNode2.parent = pathNode;
							pathNode2.pathID = pathID;
							pathNode2.cost = neighbourCosts[i];
							pathNode2.H = path.CalculateHScore(gridNode);
							gridNode.UpdateG(path, pathNode2);
							handler.PushNode(pathNode2);
						}
						else
						{
							uint num = neighbourCosts[i];
							if (pathNode.G + num + path.GetTraversalCost(gridNode) < pathNode2.G)
							{
								pathNode2.cost = num;
								pathNode2.parent = pathNode;
								gridNode.UpdateRecursiveG(path, pathNode2, handler);
							}
							else if (pathNode2.G + num + path.GetTraversalCost(this) < pathNode.G)
							{
								pathNode.parent = pathNode2;
								pathNode.cost = num;
								this.UpdateRecursiveG(path, pathNode, handler);
							}
						}
					}
				}
			}
			if (this.connections != null)
			{
				for (int j = 0; j < this.connections.Length; j++)
				{
					GraphNode graphNode = this.connections[j];
					if (path.CanTraverse(graphNode))
					{
						PathNode pathNode3 = handler.GetPathNode(graphNode);
						if (pathNode3.pathID != pathID)
						{
							pathNode3.parent = pathNode;
							pathNode3.pathID = pathID;
							pathNode3.cost = this.connectionCosts[j];
							pathNode3.H = path.CalculateHScore(graphNode);
							graphNode.UpdateG(path, pathNode3);
							handler.PushNode(pathNode3);
						}
						else
						{
							uint num2 = this.connectionCosts[j];
							if (pathNode.G + num2 + path.GetTraversalCost(graphNode) < pathNode3.G)
							{
								pathNode3.cost = num2;
								pathNode3.parent = pathNode;
								graphNode.UpdateRecursiveG(path, pathNode3, handler);
							}
							else if (pathNode3.G + num2 + path.GetTraversalCost(this) < pathNode.G && graphNode.ContainsConnection(this))
							{
								pathNode.parent = pathNode3;
								pathNode.cost = num2;
								this.UpdateRecursiveG(path, pathNode, handler);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x00022E20 File Offset: 0x00021020
		public override void SerializeNode(GraphSerializationContext ctx)
		{
			base.SerializeNode(ctx);
			ctx.writer.Write(this.position.x);
			ctx.writer.Write(this.position.y);
			ctx.writer.Write(this.position.z);
			ctx.writer.Write(this.gridFlags);
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x00022E88 File Offset: 0x00021088
		public override void DeserializeNode(GraphSerializationContext ctx)
		{
			base.DeserializeNode(ctx);
			this.position = new Int3(ctx.reader.ReadInt32(), ctx.reader.ReadInt32(), ctx.reader.ReadInt32());
			this.gridFlags = ctx.reader.ReadUInt16();
		}

		// Token: 0x0400032F RID: 815
		private const int GridFlagsConnectionOffset = 0;

		// Token: 0x04000330 RID: 816
		private const int GridFlagsConnectionBit0 = 1;

		// Token: 0x04000331 RID: 817
		private const int GridFlagsConnectionMask = 255;

		// Token: 0x04000332 RID: 818
		private const int GridFlagsWalkableErosionOffset = 8;

		// Token: 0x04000333 RID: 819
		private const int GridFlagsWalkableErosionMask = 256;

		// Token: 0x04000334 RID: 820
		private const int GridFlagsWalkableTmpOffset = 9;

		// Token: 0x04000335 RID: 821
		private const int GridFlagsWalkableTmpMask = 512;

		// Token: 0x04000336 RID: 822
		private const int GridFlagsEdgeNodeOffset = 10;

		// Token: 0x04000337 RID: 823
		private const int GridFlagsEdgeNodeMask = 1024;

		// Token: 0x04000338 RID: 824
		private static GridGraph[] _gridGraphs = new GridGraph[0];

		// Token: 0x04000339 RID: 825
		public GraphNode[] connections;

		// Token: 0x0400033A RID: 826
		public uint[] connectionCosts;

		// Token: 0x0400033B RID: 827
		protected int nodeInGridIndex;

		// Token: 0x0400033C RID: 828
		protected ushort gridFlags;
	}
}
