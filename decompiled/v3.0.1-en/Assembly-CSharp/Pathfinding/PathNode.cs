using System;

namespace Pathfinding
{
	// Token: 0x02000031 RID: 49
	public class PathNode
	{
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000256 RID: 598 RVA: 0x0001242C File Offset: 0x0001062C
		// (set) Token: 0x06000257 RID: 599 RVA: 0x0001243C File Offset: 0x0001063C
		public uint cost
		{
			get
			{
				return this.flags & 268435455U;
			}
			set
			{
				this.flags = ((this.flags & 4026531840U) | value);
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000258 RID: 600 RVA: 0x00012454 File Offset: 0x00010654
		// (set) Token: 0x06000259 RID: 601 RVA: 0x00012468 File Offset: 0x00010668
		public bool flag1
		{
			get
			{
				return (this.flags & 268435456U) != 0U;
			}
			set
			{
				this.flags = ((this.flags & 4026531839U) | ((!value) ? 0U : 268435456U));
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600025A RID: 602 RVA: 0x0001249C File Offset: 0x0001069C
		// (set) Token: 0x0600025B RID: 603 RVA: 0x000124B0 File Offset: 0x000106B0
		public bool flag2
		{
			get
			{
				return (this.flags & 536870912U) != 0U;
			}
			set
			{
				this.flags = ((this.flags & 3758096383U) | ((!value) ? 0U : 536870912U));
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600025C RID: 604 RVA: 0x000124E4 File Offset: 0x000106E4
		// (set) Token: 0x0600025D RID: 605 RVA: 0x000124EC File Offset: 0x000106EC
		public uint G
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600025E RID: 606 RVA: 0x000124F8 File Offset: 0x000106F8
		// (set) Token: 0x0600025F RID: 607 RVA: 0x00012500 File Offset: 0x00010700
		public uint H
		{
			get
			{
				return this.h;
			}
			set
			{
				this.h = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000260 RID: 608 RVA: 0x0001250C File Offset: 0x0001070C
		public uint F
		{
			get
			{
				return this.g + this.h;
			}
		}

		// Token: 0x040001A4 RID: 420
		private const uint CostMask = 268435455U;

		// Token: 0x040001A5 RID: 421
		private const int Flag1Offset = 28;

		// Token: 0x040001A6 RID: 422
		private const uint Flag1Mask = 268435456U;

		// Token: 0x040001A7 RID: 423
		private const int Flag2Offset = 29;

		// Token: 0x040001A8 RID: 424
		private const uint Flag2Mask = 536870912U;

		// Token: 0x040001A9 RID: 425
		public GraphNode node;

		// Token: 0x040001AA RID: 426
		public PathNode parent;

		// Token: 0x040001AB RID: 427
		public ushort pathID;

		// Token: 0x040001AC RID: 428
		private uint flags;

		// Token: 0x040001AD RID: 429
		private uint g;

		// Token: 0x040001AE RID: 430
		private uint h;
	}
}
