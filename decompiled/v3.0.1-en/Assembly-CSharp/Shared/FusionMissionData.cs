using System;
using System.Collections;

namespace Shared
{
	// Token: 0x0200049E RID: 1182
	public class FusionMissionData
	{
		// Token: 0x060026A8 RID: 9896 RVA: 0x000E7490 File Offset: 0x000E5690
		public FusionMissionData()
		{
			this.weakness = -1;
			this.faction = -1;
			this.backgroundWeaknesses = new ArrayList();
			this.genderWeaknesses = new ArrayList();
			this.typeWeaknesses = new ArrayList();
			this.elementWeaknesses = new ArrayList();
		}

		// Token: 0x04003115 RID: 12565
		public double power;

		// Token: 0x04003116 RID: 12566
		public int faction;

		// Token: 0x04003117 RID: 12567
		public int weakness;

		// Token: 0x04003118 RID: 12568
		public ArrayList backgroundWeaknesses;

		// Token: 0x04003119 RID: 12569
		public ArrayList genderWeaknesses;

		// Token: 0x0400311A RID: 12570
		public ArrayList typeWeaknesses;

		// Token: 0x0400311B RID: 12571
		public ArrayList elementWeaknesses;
	}
}
