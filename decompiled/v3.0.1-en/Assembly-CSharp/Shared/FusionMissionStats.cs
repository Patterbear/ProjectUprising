using System;

namespace Shared
{
	// Token: 0x020004A0 RID: 1184
	public class FusionMissionStats
	{
		// Token: 0x060026AA RID: 9898 RVA: 0x000E74F4 File Offset: 0x000E56F4
		public FusionMissionStats()
		{
			this.numberOfTeamBonuses = 0;
			this.numberOfBonusesFromSecondaryStat = 0;
			this.numberOfElementalBonusesAssigned = 0;
			this.numberOfBackgroundBonusesAssigned = 0;
			this.numberOfGenderBonusesAssigned = 0;
			this.numberOfTypeBonusesAssigned = 0;
			this.number_of_spirits_assigned = 0;
			this.avg_level = 0.0;
			this.avg_xp = 0.0;
		}

		// Token: 0x0400311E RID: 12574
		public double avg_xp;

		// Token: 0x0400311F RID: 12575
		public double avg_level;

		// Token: 0x04003120 RID: 12576
		public int number_of_spirits_assigned;

		// Token: 0x04003121 RID: 12577
		public int numberOfTypeBonusesAssigned;

		// Token: 0x04003122 RID: 12578
		public int numberOfGenderBonusesAssigned;

		// Token: 0x04003123 RID: 12579
		public int numberOfBackgroundBonusesAssigned;

		// Token: 0x04003124 RID: 12580
		public int numberOfElementalBonusesAssigned;

		// Token: 0x04003125 RID: 12581
		public int numberOfBonusesFromSecondaryStat;

		// Token: 0x04003126 RID: 12582
		public int numberOfTeamBonuses;
	}
}
