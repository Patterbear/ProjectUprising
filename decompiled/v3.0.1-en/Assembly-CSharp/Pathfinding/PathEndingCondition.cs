using System;

namespace Pathfinding
{
	// Token: 0x020000BE RID: 190
	public class PathEndingCondition
	{
		// Token: 0x06000702 RID: 1794 RVA: 0x000426D8 File Offset: 0x000408D8
		protected PathEndingCondition()
		{
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x000426E0 File Offset: 0x000408E0
		public PathEndingCondition(Path p)
		{
			if (p == null)
			{
				throw new ArgumentNullException("Please supply a non-null path");
			}
			this.p = p;
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x00042700 File Offset: 0x00040900
		public virtual bool TargetFound(PathNode node)
		{
			return true;
		}

		// Token: 0x0400056D RID: 1389
		protected Path p;
	}
}
