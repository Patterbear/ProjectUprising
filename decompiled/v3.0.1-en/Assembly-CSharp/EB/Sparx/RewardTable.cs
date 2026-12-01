using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200088C RID: 2188
	public class RewardTable
	{
		// Token: 0x06004086 RID: 16518 RVA: 0x00156AA4 File Offset: 0x00154CA4
		public RewardTable(Hashtable data)
		{
			this.Name = Dot.String("name", data, string.Empty);
			Hashtable hashtable = Dot.Object("groups", data, null);
			if (hashtable != null)
			{
				foreach (object obj in hashtable)
				{
					Hashtable data2 = (Hashtable)((DictionaryEntry)obj).Value;
					RewardTableRow item = new RewardTableRow(data2);
					this._rewardRows.Add(item);
				}
			}
		}

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x06004087 RID: 16519 RVA: 0x00156B68 File Offset: 0x00154D68
		// (set) Token: 0x06004088 RID: 16520 RVA: 0x00156B70 File Offset: 0x00154D70
		public string Name { get; private set; }

		// Token: 0x06004089 RID: 16521 RVA: 0x00156B7C File Offset: 0x00154D7C
		public List<RedeemerItem> GetFirstQualifyingRewards()
		{
			for (int i = 0; i < this._rewardRows.Count; i++)
			{
				RewardTableRow rewardTableRow = this._rewardRows[i];
				if (rewardTableRow.Conditions == null)
				{
					return rewardTableRow.Rewards;
				}
				if (ServerConditionTests.ArePrereqsMet(rewardTableRow.Conditions))
				{
					return rewardTableRow.Rewards;
				}
			}
			return null;
		}

		// Token: 0x04004828 RID: 18472
		private List<RewardTableRow> _rewardRows = new List<RewardTableRow>();
	}
}
