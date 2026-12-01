using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200048B RID: 1163
	public class GachaBoxSpendInfo
	{
		// Token: 0x06001C85 RID: 7301 RVA: 0x000799A4 File Offset: 0x00077BA4
		public GachaBoxSpendInfo(Hashtable data = null)
		{
			this.Cost = 0;
			this.Sale = 0;
			this.Xp = 0;
			if (data != null)
			{
				this.Cost = Dot.Integer("cost", data, 0);
				this.Sale = Dot.Integer("sale", data, 0);
				this.Xp = Dot.Integer("xp", data, 0);
			}
		}

		// Token: 0x06001C86 RID: 7302 RVA: 0x00079A08 File Offset: 0x00077C08
		public override string ToString()
		{
			return string.Format("OnSale:{0} Cost:{1} Sale:{2} Xp:{3}", new object[]
			{
				this.IsOnSale,
				this.Cost,
				this.Sale,
				this.Xp
			});
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06001C87 RID: 7303 RVA: 0x00079A60 File Offset: 0x00077C60
		public bool IsOnSale
		{
			get
			{
				return this.Sale > 0 && this.Sale < this.Cost;
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06001C88 RID: 7304 RVA: 0x00079A8C File Offset: 0x00077C8C
		// (set) Token: 0x06001C89 RID: 7305 RVA: 0x00079A94 File Offset: 0x00077C94
		public int Cost { get; private set; }

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06001C8A RID: 7306 RVA: 0x00079AA0 File Offset: 0x00077CA0
		// (set) Token: 0x06001C8B RID: 7307 RVA: 0x00079AA8 File Offset: 0x00077CA8
		public int Sale { get; private set; }

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06001C8C RID: 7308 RVA: 0x00079AB4 File Offset: 0x00077CB4
		// (set) Token: 0x06001C8D RID: 7309 RVA: 0x00079ABC File Offset: 0x00077CBC
		public int Xp { get; private set; }
	}
}
