using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200082E RID: 2094
	public class GuaranteedOpportunityData
	{
		// Token: 0x06003CAF RID: 15535 RVA: 0x0014E550 File Offset: 0x0014C750
		public GuaranteedOpportunityData(Hashtable data)
		{
			this.GuaranteedOpportunityList = new List<GuaranteedOpportuntiyEntry>();
			for (int i = 0; i < 7; i++)
			{
				eOpportunityRarity eOpportunityRarity = (eOpportunityRarity)i;
				int num = Dot.Integer(eOpportunityRarity.ToString(), data, 0);
				if (num > 0)
				{
					this.GuaranteedOpportunityList.Add(new GuaranteedOpportuntiyEntry(i, num));
				}
			}
		}

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06003CB0 RID: 15536 RVA: 0x0014E5B0 File Offset: 0x0014C7B0
		// (set) Token: 0x06003CB1 RID: 15537 RVA: 0x0014E5B8 File Offset: 0x0014C7B8
		public List<GuaranteedOpportuntiyEntry> GuaranteedOpportunityList { get; private set; }
	}
}
