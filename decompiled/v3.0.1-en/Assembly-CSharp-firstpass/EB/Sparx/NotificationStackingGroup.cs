using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200056C RID: 1388
	public class NotificationStackingGroup : Dot.IDotListItem
	{
		// Token: 0x0600255E RID: 9566 RVA: 0x000993A8 File Offset: 0x000975A8
		public NotificationStackingGroup(Hashtable data = null)
		{
			this.Name = null;
			this.SummaryText = string.Empty;
			this.Categories = new List<string>();
			if (data != null)
			{
				this.Name = Dot.String("name", data, this.Name);
				this.SummaryText = Dot.String("summaryText", data, this.SummaryText);
				this.Categories = Dot.StringList("categories", data, this.Categories);
			}
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x0600255F RID: 9567 RVA: 0x00099424 File Offset: 0x00097624
		// (set) Token: 0x06002560 RID: 9568 RVA: 0x0009942C File Offset: 0x0009762C
		public string Name { get; private set; }

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06002561 RID: 9569 RVA: 0x00099438 File Offset: 0x00097638
		// (set) Token: 0x06002562 RID: 9570 RVA: 0x00099440 File Offset: 0x00097640
		public string SummaryText { get; private set; }

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06002563 RID: 9571 RVA: 0x0009944C File Offset: 0x0009764C
		// (set) Token: 0x06002564 RID: 9572 RVA: 0x00099454 File Offset: 0x00097654
		public List<string> Categories { get; private set; }

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06002565 RID: 9573 RVA: 0x00099460 File Offset: 0x00097660
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name) && (!string.IsNullOrEmpty(this.SummaryText) && this.Categories != null) && this.Categories.Count > 0;
			}
		}
	}
}
