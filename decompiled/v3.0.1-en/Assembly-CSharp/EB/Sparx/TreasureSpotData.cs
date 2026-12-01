using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200089D RID: 2205
	public class TreasureSpotData
	{
		// Token: 0x0600411A RID: 16666 RVA: 0x00157FCC File Offset: 0x001561CC
		public TreasureSpotData(Hashtable data)
		{
			this.Update(data);
		}

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x0600411B RID: 16667 RVA: 0x00157FDC File Offset: 0x001561DC
		public int Current
		{
			get
			{
				this.Simulate();
				return this._current;
			}
		}

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x0600411C RID: 16668 RVA: 0x00157FEC File Offset: 0x001561EC
		// (set) Token: 0x0600411D RID: 16669 RVA: 0x00157FF4 File Offset: 0x001561F4
		public int Max { get; private set; }

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x0600411E RID: 16670 RVA: 0x00158000 File Offset: 0x00156200
		public int NextTick
		{
			get
			{
				this.Simulate();
				return this._lastTick + this.Cooldown;
			}
		}

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x0600411F RID: 16671 RVA: 0x00158018 File Offset: 0x00156218
		// (set) Token: 0x06004120 RID: 16672 RVA: 0x00158020 File Offset: 0x00156220
		public int Cooldown { get; private set; }

		// Token: 0x06004121 RID: 16673 RVA: 0x0015802C File Offset: 0x0015622C
		public void ConsumeTreasure()
		{
			if (this._current > 0)
			{
				this._current--;
			}
		}

		// Token: 0x06004122 RID: 16674 RVA: 0x00158048 File Offset: 0x00156248
		public static TreasureSpotData.eSpotType ParseTypeString(string typeString)
		{
			if (string.IsNullOrEmpty(typeString))
			{
				return TreasureSpotData.eSpotType.Unknown;
			}
			TreasureSpotData.eSpotType result;
			try
			{
				TreasureSpotData.eSpotType eSpotType = (TreasureSpotData.eSpotType)((int)Enum.Parse(typeof(TreasureSpotData.eSpotType), typeString));
				result = eSpotType;
			}
			catch (Exception)
			{
				result = TreasureSpotData.eSpotType.Unknown;
			}
			return result;
		}

		// Token: 0x06004123 RID: 16675 RVA: 0x001580B0 File Offset: 0x001562B0
		public static string GetTreasureSpotGroupName(TreasureSpotData.eSpotType type)
		{
			if (type != TreasureSpotData.eSpotType.Digging)
			{
				return string.Empty;
			}
			return "TreasureSpotDigging_Machine";
		}

		// Token: 0x06004124 RID: 16676 RVA: 0x001580D8 File Offset: 0x001562D8
		public int GetTimeToNextReplenish()
		{
			return (this.Max - this._current <= 0) ? 0 : Math.Max(this.Cooldown - (Time.Now - this._lastTick), 0);
		}

		// Token: 0x06004125 RID: 16677 RVA: 0x00158118 File Offset: 0x00156318
		public int GetTimeToFullReplenish()
		{
			int timeToNextReplenish = this.GetTimeToNextReplenish();
			return (timeToNextReplenish <= 0) ? 0 : (timeToNextReplenish + (this.Max - this._current - 1) * this.Cooldown);
		}

		// Token: 0x06004126 RID: 16678 RVA: 0x00158154 File Offset: 0x00156354
		public void Update(Hashtable data)
		{
			this.Max = Dot.Integer("max", data, 0);
			this._current = Dot.Integer("current", data, 0);
			this.Cooldown = Dot.Integer("cooldown", data, 0);
			this._lastTick = Dot.Integer("lastTick", data, 0);
		}

		// Token: 0x06004127 RID: 16679 RVA: 0x001581AC File Offset: 0x001563AC
		public void Simulate()
		{
			if (this.Cooldown < 1 || this._lastTick < 1)
			{
				return;
			}
			int num = Time.Now - this._lastTick;
			if (num >= this.Cooldown)
			{
				int num2 = num / this.Cooldown;
				this._lastTick += num2 * this.Cooldown;
				this._current = Math.Min(this.Max, this._current + num2);
			}
		}

		// Token: 0x04004868 RID: 18536
		public const string TreasureSpotDiggingGroup = "TreasureSpotDigging_Machine";

		// Token: 0x04004869 RID: 18537
		private int _current;

		// Token: 0x0400486A RID: 18538
		private int _lastTick;

		// Token: 0x0200089E RID: 2206
		public enum eSpotType
		{
			// Token: 0x0400486E RID: 18542
			Unknown,
			// Token: 0x0400486F RID: 18543
			Digging
		}
	}
}
