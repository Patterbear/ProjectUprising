using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004BC RID: 1212
	public class Prize : PrizeBase
	{
		// Token: 0x06001E88 RID: 7816 RVA: 0x000800C0 File Offset: 0x0007E2C0
		public Prize(int expiringSoon, Hashtable data = null) : base(expiringSoon, data)
		{
			this.BoxId = string.Empty;
			Hashtable source = null;
			if (data != null)
			{
				this.BoxId = Dot.String("bid", data, string.Empty);
				source = Dot.Object("item", data, null);
			}
			this.Item = new RedeemerItem(source);
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06001E89 RID: 7817 RVA: 0x00080118 File Offset: 0x0007E318
		public override bool IsValid
		{
			get
			{
				return base.IsValid && this.Item.IsValid && !string.IsNullOrEmpty(this.BoxId);
			}
		}

		// Token: 0x06001E8A RID: 7818 RVA: 0x00080154 File Offset: 0x0007E354
		public override string ToString()
		{
			return string.Format("{0} {1}", this.Item, base.ToString());
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06001E8B RID: 7819 RVA: 0x0008016C File Offset: 0x0007E36C
		// (set) Token: 0x06001E8C RID: 7820 RVA: 0x00080174 File Offset: 0x0007E374
		public string BoxId { get; private set; }

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06001E8D RID: 7821 RVA: 0x00080180 File Offset: 0x0007E380
		// (set) Token: 0x06001E8E RID: 7822 RVA: 0x00080188 File Offset: 0x0007E388
		public RedeemerItem Item { get; private set; }
	}
}
