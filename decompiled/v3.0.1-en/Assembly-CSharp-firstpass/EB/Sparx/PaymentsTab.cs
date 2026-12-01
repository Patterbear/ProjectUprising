using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000579 RID: 1401
	public class PaymentsTab : Dot.IDotListItem
	{
		// Token: 0x060025F0 RID: 9712 RVA: 0x0009B6DC File Offset: 0x000998DC
		public PaymentsTab(Hashtable data = null)
		{
			this.ID = string.Empty;
			this.Name = string.Empty;
			this.Selected = false;
			this.ShowInvisible = false;
			this.HideIfEmpty = false;
			this.EmptyText = string.Empty;
			if (data != null)
			{
				this.ID = Dot.String("name", data, string.Empty);
				this.Name = Dot.String("localized_name", data, string.Empty);
				this.Selected = Dot.Bool("selected", data, false);
				this.ShowInvisible = Dot.Bool("show_invisible", data, false);
				this.HideIfEmpty = Dot.Bool("hide_if_empty", data, false);
				this.EmptyText = Dot.String("empty_text", data, string.Empty);
			}
		}

		// Token: 0x060025F2 RID: 9714 RVA: 0x0009B7B4 File Offset: 0x000999B4
		public override string ToString()
		{
			return string.Format("{0}:{1} IsDefault:{2} ShowInvisible:{3} HideIfEmpty:{4}", new object[]
			{
				this.ID,
				this.Name,
				this.Selected,
				this.ShowInvisible,
				this.HideIfEmpty
			});
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x060025F3 RID: 9715 RVA: 0x0009B810 File Offset: 0x00099A10
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.ID) && !string.IsNullOrEmpty(this.Name);
			}
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x060025F4 RID: 9716 RVA: 0x0009B840 File Offset: 0x00099A40
		// (set) Token: 0x060025F5 RID: 9717 RVA: 0x0009B848 File Offset: 0x00099A48
		public string ID { get; private set; }

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x060025F6 RID: 9718 RVA: 0x0009B854 File Offset: 0x00099A54
		// (set) Token: 0x060025F7 RID: 9719 RVA: 0x0009B85C File Offset: 0x00099A5C
		public string Name { get; private set; }

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x060025F8 RID: 9720 RVA: 0x0009B868 File Offset: 0x00099A68
		// (set) Token: 0x060025F9 RID: 9721 RVA: 0x0009B870 File Offset: 0x00099A70
		public bool Selected { get; private set; }

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x060025FA RID: 9722 RVA: 0x0009B87C File Offset: 0x00099A7C
		// (set) Token: 0x060025FB RID: 9723 RVA: 0x0009B884 File Offset: 0x00099A84
		public bool ShowInvisible { get; private set; }

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x060025FC RID: 9724 RVA: 0x0009B890 File Offset: 0x00099A90
		// (set) Token: 0x060025FD RID: 9725 RVA: 0x0009B898 File Offset: 0x00099A98
		public bool HideIfEmpty { get; private set; }

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x060025FE RID: 9726 RVA: 0x0009B8A4 File Offset: 0x00099AA4
		// (set) Token: 0x060025FF RID: 9727 RVA: 0x0009B8AC File Offset: 0x00099AAC
		public string EmptyText { get; private set; }

		// Token: 0x0400177B RID: 6011
		public static PaymentsTab kDefaultPaymentsTab = new PaymentsTab(null);
	}
}
