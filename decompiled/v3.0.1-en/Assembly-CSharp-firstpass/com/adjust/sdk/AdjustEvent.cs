using System;
using System.Collections.Generic;

namespace com.adjust.sdk
{
	// Token: 0x02000014 RID: 20
	public class AdjustEvent
	{
		// Token: 0x060000BB RID: 187 RVA: 0x00004398 File Offset: 0x00002598
		public AdjustEvent(string eventToken)
		{
			this.eventToken = eventToken;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x000043A8 File Offset: 0x000025A8
		public void setRevenue(double amount, string currency)
		{
			this.revenue = new double?(amount);
			this.currency = currency;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x000043C0 File Offset: 0x000025C0
		public void addCallbackParameter(string key, string value)
		{
			if (this.callbackList == null)
			{
				this.callbackList = new List<string>();
			}
			this.callbackList.Add(key);
			this.callbackList.Add(value);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x000043FC File Offset: 0x000025FC
		public void addPartnerParameter(string key, string value)
		{
			if (this.partnerList == null)
			{
				this.partnerList = new List<string>();
			}
			this.partnerList.Add(key);
			this.partnerList.Add(value);
		}

		// Token: 0x04000048 RID: 72
		internal double? revenue;

		// Token: 0x04000049 RID: 73
		internal string currency;

		// Token: 0x0400004A RID: 74
		internal string eventToken;

		// Token: 0x0400004B RID: 75
		internal List<string> partnerList;

		// Token: 0x0400004C RID: 76
		internal List<string> callbackList;
	}
}
