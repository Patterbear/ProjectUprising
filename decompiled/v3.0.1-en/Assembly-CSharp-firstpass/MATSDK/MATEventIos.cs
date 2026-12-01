using System;

namespace MATSDK
{
	// Token: 0x020006DF RID: 1759
	internal struct MATEventIos
	{
		// Token: 0x060031CF RID: 12751 RVA: 0x000D4A48 File Offset: 0x000D2C48
		private MATEventIos(int dummy1, int dummy2)
		{
			this.eventId = null;
			this.name = null;
			this.revenue = null;
			this.currencyCode = null;
			this.advertiserRefId = null;
			this.transactionState = null;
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

		// Token: 0x060031D0 RID: 12752 RVA: 0x000D4ADC File Offset: 0x000D2CDC
		public MATEventIos(string name)
		{
			this = new MATEventIos(0, 0);
			this.name = name;
		}

		// Token: 0x060031D1 RID: 12753 RVA: 0x000D4AF0 File Offset: 0x000D2CF0
		public MATEventIos(int id)
		{
			this = new MATEventIos(0, 0);
			this.eventId = id.ToString();
		}

		// Token: 0x060031D2 RID: 12754 RVA: 0x000D4B08 File Offset: 0x000D2D08
		public MATEventIos(MATEvent matEvent)
		{
			this.name = matEvent.name;
			this.eventId = ((matEvent.name != null) ? null : matEvent.id.ToString());
			this.advertiserRefId = matEvent.advertiserRefId;
			this.attribute1 = matEvent.attribute1;
			this.attribute2 = matEvent.attribute2;
			this.attribute3 = matEvent.attribute3;
			this.attribute4 = matEvent.attribute4;
			this.attribute5 = matEvent.attribute5;
			this.contentId = ((matEvent.contentId != null) ? matEvent.contentId.ToString() : null);
			this.contentType = matEvent.contentType;
			this.currencyCode = matEvent.currencyCode;
			int? num = matEvent.level;
			this.level = ((num != null) ? matEvent.level.ToString() : null);
			int? num2 = matEvent.quantity;
			this.quantity = ((num2 != null) ? matEvent.quantity.ToString() : null);
			double? num3 = matEvent.rating;
			this.rating = ((num3 != null) ? matEvent.rating.ToString() : null);
			double? num4 = matEvent.revenue;
			this.revenue = ((num4 != null) ? matEvent.revenue.ToString() : null);
			this.searchString = matEvent.searchString;
			int? num5 = matEvent.transactionState;
			this.transactionState = ((num5 != null) ? matEvent.transactionState.ToString() : null);
			this.date1 = null;
			this.date2 = null;
			DateTime dateTime = new DateTime(1970, 1, 1);
			if (matEvent.date1 != null)
			{
				TimeSpan timeSpan = new TimeSpan(matEvent.date1.Value.Ticks);
				double totalMilliseconds = timeSpan.TotalMilliseconds;
				double num6 = totalMilliseconds;
				TimeSpan timeSpan2 = new TimeSpan(dateTime.Ticks);
				this.date1 = (num6 - timeSpan2.TotalMilliseconds).ToString();
			}
			if (matEvent.date2 != null)
			{
				TimeSpan timeSpan3 = new TimeSpan(matEvent.date2.Value.Ticks);
				double totalMilliseconds2 = timeSpan3.TotalMilliseconds;
				double num7 = totalMilliseconds2;
				TimeSpan timeSpan4 = new TimeSpan(dateTime.Ticks);
				this.date2 = (num7 - timeSpan4.TotalMilliseconds).ToString();
			}
		}

		// Token: 0x04001F6A RID: 8042
		public string name;

		// Token: 0x04001F6B RID: 8043
		public string eventId;

		// Token: 0x04001F6C RID: 8044
		public string revenue;

		// Token: 0x04001F6D RID: 8045
		public string currencyCode;

		// Token: 0x04001F6E RID: 8046
		public string advertiserRefId;

		// Token: 0x04001F6F RID: 8047
		public string transactionState;

		// Token: 0x04001F70 RID: 8048
		public string contentType;

		// Token: 0x04001F71 RID: 8049
		public string contentId;

		// Token: 0x04001F72 RID: 8050
		public string level;

		// Token: 0x04001F73 RID: 8051
		public string quantity;

		// Token: 0x04001F74 RID: 8052
		public string searchString;

		// Token: 0x04001F75 RID: 8053
		public string rating;

		// Token: 0x04001F76 RID: 8054
		public string date1;

		// Token: 0x04001F77 RID: 8055
		public string date2;

		// Token: 0x04001F78 RID: 8056
		public string attribute1;

		// Token: 0x04001F79 RID: 8057
		public string attribute2;

		// Token: 0x04001F7A RID: 8058
		public string attribute3;

		// Token: 0x04001F7B RID: 8059
		public string attribute4;

		// Token: 0x04001F7C RID: 8060
		public string attribute5;
	}
}
