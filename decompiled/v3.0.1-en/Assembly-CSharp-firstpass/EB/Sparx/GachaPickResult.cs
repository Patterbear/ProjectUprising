using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200048A RID: 1162
	public class GachaPickResult
	{
		// Token: 0x06001C7B RID: 7291 RVA: 0x00079880 File Offset: 0x00077A80
		public GachaPickResult(Hashtable data = null)
		{
			this.SoftCurrentToPay = 0;
			this.XpToGive = 0;
			this.Spins = 1;
			this.Items = null;
			if (data != null)
			{
				this.SoftCurrentToPay = Dot.Integer("softToPay", data, 0);
				this.XpToGive = Dot.Integer("xpToGive", data, 0);
				this.Spins = Dot.Integer("spins", data, 1);
				this.Items = Dot.List<RedeemerItem>("items", data, null, false);
			}
			if (this.Items == null)
			{
				this.Items = new List<RedeemerItem>();
			}
		}

		// Token: 0x06001C7C RID: 7292 RVA: 0x00079914 File Offset: 0x00077B14
		public override string ToString()
		{
			return string.Format("SoftCurrentToPay:{0} XpToGive:{1} Items #:{2}", this.SoftCurrentToPay, this.XpToGive, this.Items.Count);
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06001C7D RID: 7293 RVA: 0x00079954 File Offset: 0x00077B54
		// (set) Token: 0x06001C7E RID: 7294 RVA: 0x0007995C File Offset: 0x00077B5C
		public int SoftCurrentToPay { get; private set; }

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06001C7F RID: 7295 RVA: 0x00079968 File Offset: 0x00077B68
		// (set) Token: 0x06001C80 RID: 7296 RVA: 0x00079970 File Offset: 0x00077B70
		public int XpToGive { get; private set; }

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06001C81 RID: 7297 RVA: 0x0007997C File Offset: 0x00077B7C
		// (set) Token: 0x06001C82 RID: 7298 RVA: 0x00079984 File Offset: 0x00077B84
		public int Spins { get; private set; }

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06001C83 RID: 7299 RVA: 0x00079990 File Offset: 0x00077B90
		// (set) Token: 0x06001C84 RID: 7300 RVA: 0x00079998 File Offset: 0x00077B98
		public List<RedeemerItem> Items { get; private set; }
	}
}
