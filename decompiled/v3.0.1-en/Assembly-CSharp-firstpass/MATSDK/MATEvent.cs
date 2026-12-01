using System;

namespace MATSDK
{
	// Token: 0x020006DE RID: 1758
	public struct MATEvent
	{
		// Token: 0x060031CC RID: 12748 RVA: 0x000D4930 File Offset: 0x000D2B30
		private MATEvent(int dummy1, int dummy2)
		{
			this.name = null;
			this.id = null;
			this.revenue = null;
			this.currencyCode = null;
			this.advertiserRefId = null;
			this.eventItems = null;
			this.transactionState = null;
			this.receipt = null;
			this.receiptSignature = null;
			this.contentType = null;
			this.contentId = null;
			this.level = null;
			this.quantity = null;
			this.searchString = null;
			this.rating = null;
			this.date1 = null;
			this.date2 = null;
			this.attribute1 = null;
			this.attribute2 = null;
			this.attribute3 = null;
			this.attribute4 = null;
			this.attribute5 = null;
		}

		// Token: 0x060031CD RID: 12749 RVA: 0x000D4A1C File Offset: 0x000D2C1C
		public MATEvent(string name)
		{
			this = new MATEvent(0, 0);
			this.name = name;
		}

		// Token: 0x060031CE RID: 12750 RVA: 0x000D4A30 File Offset: 0x000D2C30
		public MATEvent(int id)
		{
			this = new MATEvent(0, 0);
			this.id = new int?(id);
		}

		// Token: 0x04001F54 RID: 8020
		public string name;

		// Token: 0x04001F55 RID: 8021
		public int? id;

		// Token: 0x04001F56 RID: 8022
		public double? revenue;

		// Token: 0x04001F57 RID: 8023
		public string currencyCode;

		// Token: 0x04001F58 RID: 8024
		public string advertiserRefId;

		// Token: 0x04001F59 RID: 8025
		public MATItem[] eventItems;

		// Token: 0x04001F5A RID: 8026
		public int? transactionState;

		// Token: 0x04001F5B RID: 8027
		public string receipt;

		// Token: 0x04001F5C RID: 8028
		public string receiptSignature;

		// Token: 0x04001F5D RID: 8029
		public string contentType;

		// Token: 0x04001F5E RID: 8030
		public string contentId;

		// Token: 0x04001F5F RID: 8031
		public int? level;

		// Token: 0x04001F60 RID: 8032
		public int? quantity;

		// Token: 0x04001F61 RID: 8033
		public string searchString;

		// Token: 0x04001F62 RID: 8034
		public double? rating;

		// Token: 0x04001F63 RID: 8035
		public DateTime? date1;

		// Token: 0x04001F64 RID: 8036
		public DateTime? date2;

		// Token: 0x04001F65 RID: 8037
		public string attribute1;

		// Token: 0x04001F66 RID: 8038
		public string attribute2;

		// Token: 0x04001F67 RID: 8039
		public string attribute3;

		// Token: 0x04001F68 RID: 8040
		public string attribute4;

		// Token: 0x04001F69 RID: 8041
		public string attribute5;
	}
}
