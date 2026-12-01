using System;
using System.Collections.Generic;
using Pathfinding.Serialization;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200002E RID: 46
	public abstract class GraphNode
	{
		// Token: 0x060001FA RID: 506 RVA: 0x00010FCC File Offset: 0x0000F1CC
		public GraphNode(AstarPath astar)
		{
			if (astar != null)
			{
				this.nodeIndex = astar.GetNewNodeIndex();
				astar.InitializeNode(this);
				return;
			}
			throw new Exception("No active AstarPath object to bind to");
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060001FB RID: 507 RVA: 0x00011010 File Offset: 0x0000F210
		[Obsolete("This attribute is deprecated. Please use .position (not a capital P)")]
		public Int3 Position
		{
			get
			{
				return this.position;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060001FC RID: 508 RVA: 0x00011018 File Offset: 0x0000F218
		// (set) Token: 0x060001FD RID: 509 RVA: 0x00011020 File Offset: 0x0000F220
		[Obsolete("This attribute is deprecated. Please use .Walkable (with a capital W)")]
		public bool walkable
		{
			get
			{
				return this.Walkable;
			}
			set
			{
				this.Walkable = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060001FE RID: 510 RVA: 0x0001102C File Offset: 0x0000F22C
		// (set) Token: 0x060001FF RID: 511 RVA: 0x00011034 File Offset: 0x0000F234
		[Obsolete("This attribute is deprecated. Please use .Tag (with a capital T)")]
		public uint tags
		{
			get
			{
				return this.Tag;
			}
			set
			{
				this.Tag = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000200 RID: 512 RVA: 0x00011040 File Offset: 0x0000F240
		// (set) Token: 0x06000201 RID: 513 RVA: 0x00011048 File Offset: 0x0000F248
		[Obsolete("This attribute is deprecated. Please use .GraphIndex (with a capital G)")]
		public uint graphIndex
		{
			get
			{
				return this.GraphIndex;
			}
			set
			{
				this.GraphIndex = value;
			}
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00011054 File Offset: 0x0000F254
		public void Destroy()
		{
			if (this.nodeIndex == -1)
			{
				return;
			}
			this.ClearConnections(true);
			if (AstarPath.active != null)
			{
				AstarPath.active.DestroyNode(this);
			}
			this.nodeIndex = -1;
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000203 RID: 515 RVA: 0x00011098 File Offset: 0x0000F298
		public bool Destroyed
		{
			get
			{
				return this.nodeIndex == -1;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000204 RID: 516 RVA: 0x000110A4 File Offset: 0x0000F2A4
		public int NodeIndex
		{
			get
			{
				return this.nodeIndex;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000205 RID: 517 RVA: 0x000110AC File Offset: 0x0000F2AC
		// (set) Token: 0x06000206 RID: 518 RVA: 0x000110B4 File Offset: 0x0000F2B4
		public uint Flags
		{
			get
			{
				return this.flags;
			}
			set
			{
				this.flags = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000207 RID: 519 RVA: 0x000110C0 File Offset: 0x0000F2C0
		// (set) Token: 0x06000208 RID: 520 RVA: 0x000110C8 File Offset: 0x0000F2C8
		public uint Penalty
		{
			get
			{
				return this.penalty;
			}
			set
			{
				if (value > 1048575U)
				{
					Debug.LogWarning("Very high penalty applied. Are you sure negative values haven't underflowed?\nPenalty values this high could with long paths cause overflows and in some cases infinity loops because of that.\nPenalty value applied: " + value);
				}
				this.penalty = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000209 RID: 521 RVA: 0x000110F4 File Offset: 0x0000F2F4
		// (set) Token: 0x0600020A RID: 522 RVA: 0x00011104 File Offset: 0x0000F304
		public bool Walkable
		{
			get
			{
				return (this.flags & 1U) != 0U;
			}
			set
			{
				this.flags = ((this.flags & 4294967294U) | ((!value) ? 0U : 1U));
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600020B RID: 523 RVA: 0x00011124 File Offset: 0x0000F324
		// (set) Token: 0x0600020C RID: 524 RVA: 0x00011134 File Offset: 0x0000F334
		public uint Area
		{
			get
			{
				return (this.flags & 131070U) >> 1;
			}
			set
			{
				this.flags = ((this.flags & 4294836225U) | value << 1);
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600020D RID: 525 RVA: 0x0001114C File Offset: 0x0000F34C
		// (set) Token: 0x0600020E RID: 526 RVA: 0x00011160 File Offset: 0x0000F360
		public uint GraphIndex
		{
			get
			{
				return (this.flags & 393216U) >> 17;
			}
			set
			{
				this.flags = ((this.flags & 4294574079U) | value << 17);
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600020F RID: 527 RVA: 0x0001117C File Offset: 0x0000F37C
		// (set) Token: 0x06000210 RID: 528 RVA: 0x00011190 File Offset: 0x0000F390
		public uint Tag
		{
			get
			{
				return (this.flags & 16252928U) >> 19;
			}
			set
			{
				this.flags = ((this.flags & 4278714367U) | value << 19);
			}
		}

		// Token: 0x06000211 RID: 529 RVA: 0x000111AC File Offset: 0x0000F3AC
		public void UpdateG(Path path, PathNode pathNode)
		{
			pathNode.G = pathNode.parent.G + pathNode.cost + path.GetTraversalCost(this);
		}

		// Token: 0x06000212 RID: 530 RVA: 0x000111DC File Offset: 0x0000F3DC
		public virtual void UpdateRecursiveG(Path path, PathNode pathNode, PathHandler handler)
		{
			this.UpdateG(path, pathNode);
			handler.PushNode(pathNode);
			this.GetConnections(delegate(GraphNode other)
			{
				PathNode pathNode2 = handler.GetPathNode(other);
				if (pathNode2.parent == pathNode && pathNode2.pathID == handler.PathID)
				{
					other.UpdateRecursiveG(path, pathNode2, handler);
				}
			});
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0001123C File Offset: 0x0000F43C
		public virtual void FloodFill(Stack<GraphNode> stack, uint region)
		{
			this.GetConnections(delegate(GraphNode other)
			{
				if (other.Area != region)
				{
					other.Area = region;
					stack.Push(other);
				}
			});
		}

		// Token: 0x06000214 RID: 532
		public abstract void GetConnections(GraphNodeDelegate del);

		// Token: 0x06000215 RID: 533
		public abstract void AddConnection(GraphNode node, uint cost);

		// Token: 0x06000216 RID: 534
		public abstract void RemoveConnection(GraphNode node);

		// Token: 0x06000217 RID: 535
		public abstract void ClearConnections(bool alsoReverse);

		// Token: 0x06000218 RID: 536 RVA: 0x00011270 File Offset: 0x0000F470
		public virtual bool ContainsConnection(GraphNode node)
		{
			bool contains = false;
			this.GetConnections(delegate(GraphNode n)
			{
				if (n == node)
				{
					contains = true;
				}
			});
			return contains;
		}

		// Token: 0x06000219 RID: 537 RVA: 0x000112AC File Offset: 0x0000F4AC
		public virtual void RecalculateConnectionCosts()
		{
		}

		// Token: 0x0600021A RID: 538 RVA: 0x000112B0 File Offset: 0x0000F4B0
		public virtual bool GetPortal(GraphNode other, List<Vector3> left, List<Vector3> right, bool backwards)
		{
			return false;
		}

		// Token: 0x0600021B RID: 539
		public abstract void Open(Path path, PathNode pathNode, PathHandler handler);

		// Token: 0x0600021C RID: 540 RVA: 0x000112B4 File Offset: 0x0000F4B4
		public virtual void SerializeNode(GraphSerializationContext ctx)
		{
			ctx.writer.Write(this.Penalty);
			ctx.writer.Write(this.Flags);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x000112E4 File Offset: 0x0000F4E4
		public virtual void DeserializeNode(GraphSerializationContext ctx)
		{
			this.Penalty = ctx.reader.ReadUInt32();
			this.Flags = ctx.reader.ReadUInt32();
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00011314 File Offset: 0x0000F514
		public virtual void SerializeReferences(GraphSerializationContext ctx)
		{
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00011318 File Offset: 0x0000F518
		public virtual void DeserializeReferences(GraphSerializationContext ctx)
		{
		}

		// Token: 0x04000173 RID: 371
		private const int FlagsWalkableOffset = 0;

		// Token: 0x04000174 RID: 372
		private const uint FlagsWalkableMask = 1U;

		// Token: 0x04000175 RID: 373
		private const int FlagsAreaOffset = 1;

		// Token: 0x04000176 RID: 374
		private const uint FlagsAreaMask = 131070U;

		// Token: 0x04000177 RID: 375
		private const int FlagsGraphOffset = 17;

		// Token: 0x04000178 RID: 376
		private const uint FlagsGraphMask = 393216U;

		// Token: 0x04000179 RID: 377
		public const uint MaxRegionCount = 65535U;

		// Token: 0x0400017A RID: 378
		public const uint MaxGraphCount = 3U;

		// Token: 0x0400017B RID: 379
		private const int FlagsTagOffset = 19;

		// Token: 0x0400017C RID: 380
		private const uint FlagsTagMask = 16252928U;

		// Token: 0x0400017D RID: 381
		private int nodeIndex;

		// Token: 0x0400017E RID: 382
		protected uint flags;

		// Token: 0x0400017F RID: 383
		private uint penalty;

		// Token: 0x04000180 RID: 384
		public Int3 position;
	}
}
