using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020005EB RID: 1515
	public class BasicMessage : MessengerMessage
	{
		// Token: 0x06002A1D RID: 10781 RVA: 0x000AAC8C File Offset: 0x000A8E8C
		public BasicMessage(int index, string cdn, Hashtable data = null) : base(index, cdn, data)
		{
			this.Image = string.Empty;
			this.Body = string.Empty;
			if (data != null)
			{
				this.Image = Dot.String("imageUrl", data, string.Empty);
				if (!string.IsNullOrEmpty(this.Image))
				{
					this.Image = Uri.Combine(cdn, this.Image);
				}
				this.Body = Dot.String("body", data, string.Empty);
			}
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x06002A1E RID: 10782 RVA: 0x000AAD0C File Offset: 0x000A8F0C
		// (set) Token: 0x06002A1F RID: 10783 RVA: 0x000AAD14 File Offset: 0x000A8F14
		public string Image { get; private set; }

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06002A20 RID: 10784 RVA: 0x000AAD20 File Offset: 0x000A8F20
		// (set) Token: 0x06002A21 RID: 10785 RVA: 0x000AAD28 File Offset: 0x000A8F28
		public string Body { get; private set; }

		// Token: 0x06002A22 RID: 10786 RVA: 0x000AAD34 File Offset: 0x000A8F34
		public override string ToString()
		{
			return string.Format("{0} Image:{1} Body:{2} ", base.ToString(), this.Image, this.Body);
		}
	}
}
