using System;

namespace Pathfinding
{
	// Token: 0x0200004A RID: 74
	public class NNConstraint
	{
		// Token: 0x0600034B RID: 843 RVA: 0x0001891C File Offset: 0x00016B1C
		public virtual bool SuitableGraph(int graphIndex, NavGraph graph)
		{
			return (this.graphMask >> graphIndex & 1) != 0;
		}

		// Token: 0x0600034C RID: 844 RVA: 0x00018934 File Offset: 0x00016B34
		public virtual bool Suitable(GraphNode node)
		{
			return (!this.constrainWalkability || node.Walkable == this.walkable) && (!this.constrainArea || this.area < 0 || (ulong)node.Area == (ulong)((long)this.area)) && (!this.constrainTags || (this.tags >> (int)node.Tag & 1) != 0);
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600034D RID: 845 RVA: 0x000189B0 File Offset: 0x00016BB0
		public static NNConstraint Default
		{
			get
			{
				return new NNConstraint();
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600034E RID: 846 RVA: 0x000189B8 File Offset: 0x00016BB8
		public static NNConstraint None
		{
			get
			{
				return new NNConstraint
				{
					constrainWalkability = false,
					constrainArea = false,
					constrainTags = false,
					constrainDistance = false,
					graphMask = -1
				};
			}
		}

		// Token: 0x04000257 RID: 599
		public int graphMask = -1;

		// Token: 0x04000258 RID: 600
		public bool constrainArea;

		// Token: 0x04000259 RID: 601
		public int area = -1;

		// Token: 0x0400025A RID: 602
		public bool constrainWalkability = true;

		// Token: 0x0400025B RID: 603
		public bool walkable = true;

		// Token: 0x0400025C RID: 604
		public bool distanceXZ;

		// Token: 0x0400025D RID: 605
		public bool constrainTags = true;

		// Token: 0x0400025E RID: 606
		public int tags = -1;

		// Token: 0x0400025F RID: 607
		public bool constrainDistance = true;
	}
}
