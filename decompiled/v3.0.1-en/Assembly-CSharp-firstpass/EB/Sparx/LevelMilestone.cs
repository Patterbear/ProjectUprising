using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000550 RID: 1360
	public class LevelMilestone
	{
		// Token: 0x06002424 RID: 9252 RVA: 0x00094FC8 File Offset: 0x000931C8
		public LevelMilestone(Hashtable data = null)
		{
			if (data != null)
			{
				this.tag = Dot.String("tag", data, string.Empty);
				this.category = Dot.String("category", data, string.Empty);
				this.level = Dot.Integer("level_num", data, 0);
				Hashtable hashtable = Dot.Object("redeemer", data, null);
				if (hashtable != null)
				{
					this.redeemer = new RedeemerItem(hashtable);
				}
			}
		}

		// Token: 0x040016AB RID: 5803
		public string tag;

		// Token: 0x040016AC RID: 5804
		public string category;

		// Token: 0x040016AD RID: 5805
		public int level;

		// Token: 0x040016AE RID: 5806
		public RedeemerItem redeemer;
	}
}
