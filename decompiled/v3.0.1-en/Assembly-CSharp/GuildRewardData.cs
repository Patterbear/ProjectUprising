using System;
using System.Collections;
using EB.Sparx;

// Token: 0x020009AC RID: 2476
public class GuildRewardData
{
	// Token: 0x06004B17 RID: 19223 RVA: 0x00183330 File Offset: 0x00181530
	public GuildRewardData(int rankRequired, bool isUnlocked, GuildRewardData.eBuffType buffType, float buffAmount)
	{
		this.RankRequired = rankRequired;
		this.IsUnlocked = isUnlocked;
		this.BuffType = buffType;
		this.BuffAmount = buffAmount;
	}

	// Token: 0x06004B18 RID: 19224 RVA: 0x00183360 File Offset: 0x00181560
	public GuildRewardData(int rankIndex, GuildRankCurveData previous, GuildRankCurveData current, int currentRank)
	{
		this.RankRequired = rankIndex;
		this.IsUnlocked = (currentRank >= this.RankRequired);
		if (previous == null)
		{
			previous = new GuildRankCurveData(new Hashtable());
		}
		float num = (float)(current.UltimateChargerBoost - previous.UltimateChargerBoost);
		float num2 = (float)(current.SellBoost - previous.SellBoost);
		float num3 = (float)(current.GoldBoost - previous.GoldBoost);
		float num4 = (float)(current.SpiritXpBoost - previous.SpiritXpBoost);
		float num5 = (float)(current.MagicFindBoost - previous.MagicFindBoost);
		if (num > 0f)
		{
			this.BuffType = GuildRewardData.eBuffType.UltimateCharger;
			this.BuffAmount = num;
		}
		else if (num2 > 0f)
		{
			this.BuffType = GuildRewardData.eBuffType.Sell;
			this.BuffAmount = num2;
		}
		else if (num3 > 0f)
		{
			this.BuffType = GuildRewardData.eBuffType.GoldCollected;
			this.BuffAmount = num3;
		}
		else if (num4 > 0f)
		{
			this.BuffType = GuildRewardData.eBuffType.SpiritXP;
			this.BuffAmount = num4;
		}
		else if (num5 > 0f)
		{
			this.BuffType = GuildRewardData.eBuffType.ItemMagicFind;
			this.BuffAmount = num5;
		}
	}

	// Token: 0x17000C56 RID: 3158
	// (get) Token: 0x06004B19 RID: 19225 RVA: 0x00183480 File Offset: 0x00181680
	// (set) Token: 0x06004B1A RID: 19226 RVA: 0x00183488 File Offset: 0x00181688
	public int RankRequired { get; set; }

	// Token: 0x17000C57 RID: 3159
	// (get) Token: 0x06004B1B RID: 19227 RVA: 0x00183494 File Offset: 0x00181694
	// (set) Token: 0x06004B1C RID: 19228 RVA: 0x0018349C File Offset: 0x0018169C
	public bool IsUnlocked { get; set; }

	// Token: 0x17000C58 RID: 3160
	// (get) Token: 0x06004B1D RID: 19229 RVA: 0x001834A8 File Offset: 0x001816A8
	// (set) Token: 0x06004B1E RID: 19230 RVA: 0x001834B0 File Offset: 0x001816B0
	public GuildRewardData.eBuffType BuffType { get; set; }

	// Token: 0x17000C59 RID: 3161
	// (get) Token: 0x06004B1F RID: 19231 RVA: 0x001834BC File Offset: 0x001816BC
	// (set) Token: 0x06004B20 RID: 19232 RVA: 0x001834C4 File Offset: 0x001816C4
	public float BuffAmount { get; set; }

	// Token: 0x020009AD RID: 2477
	public enum eBuffType
	{
		// Token: 0x0400500B RID: 20491
		Sell,
		// Token: 0x0400500C RID: 20492
		UltimateCharger,
		// Token: 0x0400500D RID: 20493
		GoldCollected,
		// Token: 0x0400500E RID: 20494
		SpiritXP,
		// Token: 0x0400500F RID: 20495
		ItemMagicFind
	}
}
