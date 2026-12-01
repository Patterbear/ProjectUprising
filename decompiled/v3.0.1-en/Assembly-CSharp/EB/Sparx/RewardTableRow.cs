using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200088D RID: 2189
	public class RewardTableRow
	{
		// Token: 0x0600408A RID: 16522 RVA: 0x00156BE4 File Offset: 0x00154DE4
		public RewardTableRow(Hashtable data)
		{
			Hashtable hashtable = Dot.Object("conditions", data, null);
			if (hashtable != null)
			{
				this.Conditions = new ConditionSet(hashtable);
			}
			ArrayList arrayList = Dot.Array("rewards", data, null);
			if (arrayList != null)
			{
				for (int i = 0; i < arrayList.Count; i++)
				{
					RedeemerItem item = new RedeemerItem((Hashtable)arrayList[i]);
					this.Rewards.Add(item);
				}
			}
		}

		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x0600408B RID: 16523 RVA: 0x00156C6C File Offset: 0x00154E6C
		// (set) Token: 0x0600408C RID: 16524 RVA: 0x00156C74 File Offset: 0x00154E74
		public ConditionSet Conditions { get; private set; }

		// Token: 0x0400482A RID: 18474
		public List<RedeemerItem> Rewards = new List<RedeemerItem>();
	}
}
