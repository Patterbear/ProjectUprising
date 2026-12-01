using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020004BD RID: 1213
	public class PrizeBox : PrizeBase, Dot.IDotListItem
	{
		// Token: 0x06001E8F RID: 7823 RVA: 0x00080194 File Offset: 0x0007E394
		public PrizeBox(int expiringSoon, Hashtable data = null) : base(expiringSoon, data)
		{
			this.Items = null;
			if (data != null)
			{
				this.Items = Dot.List<RedeemerItem>("items", data, null, false);
			}
			if (this.Items == null)
			{
				this.Items = new List<RedeemerItem>();
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06001E90 RID: 7824 RVA: 0x000801E0 File Offset: 0x0007E3E0
		public override bool IsValid
		{
			get
			{
				return base.IsValid && this.Items.Count > 0;
			}
		}

		// Token: 0x06001E91 RID: 7825 RVA: 0x0008020C File Offset: 0x0007E40C
		public override string ToString()
		{
			List<string> list = new List<string>();
			foreach (RedeemerItem redeemerItem in this.Items)
			{
				list.Add(redeemerItem.ToString());
			}
			return string.Format("{0} {1}", string.Join(", ", list.ToArray()), base.ToString());
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06001E92 RID: 7826 RVA: 0x000802A0 File Offset: 0x0007E4A0
		// (set) Token: 0x06001E93 RID: 7827 RVA: 0x000802A8 File Offset: 0x0007E4A8
		public List<RedeemerItem> Items { get; private set; }
	}
}
