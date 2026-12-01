using System;

namespace Pathfinding
{
	// Token: 0x02000073 RID: 115
	public class QuadtreeNodeHolder
	{
		// Token: 0x060004B0 RID: 1200 RVA: 0x000268F4 File Offset: 0x00024AF4
		public void GetNodes(GraphNodeDelegateCancelable del)
		{
			if (this.node != null)
			{
				del(this.node);
				return;
			}
			this.c0.GetNodes(del);
			this.c1.GetNodes(del);
			this.c2.GetNodes(del);
			this.c3.GetNodes(del);
		}

		// Token: 0x04000366 RID: 870
		public QuadtreeNode node;

		// Token: 0x04000367 RID: 871
		public QuadtreeNodeHolder c0;

		// Token: 0x04000368 RID: 872
		public QuadtreeNodeHolder c1;

		// Token: 0x04000369 RID: 873
		public QuadtreeNodeHolder c2;

		// Token: 0x0400036A RID: 874
		public QuadtreeNodeHolder c3;
	}
}
