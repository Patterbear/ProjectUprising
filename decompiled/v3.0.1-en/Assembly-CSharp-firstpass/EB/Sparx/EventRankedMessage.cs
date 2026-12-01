using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020005EE RID: 1518
	public class EventRankedMessage : EventMessage
	{
		// Token: 0x06002A2A RID: 10794 RVA: 0x000AAE38 File Offset: 0x000A9038
		public EventRankedMessage(int index, string cdn, Hashtable data = null) : base(index, cdn, data)
		{
			this.Rank = -1;
			this.Score = -1;
			this.AllianceTag = string.Empty;
			this.AllianceName = string.Empty;
			this.AllianceId = new Id();
			if (data != null)
			{
				this.Rank = Dot.Integer("rank", data, this.Rank);
				this.Score = Dot.Integer("score", data, this.Score);
				this.AllianceId = new Id(Dot.Find("aid", data));
				this.AllianceTag = Dot.String("tag", data, this.AllianceTag);
				this.AllianceName = Dot.String("an", data, this.AllianceName);
			}
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06002A2B RID: 10795 RVA: 0x000AAEF8 File Offset: 0x000A90F8
		// (set) Token: 0x06002A2C RID: 10796 RVA: 0x000AAF00 File Offset: 0x000A9100
		public int Rank { get; private set; }

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06002A2D RID: 10797 RVA: 0x000AAF0C File Offset: 0x000A910C
		// (set) Token: 0x06002A2E RID: 10798 RVA: 0x000AAF14 File Offset: 0x000A9114
		public int Score { get; private set; }

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06002A2F RID: 10799 RVA: 0x000AAF20 File Offset: 0x000A9120
		// (set) Token: 0x06002A30 RID: 10800 RVA: 0x000AAF28 File Offset: 0x000A9128
		public Id AllianceId { get; private set; }

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06002A31 RID: 10801 RVA: 0x000AAF34 File Offset: 0x000A9134
		// (set) Token: 0x06002A32 RID: 10802 RVA: 0x000AAF3C File Offset: 0x000A913C
		public string AllianceTag { get; private set; }

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06002A33 RID: 10803 RVA: 0x000AAF48 File Offset: 0x000A9148
		// (set) Token: 0x06002A34 RID: 10804 RVA: 0x000AAF50 File Offset: 0x000A9150
		public string AllianceName { get; private set; }

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06002A35 RID: 10805 RVA: 0x000AAF5C File Offset: 0x000A915C
		public override bool ValidIfNoEvent
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06002A36 RID: 10806 RVA: 0x000AAF60 File Offset: 0x000A9160
		public override string ToString()
		{
			return string.Format("{0} Rank:{1} Score:{2} AllianceTag:{3} AllianceName:{4} AllianceId:{5}", new object[]
			{
				base.ToString(),
				this.Rank,
				this.Score,
				this.AllianceTag,
				this.AllianceName,
				this.AllianceId.ToString()
			});
		}
	}
}
