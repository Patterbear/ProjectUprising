using System;

namespace Pathfinding
{
	// Token: 0x020000BF RID: 191
	public class ABPathEndingCondition : PathEndingCondition
	{
		// Token: 0x06000705 RID: 1797 RVA: 0x00042704 File Offset: 0x00040904
		public ABPathEndingCondition(ABPath p)
		{
			if (p == null)
			{
				throw new ArgumentNullException("Please supply a non-null path");
			}
			this.abPath = p;
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00042724 File Offset: 0x00040924
		public override bool TargetFound(PathNode node)
		{
			return node.node == this.abPath.endNode;
		}

		// Token: 0x0400056E RID: 1390
		protected ABPath abPath;
	}
}
