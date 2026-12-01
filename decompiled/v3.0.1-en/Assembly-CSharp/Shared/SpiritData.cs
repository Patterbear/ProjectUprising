using System;
using System.Collections;

namespace Shared
{
	// Token: 0x020004A1 RID: 1185
	public class SpiritData
	{
		// Token: 0x060026AB RID: 9899 RVA: 0x000E7558 File Offset: 0x000E5758
		public SpiritData()
		{
			this.statModifiers = new ArrayList();
		}

		// Token: 0x04003127 RID: 12583
		public int maxLevel;

		// Token: 0x04003128 RID: 12584
		public int tier;

		// Token: 0x04003129 RID: 12585
		public int level;

		// Token: 0x0400312A RID: 12586
		public int rarity;

		// Token: 0x0400312B RID: 12587
		public int element;

		// Token: 0x0400312C RID: 12588
		public int spiritType;

		// Token: 0x0400312D RID: 12589
		public int gender;

		// Token: 0x0400312E RID: 12590
		public int background;

		// Token: 0x0400312F RID: 12591
		public int xp;

		// Token: 0x04003130 RID: 12592
		public bool leadBySpiritType;

		// Token: 0x04003131 RID: 12593
		public bool leadByBackground;

		// Token: 0x04003132 RID: 12594
		public ArrayList statModifiers;
	}
}
