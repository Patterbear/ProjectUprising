using System;

namespace Pathfinding
{
	// Token: 0x0200004B RID: 75
	public class PathNNConstraint : NNConstraint
	{
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000350 RID: 848 RVA: 0x000189F8 File Offset: 0x00016BF8
		public new static PathNNConstraint Default
		{
			get
			{
				return new PathNNConstraint
				{
					constrainArea = true
				};
			}
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00018A14 File Offset: 0x00016C14
		public virtual void SetStart(GraphNode node)
		{
			if (node != null)
			{
				this.area = (int)node.Area;
			}
			else
			{
				this.constrainArea = false;
			}
		}
	}
}
