using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200059C RID: 1436
	public class ResourcesType
	{
		// Token: 0x0600279D RID: 10141 RVA: 0x000A1728 File Offset: 0x0009F928
		public ResourcesType(string name, Hashtable resData = null)
		{
			this.Name = name;
			if (resData != null)
			{
				this._Amount = Dot.Long("v", resData, 0L);
				this.Max = Dot.Long("max", resData, 0L);
				this.NextGrowthAmount = Dot.Integer("nextGrowthAmount", resData, 0);
				this.NextGrowthTime = Dot.Integer("nextGrowthTime", resData, 0);
				this.NextFullGrowthTime = Dot.Integer("nextFullGrowthTime", resData, 0);
				this.GrowthInterval = Dot.Integer("growthInterval", resData, 0);
				this.LastReportedAmount = this._Amount;
				this.ResVersion = -1;
			}
		}

		// Token: 0x0600279E RID: 10142 RVA: 0x000A17CC File Offset: 0x0009F9CC
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				"[",
				this.Name,
				"] Amount=",
				this._Amount,
				" Max=",
				this.Max,
				" NextGrowthTime=",
				this.GetNextGrowthTime_Local().ToString(),
				" NextGrowthAmount=",
				this.NextGrowthAmount,
				" GrowthInterval",
				this.GrowthInterval,
				" NextFullGrowthTime",
				this.GetNextFullGrowthTime_Local().ToString()
			});
		}

		// Token: 0x0600279F RID: 10143 RVA: 0x000A1888 File Offset: 0x0009FA88
		public DateTime GetNextGrowthTime_UTC()
		{
			return Time.FromPosixTime(this.NextGrowthTime);
		}

		// Token: 0x060027A0 RID: 10144 RVA: 0x000A1898 File Offset: 0x0009FA98
		public DateTime GetNextGrowthTime_Local()
		{
			return Time.FromPosixTime(this.NextGrowthTime + Version.GetTimeZoneOffset());
		}

		// Token: 0x060027A1 RID: 10145 RVA: 0x000A18AC File Offset: 0x0009FAAC
		public DateTime GetNextFullGrowthTime_UTC()
		{
			return Time.FromPosixTime(this.NextFullGrowthTime);
		}

		// Token: 0x060027A2 RID: 10146 RVA: 0x000A18BC File Offset: 0x0009FABC
		public DateTime GetNextFullGrowthTime_Local()
		{
			return Time.FromPosixTime(this.NextFullGrowthTime + Version.GetTimeZoneOffset());
		}

		// Token: 0x060027A3 RID: 10147 RVA: 0x000A18D0 File Offset: 0x0009FAD0
		public long EstimateAmountAt(int time)
		{
			if (this.NextGrowthTime == 0 || this.GrowthInterval == 0 || time < this.NextGrowthTime)
			{
				return this._Amount;
			}
			int num = time - this.NextGrowthTime;
			int num2 = Mathf.FloorToInt((float)(num / this.GrowthInterval)) + 1;
			long num3 = this._Amount + (long)(num2 * this.NextGrowthAmount);
			if (num3 > this.Max)
			{
				num3 = this.Max;
			}
			return num3;
		}

		// Token: 0x060027A4 RID: 10148 RVA: 0x000A1948 File Offset: 0x0009FB48
		public int EstimateNextGrowthTimeAt(int time)
		{
			if (this.NextGrowthTime == 0 || this.GrowthInterval == 0 || time < this.NextGrowthTime)
			{
				return this.NextGrowthTime;
			}
			int num = time - this.NextGrowthTime;
			return (Mathf.FloorToInt((float)(num / this.GrowthInterval)) + 1) * this.GrowthInterval + this.NextGrowthTime;
		}

		// Token: 0x060027A5 RID: 10149 RVA: 0x000A19A8 File Offset: 0x0009FBA8
		public long EstimateAmount()
		{
			return this.EstimateAmountAt(Time.Now);
		}

		// Token: 0x060027A6 RID: 10150 RVA: 0x000A19B8 File Offset: 0x0009FBB8
		public int EstimateNextGrowthTime()
		{
			return this.EstimateNextGrowthTimeAt(Time.Now);
		}

		// Token: 0x060027A7 RID: 10151 RVA: 0x000A19C8 File Offset: 0x0009FBC8
		public bool IsReportedAmountOutOfDate()
		{
			return this.NextGrowthTime != 0 && this.LastReportedAmount != this.EstimateAmount();
		}

		// Token: 0x060027A8 RID: 10152 RVA: 0x000A19E8 File Offset: 0x0009FBE8
		public void UpdateReportedAmount()
		{
			this.LastReportedAmount = this.EstimateAmount();
		}

		// Token: 0x060027A9 RID: 10153 RVA: 0x000A19F8 File Offset: 0x0009FBF8
		public void Internal_SetAmount(long amount)
		{
			this._Amount = amount;
		}

		// Token: 0x060027AA RID: 10154 RVA: 0x000A1A04 File Offset: 0x0009FC04
		public void Internal_SetMax(long max)
		{
			this.Max = max;
		}

		// Token: 0x060027AB RID: 10155 RVA: 0x000A1A10 File Offset: 0x0009FC10
		public void Internal_SetGrowth(int nextAmount, int nextTime, int nextFullGrowthTime, int growthInterval)
		{
			if (nextAmount >= 0)
			{
				this.NextGrowthAmount = nextAmount;
			}
			if (nextTime >= 0)
			{
				this.NextGrowthTime = nextTime;
			}
			if (nextFullGrowthTime >= 0)
			{
				this.NextFullGrowthTime = nextFullGrowthTime;
			}
			if (growthInterval >= 0)
			{
				this.GrowthInterval = growthInterval;
			}
		}

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x060027AC RID: 10156 RVA: 0x000A1A58 File Offset: 0x0009FC58
		public long Amount
		{
			get
			{
				return this.EstimateAmount();
			}
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x060027AD RID: 10157 RVA: 0x000A1A60 File Offset: 0x0009FC60
		// (set) Token: 0x060027AE RID: 10158 RVA: 0x000A1A68 File Offset: 0x0009FC68
		public string Name { get; private set; }

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x060027AF RID: 10159 RVA: 0x000A1A74 File Offset: 0x0009FC74
		// (set) Token: 0x060027B0 RID: 10160 RVA: 0x000A1A7C File Offset: 0x0009FC7C
		public long Max { get; private set; }

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x060027B1 RID: 10161 RVA: 0x000A1A88 File Offset: 0x0009FC88
		// (set) Token: 0x060027B2 RID: 10162 RVA: 0x000A1A90 File Offset: 0x0009FC90
		public int NextGrowthAmount { get; private set; }

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x060027B3 RID: 10163 RVA: 0x000A1A9C File Offset: 0x0009FC9C
		// (set) Token: 0x060027B4 RID: 10164 RVA: 0x000A1AA4 File Offset: 0x0009FCA4
		public int NextGrowthTime { get; private set; }

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x060027B5 RID: 10165 RVA: 0x000A1AB0 File Offset: 0x0009FCB0
		// (set) Token: 0x060027B6 RID: 10166 RVA: 0x000A1AB8 File Offset: 0x0009FCB8
		public int NextFullGrowthTime { get; private set; }

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x060027B7 RID: 10167 RVA: 0x000A1AC4 File Offset: 0x0009FCC4
		// (set) Token: 0x060027B8 RID: 10168 RVA: 0x000A1ACC File Offset: 0x0009FCCC
		public int GrowthInterval { get; private set; }

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x060027B9 RID: 10169 RVA: 0x000A1AD8 File Offset: 0x0009FCD8
		// (set) Token: 0x060027BA RID: 10170 RVA: 0x000A1AE0 File Offset: 0x0009FCE0
		public int ResVersion { get; set; }

		// Token: 0x060027BB RID: 10171 RVA: 0x000A1AEC File Offset: 0x0009FCEC
		public void HandleThreshold(int index, int value)
		{
			Debug.LogError(string.Concat(new object[]
			{
				"MJR thresold hit.  Name:  ",
				this.Name,
				" Index: ",
				index,
				" Value: ",
				value
			}), new object[0]);
			if (Hub.Instance.ResourcesManager.OnResourceThreshold != null)
			{
				Hub.Instance.ResourcesManager.OnResourceThreshold(this.Name, index, value);
			}
		}

		// Token: 0x04001851 RID: 6225
		private long _Amount;

		// Token: 0x04001852 RID: 6226
		private long LastReportedAmount;
	}
}
