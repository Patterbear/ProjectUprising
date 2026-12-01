using System;
using System.Collections.Generic;
using Pathfinding.Serialization;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000067 RID: 103
	public class LevelGridNode : GraphNode
	{
		// Token: 0x060003EE RID: 1006 RVA: 0x0001FD20 File Offset: 0x0001DF20
		public LevelGridNode(AstarPath astar) : base(astar)
		{
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0001FD3C File Offset: 0x0001DF3C
		public static LayerGridGraph GetGridGraph(uint graphIndex)
		{
			return LevelGridNode._gridGraphs[(int)graphIndex];
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0001FD48 File Offset: 0x0001DF48
		public static void SetGridGraph(int graphIndex, LayerGridGraph graph)
		{
			if (LevelGridNode._gridGraphs.Length <= graphIndex)
			{
				LayerGridGraph[] array = new LayerGridGraph[graphIndex + 1];
				for (int i = 0; i < LevelGridNode._gridGraphs.Length; i++)
				{
					array[i] = LevelGridNode._gridGraphs[i];
				}
				LevelGridNode._gridGraphs = array;
			}
			LevelGridNode._gridGraphs[graphIndex] = graph;
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0001FD9C File Offset: 0x0001DF9C
		public void ResetAllGridConnections()
		{
			this.gridConnections = uint.MaxValue;
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x0001FDA8 File Offset: 0x0001DFA8
		// (set) Token: 0x060003F4 RID: 1012 RVA: 0x0001FDBC File Offset: 0x0001DFBC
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

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x0001FDE4 File Offset: 0x0001DFE4
		// (set) Token: 0x060003F6 RID: 1014 RVA: 0x0001FDF8 File Offset: 0x0001DFF8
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

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x0001FE20 File Offset: 0x0001E020
		// (set) Token: 0x060003F8 RID: 1016 RVA: 0x0001FE28 File Offset: 0x0001E028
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

		// Token: 0x060003F9 RID: 1017 RVA: 0x0001FE34 File Offset: 0x0001E034
		public bool HasAnyGridConnections()
		{
			return this.gridConnections != uint.MaxValue;
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0001FE44 File Offset: 0x0001E044
		public void SetPosition(Int3 position)
		{
			this.position = position;
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0001FE50 File Offset: 0x0001E050
		public override void ClearConnections(bool alsoReverse)
		{
			if (alsoReverse)
			{
				LayerGridGraph gridGraph = LevelGridNode.GetGridGraph(base.GraphIndex);
				int[] neighbourOffsets = gridGraph.neighbourOffsets;
				LevelGridNode[] nodes = gridGraph.nodes;
				for (int i = 0; i < 4; i++)
				{
					int connectionValue = this.GetConnectionValue(i);
					if (connectionValue != 255)
					{
						LevelGridNode levelGridNode = nodes[this.NodeInGridIndex + neighbourOffsets[i] + gridGraph.width * gridGraph.depth * connectionValue];
						if (levelGridNode != null)
						{
							levelGridNode.SetConnectionValue((i >= 4) ? 7 : ((i + 2) % 4), 255);
						}
					}
				}
			}
			this.ResetAllGridConnections();
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0001FEF0 File Offset: 0x0001E0F0
		public override void GetConnections(GraphNodeDelegate del)
		{
			int num = this.NodeInGridIndex;
			LayerGridGraph gridGraph = LevelGridNode.GetGridGraph(base.GraphIndex);
			int[] neighbourOffsets = gridGraph.neighbourOffsets;
			LevelGridNode[] nodes = gridGraph.nodes;
			for (int i = 0; i < 4; i++)
			{
				int connectionValue = this.GetConnectionValue(i);
				if (connectionValue != 255)
				{
					LevelGridNode levelGridNode = nodes[num + neighbourOffsets[i] + gridGraph.width * gridGraph.depth * connectionValue];
					if (levelGridNode != null)
					{
						del(levelGridNode);
					}
				}
			}
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0001FF74 File Offset: 0x0001E174
		public override void FloodFill(Stack<GraphNode> stack, uint region)
		{
			int num = this.NodeInGridIndex;
			LayerGridGraph gridGraph = LevelGridNode.GetGridGraph(base.GraphIndex);
			int[] neighbourOffsets = gridGraph.neighbourOffsets;
			LevelGridNode[] nodes = gridGraph.nodes;
			for (int i = 0; i < 4; i++)
			{
				int connectionValue = this.GetConnectionValue(i);
				if (connectionValue != 255)
				{
					LevelGridNode levelGridNode = nodes[num + neighbourOffsets[i] + gridGraph.width * gridGraph.depth * connectionValue];
					if (levelGridNode != null && levelGridNode.Area != region)
					{
						levelGridNode.Area = region;
						stack.Push(levelGridNode);
					}
				}
			}
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00020010 File Offset: 0x0001E210
		public override void AddConnection(GraphNode node, uint cost)
		{
			throw new NotImplementedException("Layered Grid Nodes do not have support for adding manual connections");
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0002001C File Offset: 0x0001E21C
		public override void RemoveConnection(GraphNode node)
		{
			throw new NotImplementedException("Layered Grid Nodes do not have support for adding manual connections");
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00020028 File Offset: 0x0001E228
		public bool GetConnection(int i)
		{
			return (this.gridConnections >> i * 8 & 255U) != 255U;
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00020048 File Offset: 0x0001E248
		public void SetConnectionValue(int dir, int value)
		{
			this.gridConnections = ((this.gridConnections & ~(255U << dir * 8)) | (uint)((uint)value << dir * 8));
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00020070 File Offset: 0x0001E270
		public int GetConnectionValue(int dir)
		{
			return (int)(this.gridConnections >> dir * 8 & 255U);
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00020088 File Offset: 0x0001E288
		public override bool GetPortal(GraphNode other, List<Vector3> left, List<Vector3> right, bool backwards)
		{
			if (backwards)
			{
				return true;
			}
			LayerGridGraph gridGraph = LevelGridNode.GetGridGraph(base.GraphIndex);
			int[] neighbourOffsets = gridGraph.neighbourOffsets;
			LevelGridNode[] nodes = gridGraph.nodes;
			int num = this.NodeInGridIndex;
			for (int i = 0; i < 4; i++)
			{
				int connectionValue = this.GetConnectionValue(i);
				if (connectionValue != 255 && other == nodes[num + neighbourOffsets[i] + gridGraph.width * gridGraph.depth * connectionValue])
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
			return false;
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00020194 File Offset: 0x0001E394
		public override void UpdateRecursiveG(Path path, PathNode pathNode, PathHandler handler)
		{
			handler.PushNode(pathNode);
			base.UpdateG(path, pathNode);
			LayerGridGraph gridGraph = LevelGridNode.GetGridGraph(base.GraphIndex);
			int[] neighbourOffsets = gridGraph.neighbourOffsets;
			LevelGridNode[] nodes = gridGraph.nodes;
			int num = this.NodeInGridIndex;
			for (int i = 0; i < 4; i++)
			{
				int connectionValue = this.GetConnectionValue(i);
				if (connectionValue != 255)
				{
					LevelGridNode levelGridNode = nodes[num + neighbourOffsets[i] + gridGraph.width * gridGraph.depth * connectionValue];
					PathNode pathNode2 = handler.GetPathNode(levelGridNode);
					if (pathNode2 != null && pathNode2.parent == pathNode && pathNode2.pathID == handler.PathID)
					{
						levelGridNode.UpdateRecursiveG(path, pathNode2, handler);
					}
				}
			}
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00020254 File Offset: 0x0001E454
		public override void Open(Path path, PathNode pathNode, PathHandler handler)
		{
			LayerGridGraph gridGraph = LevelGridNode.GetGridGraph(base.GraphIndex);
			int[] neighbourOffsets = gridGraph.neighbourOffsets;
			uint[] neighbourCosts = gridGraph.neighbourCosts;
			LevelGridNode[] nodes = gridGraph.nodes;
			int num = this.NodeInGridIndex;
			for (int i = 0; i < 4; i++)
			{
				int connectionValue = this.GetConnectionValue(i);
				if (connectionValue != 255)
				{
					GraphNode graphNode = nodes[num + neighbourOffsets[i] + gridGraph.width * gridGraph.depth * connectionValue];
					if (path.CanTraverse(graphNode))
					{
						PathNode pathNode2 = handler.GetPathNode(graphNode);
						if (pathNode2.pathID != handler.PathID)
						{
							pathNode2.parent = pathNode;
							pathNode2.pathID = handler.PathID;
							pathNode2.cost = neighbourCosts[i];
							pathNode2.H = path.CalculateHScore(graphNode);
							graphNode.UpdateG(path, pathNode2);
							handler.PushNode(pathNode2);
						}
						else
						{
							uint num2 = neighbourCosts[i];
							if (pathNode.G + num2 + path.GetTraversalCost(graphNode) < pathNode2.G)
							{
								pathNode2.cost = num2;
								pathNode2.parent = pathNode;
								graphNode.UpdateRecursiveG(path, pathNode2, handler);
							}
							else if (pathNode2.G + num2 + path.GetTraversalCost(this) < pathNode.G)
							{
								pathNode.parent = pathNode2;
								pathNode.cost = num2;
								this.UpdateRecursiveG(path, pathNode, handler);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x000203C4 File Offset: 0x0001E5C4
		public override void SerializeNode(GraphSerializationContext ctx)
		{
			base.SerializeNode(ctx);
			ctx.writer.Write(this.position.x);
			ctx.writer.Write(this.position.y);
			ctx.writer.Write(this.position.z);
			ctx.writer.Write(this.gridFlags);
			ctx.writer.Write(this.gridConnections);
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0002043C File Offset: 0x0001E63C
		public override void DeserializeNode(GraphSerializationContext ctx)
		{
			base.DeserializeNode(ctx);
			this.position = new Int3(ctx.reader.ReadInt32(), ctx.reader.ReadInt32(), ctx.reader.ReadInt32());
			this.gridFlags = ctx.reader.ReadUInt16();
			this.gridConnections = ctx.reader.ReadUInt32();
		}

		// Token: 0x04000316 RID: 790
		private const int GridFlagsWalkableErosionOffset = 8;

		// Token: 0x04000317 RID: 791
		private const int GridFlagsWalkableErosionMask = 256;

		// Token: 0x04000318 RID: 792
		private const int GridFlagsWalkableTmpOffset = 9;

		// Token: 0x04000319 RID: 793
		private const int GridFlagsWalkableTmpMask = 512;

		// Token: 0x0400031A RID: 794
		public const int NoConnection = 255;

		// Token: 0x0400031B RID: 795
		public const int ConnectionMask = 255;

		// Token: 0x0400031C RID: 796
		private const int ConnectionStride = 8;

		// Token: 0x0400031D RID: 797
		public const int MaxLayerCount = 255;

		// Token: 0x0400031E RID: 798
		private static LayerGridGraph[] _gridGraphs = new LayerGridGraph[0];

		// Token: 0x0400031F RID: 799
		protected ushort gridFlags;

		// Token: 0x04000320 RID: 800
		protected int nodeInGridIndex;

		// Token: 0x04000321 RID: 801
		protected uint gridConnections;

		// Token: 0x04000322 RID: 802
		protected static LayerGridGraph[] gridGraphs;
	}
}
