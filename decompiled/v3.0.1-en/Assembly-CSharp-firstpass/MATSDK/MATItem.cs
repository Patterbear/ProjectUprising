using System;

namespace MATSDK
{
	// Token: 0x020006E0 RID: 1760
	public struct MATItem
	{
		// Token: 0x060031D3 RID: 12755 RVA: 0x000D4DA0 File Offset: 0x000D2FA0
		public MATItem(string name)
		{
			this.name = name;
			this.unitPrice = null;
			this.quantity = null;
			this.revenue = null;
			this.attribute1 = null;
			this.attribute2 = null;
			this.attribute3 = null;
			this.attribute4 = null;
			this.attribute5 = null;
		}

		// Token: 0x04001F7D RID: 8061
		public string name;

		// Token: 0x04001F7E RID: 8062
		public double? unitPrice;

		// Token: 0x04001F7F RID: 8063
		public int? quantity;

		// Token: 0x04001F80 RID: 8064
		public double? revenue;

		// Token: 0x04001F81 RID: 8065
		public string attribute1;

		// Token: 0x04001F82 RID: 8066
		public string attribute2;

		// Token: 0x04001F83 RID: 8067
		public string attribute3;

		// Token: 0x04001F84 RID: 8068
		public string attribute4;

		// Token: 0x04001F85 RID: 8069
		public string attribute5;
	}
}
