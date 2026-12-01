using System;

namespace Pathfinding
{
	// Token: 0x020000B6 RID: 182
	public class EndingConditionDistance : PathEndingCondition
	{
		// Token: 0x060006CA RID: 1738 RVA: 0x000406E8 File Offset: 0x0003E8E8
		public EndingConditionDistance(Path p, int maxGScore) : base(p)
		{
			this.maxGScore = maxGScore;
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00040700 File Offset: 0x0003E900
		public override bool TargetFound(PathNode node)
		{
			return (ulong)node.G >= (ulong)((long)this.maxGScore);
		}

		// Token: 0x04000547 RID: 1351
		public int maxGScore = 100;
	}
}
