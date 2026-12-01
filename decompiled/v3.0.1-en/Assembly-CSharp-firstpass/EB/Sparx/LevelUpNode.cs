using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200054C RID: 1356
	public class LevelUpNode
	{
		// Token: 0x06002408 RID: 9224 RVA: 0x00094C84 File Offset: 0x00092E84
		public LevelUpNode(Hashtable data)
		{
			this.NewLevel = Dot.Integer("newLevel", data, 0);
			this.Category = Dot.String("category", data, string.Empty);
			this.Rewards = Dot.List<RedeemerItem>("prizes", data, null, false);
			if (this.Rewards == null)
			{
				this.Rewards = new List<RedeemerItem>();
			}
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06002409 RID: 9225 RVA: 0x00094CE8 File Offset: 0x00092EE8
		// (set) Token: 0x0600240A RID: 9226 RVA: 0x00094CF0 File Offset: 0x00092EF0
		public List<RedeemerItem> Rewards { get; private set; }

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x0600240B RID: 9227 RVA: 0x00094CFC File Offset: 0x00092EFC
		// (set) Token: 0x0600240C RID: 9228 RVA: 0x00094D04 File Offset: 0x00092F04
		public int NewLevel { get; private set; }

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x0600240D RID: 9229 RVA: 0x00094D10 File Offset: 0x00092F10
		// (set) Token: 0x0600240E RID: 9230 RVA: 0x00094D18 File Offset: 0x00092F18
		public string Category { get; private set; }
	}
}
