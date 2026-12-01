using System;

namespace MATSDK
{
	// Token: 0x020006E1 RID: 1761
	internal struct MATItemIos
	{
		// Token: 0x060031D4 RID: 12756 RVA: 0x000D4E04 File Offset: 0x000D3004
		public MATItemIos(string name)
		{
			this.name = name;
			this.unitPrice = 0.0;
			this.quantity = 0;
			this.revenue = 0.0;
			this.attribute1 = null;
			this.attribute2 = null;
			this.attribute3 = null;
			this.attribute4 = null;
			this.attribute5 = null;
		}

		// Token: 0x060031D5 RID: 12757 RVA: 0x000D4E60 File Offset: 0x000D3060
		public MATItemIos(MATItem matItem)
		{
			this.name = matItem.name;
			double? num = matItem.unitPrice;
			this.unitPrice = ((num == null) ? 0.0 : num.Value);
			int? num2 = matItem.quantity;
			this.quantity = ((num2 == null) ? 0 : num2.Value);
			double? num3 = matItem.revenue;
			this.revenue = ((num3 == null) ? 0.0 : num3.Value);
			this.attribute1 = matItem.attribute1;
			this.attribute2 = matItem.attribute2;
			this.attribute3 = matItem.attribute3;
			this.attribute4 = matItem.attribute4;
			this.attribute5 = matItem.attribute5;
		}

		// Token: 0x04001F86 RID: 8070
		public string name;

		// Token: 0x04001F87 RID: 8071
		public double unitPrice;

		// Token: 0x04001F88 RID: 8072
		public int quantity;

		// Token: 0x04001F89 RID: 8073
		public double revenue;

		// Token: 0x04001F8A RID: 8074
		public string attribute1;

		// Token: 0x04001F8B RID: 8075
		public string attribute2;

		// Token: 0x04001F8C RID: 8076
		public string attribute3;

		// Token: 0x04001F8D RID: 8077
		public string attribute4;

		// Token: 0x04001F8E RID: 8078
		public string attribute5;
	}
}
