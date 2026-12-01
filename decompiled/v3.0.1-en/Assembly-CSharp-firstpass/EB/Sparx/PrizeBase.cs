using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004BB RID: 1211
	public abstract class PrizeBase : Dot.IDotListItem
	{
		// Token: 0x06001E72 RID: 7794 RVA: 0x0007FDF8 File Offset: 0x0007DFF8
		public PrizeBase(int expiringSoon, Hashtable data = null)
		{
			this.Id = string.Empty;
			this.Received = -1;
			this.Expiry = -1;
			this.SoonTime = expiringSoon;
			this.ClaimTime = -1;
			this.Source = string.Empty;
			this.From = string.Empty;
			this.Reason = string.Empty;
			if (data != null)
			{
				this.Id = Dot.String("_id", data, string.Empty);
				this.Received = Dot.Integer("ts", data, -1);
				this.Expiry = Dot.Integer("expiry", data, -1);
				this.SoonTime = Dot.Integer("soon", data, this.SoonTime);
				this.ClaimTime = Dot.Integer("claimed", data, -1);
				this.Source = Dot.String("s", data, string.Empty);
				this.From = Dot.String("f", data, string.Empty);
				this.Reason = Dot.String("r", data, string.Empty);
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06001E73 RID: 7795 RVA: 0x0007FF00 File Offset: 0x0007E100
		public virtual bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Id) && !string.IsNullOrEmpty(this.Source);
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06001E74 RID: 7796 RVA: 0x0007FF30 File Offset: 0x0007E130
		public bool IsExpiringSoon
		{
			get
			{
				bool flag = false;
				if (this.Expiry > 0)
				{
					int num = (this.SoonTime <= 0) ? 86400 : this.SoonTime;
					if (this.SecondsRemainingUntilExpiry <= num)
					{
						flag = true;
					}
				}
				return flag && !this.Claimed;
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06001E75 RID: 7797 RVA: 0x0007FF88 File Offset: 0x0007E188
		public int SecondsRemainingUntilExpiry
		{
			get
			{
				int result = -1;
				if (this.Expiry > 0)
				{
					result = this.Expiry - Time.Now;
				}
				return result;
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06001E76 RID: 7798 RVA: 0x0007FFB4 File Offset: 0x0007E1B4
		public bool Claimed
		{
			get
			{
				return this.ClaimTime > 0;
			}
		}

		// Token: 0x06001E77 RID: 7799 RVA: 0x0007FFC0 File Offset: 0x0007E1C0
		public override string ToString()
		{
			return string.Format("Claimed:{0}, Id:{1}, Expiry:{2}, Source:{3}, From:{4}, Reason:{5}", new object[]
			{
				this.Claimed,
				this.Id,
				this.Expiry,
				this.Source,
				this.From,
				this.Reason
			});
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06001E78 RID: 7800 RVA: 0x00080020 File Offset: 0x0007E220
		// (set) Token: 0x06001E79 RID: 7801 RVA: 0x00080028 File Offset: 0x0007E228
		public string Id { get; private set; }

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06001E7A RID: 7802 RVA: 0x00080034 File Offset: 0x0007E234
		// (set) Token: 0x06001E7B RID: 7803 RVA: 0x0008003C File Offset: 0x0007E23C
		public int Received { get; private set; }

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06001E7C RID: 7804 RVA: 0x00080048 File Offset: 0x0007E248
		// (set) Token: 0x06001E7D RID: 7805 RVA: 0x00080050 File Offset: 0x0007E250
		public int Expiry { get; private set; }

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06001E7E RID: 7806 RVA: 0x0008005C File Offset: 0x0007E25C
		// (set) Token: 0x06001E7F RID: 7807 RVA: 0x00080064 File Offset: 0x0007E264
		public int SoonTime { get; private set; }

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06001E80 RID: 7808 RVA: 0x00080070 File Offset: 0x0007E270
		// (set) Token: 0x06001E81 RID: 7809 RVA: 0x00080078 File Offset: 0x0007E278
		public int ClaimTime { get; set; }

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06001E82 RID: 7810 RVA: 0x00080084 File Offset: 0x0007E284
		// (set) Token: 0x06001E83 RID: 7811 RVA: 0x0008008C File Offset: 0x0007E28C
		public string Source { get; private set; }

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06001E84 RID: 7812 RVA: 0x00080098 File Offset: 0x0007E298
		// (set) Token: 0x06001E85 RID: 7813 RVA: 0x000800A0 File Offset: 0x0007E2A0
		public string From { get; private set; }

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06001E86 RID: 7814 RVA: 0x000800AC File Offset: 0x0007E2AC
		// (set) Token: 0x06001E87 RID: 7815 RVA: 0x000800B4 File Offset: 0x0007E2B4
		public string Reason { get; private set; }
	}
}
