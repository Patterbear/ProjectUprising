using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200056B RID: 1387
	public class NotificationCategory : Dot.IDotListItem
	{
		// Token: 0x06002559 RID: 9561 RVA: 0x00099304 File Offset: 0x00097504
		public NotificationCategory(Hashtable data = null)
		{
			this.Category = string.Empty;
			this.Enabled = false;
			if (data != null)
			{
				this.Category = Dot.String("n", data, this.Category);
				this.Enabled = Dot.Bool("e", data, this.Enabled);
			}
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x0600255A RID: 9562 RVA: 0x00099364 File Offset: 0x00097564
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Category);
			}
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x0600255B RID: 9563 RVA: 0x00099374 File Offset: 0x00097574
		// (set) Token: 0x0600255C RID: 9564 RVA: 0x0009937C File Offset: 0x0009757C
		public string Category { get; private set; }

		// Token: 0x0600255D RID: 9565 RVA: 0x00099388 File Offset: 0x00097588
		public override string ToString()
		{
			return string.Format("Category:{0} Enabled:{1}", this.Category, this.Enabled);
		}

		// Token: 0x04001726 RID: 5926
		public bool Enabled = true;
	}
}
