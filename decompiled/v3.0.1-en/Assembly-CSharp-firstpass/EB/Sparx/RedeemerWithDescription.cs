using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020005F1 RID: 1521
	public class RedeemerWithDescription : Dot.IDotListItem
	{
		// Token: 0x06002A3B RID: 10811 RVA: 0x000AB024 File Offset: 0x000A9224
		public RedeemerWithDescription(Hashtable data = null)
		{
			this.Redeemers = new List<RedeemerItem>();
			this.Description = string.Empty;
			if (data != null)
			{
				this.Redeemers = Dot.List<RedeemerItem>("redeemers", data, this.Redeemers, false);
				this.Description = Dot.String("description", data, string.Empty);
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06002A3C RID: 10812 RVA: 0x000AB08C File Offset: 0x000A928C
		// (set) Token: 0x06002A3D RID: 10813 RVA: 0x000AB094 File Offset: 0x000A9294
		public List<RedeemerItem> Redeemers { get; private set; }

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06002A3E RID: 10814 RVA: 0x000AB0A0 File Offset: 0x000A92A0
		// (set) Token: 0x06002A3F RID: 10815 RVA: 0x000AB118 File Offset: 0x000A9318
		public string Description
		{
			get
			{
				if (!string.IsNullOrEmpty(this._Description))
				{
					return this._Description;
				}
				if (Hub.Instance != null && Hub.Instance.RedeemerManager != null && this.Redeemers.Count > 0)
				{
					return Hub.Instance.RedeemerManager.GetDescription(this.Redeemers[0]);
				}
				return string.Empty;
			}
			private set
			{
				this._Description = value;
			}
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06002A40 RID: 10816 RVA: 0x000AB124 File Offset: 0x000A9324
		public bool IsValid
		{
			get
			{
				bool result = false;
				if (this.Redeemers.Count > 0)
				{
					result = this.Redeemers[0].IsValid;
				}
				return result;
			}
		}

		// Token: 0x06002A41 RID: 10817 RVA: 0x000AB158 File Offset: 0x000A9358
		public override string ToString()
		{
			return string.Format("Redeemer:{0} Description:{1} ", this.Redeemers, this.Description);
		}

		// Token: 0x040019AD RID: 6573
		private string _Description = string.Empty;
	}
}
