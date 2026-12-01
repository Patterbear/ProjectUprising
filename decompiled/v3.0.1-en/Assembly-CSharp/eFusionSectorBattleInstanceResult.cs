using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x020007A9 RID: 1961
public static class eFusionSectorBattleInstanceResult
{
	// Token: 0x060038F8 RID: 14584 RVA: 0x00141738 File Offset: 0x0013F938
	public static string GetLocalizedName(this EB.Sparx.eFusionSectorBattleInstanceResult result)
	{
		string key = "ID_UI_DEFEAT";
		switch (result)
		{
		case EB.Sparx.eFusionSectorBattleInstanceResult.Victory:
			key = "ID_UI_VICTORY";
			break;
		case EB.Sparx.eFusionSectorBattleInstanceResult.StrongVictory:
			key = "ID_UI_STRONGVICTORY";
			break;
		case EB.Sparx.eFusionSectorBattleInstanceResult.OverwhelmingVictory:
			key = "ID_UI_OVERWHELMINGVICTORY";
			break;
		}
		return GlobalStringData.GetLocalizedString(key, true);
	}

	// Token: 0x060038F9 RID: 14585 RVA: 0x00141790 File Offset: 0x0013F990
	public static EB.Sparx.eFusionSectorBattleInstanceResult GetBattleResult(this FusionSectorBattleInstance battle, bool nextTier = false)
	{
		if (battle.VictoryPoints < battle.VictoryPointsRequired)
		{
			return (!nextTier) ? EB.Sparx.eFusionSectorBattleInstanceResult.Defeat : EB.Sparx.eFusionSectorBattleInstanceResult.Victory;
		}
		if (battle.VictoryPoints < battle.StrongVictoryPointsRequired)
		{
			return (!nextTier) ? EB.Sparx.eFusionSectorBattleInstanceResult.Victory : EB.Sparx.eFusionSectorBattleInstanceResult.StrongVictory;
		}
		if (battle.VictoryPoints < battle.OverwhelmingVictoryPointsRequired)
		{
			return (!nextTier) ? EB.Sparx.eFusionSectorBattleInstanceResult.StrongVictory : EB.Sparx.eFusionSectorBattleInstanceResult.OverwhelmingVictory;
		}
		return EB.Sparx.eFusionSectorBattleInstanceResult.OverwhelmingVictory;
	}

	// Token: 0x060038FA RID: 14586 RVA: 0x001417FC File Offset: 0x0013F9FC
	public static float GetPercentResultCompleted(this FusionSectorBattleInstance battle)
	{
		if (battle.VictoryPoints < battle.VictoryPointsRequired)
		{
			return (float)battle.VictoryPoints / (float)battle.VictoryPointsRequired;
		}
		if (battle.VictoryPoints < battle.StrongVictoryPointsRequired)
		{
			return (float)(battle.VictoryPoints - battle.VictoryPointsRequired) / (float)(battle.StrongVictoryPointsRequired - battle.VictoryPointsRequired);
		}
		if (battle.VictoryPoints < battle.OverwhelmingVictoryPointsRequired)
		{
			return (float)(battle.VictoryPoints - battle.StrongVictoryPointsRequired) / (float)(battle.OverwhelmingVictoryPointsRequired - battle.StrongVictoryPointsRequired);
		}
		return 1f;
	}

	// Token: 0x060038FB RID: 14587 RVA: 0x00141890 File Offset: 0x0013FA90
	public static long GetPointsRequiredForNextResult(this FusionSectorBattleInstance battle)
	{
		switch (battle.GetBattleResult(false))
		{
		case EB.Sparx.eFusionSectorBattleInstanceResult.Defeat:
			return battle.VictoryPointsRequired;
		case EB.Sparx.eFusionSectorBattleInstanceResult.Victory:
			return battle.StrongVictoryPointsRequired;
		case EB.Sparx.eFusionSectorBattleInstanceResult.StrongVictory:
			return battle.OverwhelmingVictoryPointsRequired;
		default:
			return battle.OverwhelmingVictoryPointsRequired;
		}
	}

	// Token: 0x060038FC RID: 14588 RVA: 0x001418D8 File Offset: 0x0013FAD8
	public static eFusionSectorBattleRank GetRankBracket(this FusionSectorBattleInstance battle, int rank)
	{
		if (rank == -1)
		{
			return eFusionSectorBattleRank.Unranked;
		}
		EB.Sparx.eFusionSectorBattleInstanceResult battleResult = battle.GetBattleResult(false);
		Dictionary<eFusionSectorBattleRank, FusionSectorBattleRankReward> rewards = battleResult.GetRewards(battle);
		foreach (eFusionSectorBattleRank eFusionSectorBattleRank in rewards.Keys)
		{
			if ((long)rank >= (long)((ulong)rewards[eFusionSectorBattleRank].RankMin) && (long)rank <= (long)((ulong)rewards[eFusionSectorBattleRank].RankMax))
			{
				return eFusionSectorBattleRank;
			}
		}
		return eFusionSectorBattleRank.Unranked;
	}

	// Token: 0x060038FD RID: 14589 RVA: 0x00141984 File Offset: 0x0013FB84
	public static FusionSectorBattleCartelRankReward GetInfluenceRewards(this FusionSectorBattleInstance battle, int rank)
	{
		if (rank == -1)
		{
			return FusionSectorBattleCartelRankReward.NoInfluence;
		}
		EB.Sparx.eFusionSectorBattleInstanceResult battleResult = battle.GetBattleResult(false);
		Dictionary<eFusionSectorBattleCartelInfluenceLevel, FusionSectorBattleCartelRankReward> cartelRewards = battleResult.GetCartelRewards(battle);
		foreach (eFusionSectorBattleCartelInfluenceLevel key in cartelRewards.Keys)
		{
			if ((long)rank >= (long)((ulong)cartelRewards[key].RankMin) && (long)rank <= (long)((ulong)cartelRewards[key].RankMax))
			{
				return cartelRewards[key];
			}
		}
		return FusionSectorBattleCartelRankReward.NoInfluence;
	}

	// Token: 0x060038FE RID: 14590 RVA: 0x00141A40 File Offset: 0x0013FC40
	public static int GetCurrentFreedomRatingChange(this FusionSectorBattleInstance battle)
	{
		switch (battle.GetBattleResult(false))
		{
		case EB.Sparx.eFusionSectorBattleInstanceResult.Defeat:
			return battle.DefeatFreedomRatingChange;
		case EB.Sparx.eFusionSectorBattleInstanceResult.Victory:
			return battle.VictoryFreedomRatingChange;
		case EB.Sparx.eFusionSectorBattleInstanceResult.StrongVictory:
			return battle.StrongVictoryFreedomRatingChange;
		case EB.Sparx.eFusionSectorBattleInstanceResult.OverwhelmingVictory:
			return battle.OverwhelmingVictoryFreedomRatingChange;
		default:
			return -1;
		}
	}

	// Token: 0x060038FF RID: 14591 RVA: 0x00141A90 File Offset: 0x0013FC90
	public static int GetNextMilestonePoints(this FusionSectorBattleInstance battle, FusionSectorBattleParticipant participant, out int level)
	{
		level = 0;
		for (int i = 0; i < battle.MileStoneRewardRedemptions.Count; i++)
		{
			if (participant.VictoryPoints < battle.MileStoneRewardRedemptions[i].milestone || i == battle.MileStoneRewardRedemptions.Count - 1)
			{
				level = i;
				return battle.MileStoneRewardRedemptions[i].milestone;
			}
		}
		return -1;
	}

	// Token: 0x06003900 RID: 14592 RVA: 0x00141B04 File Offset: 0x0013FD04
	public static FusionSectorBattleRankReward GetRewardsForResultAndTier(this FusionSectorBattleInstance battle, EB.Sparx.eFusionSectorBattleInstanceResult result, eFusionSectorBattleRank rank)
	{
		Dictionary<eFusionSectorBattleRank, FusionSectorBattleRankReward> rewards = result.GetRewards(battle);
		FusionSectorBattleRankReward result2 = null;
		if (rewards != null)
		{
			rewards.TryGetValue(rank, out result2);
		}
		return result2;
	}

	// Token: 0x06003901 RID: 14593 RVA: 0x00141B2C File Offset: 0x0013FD2C
	public static Dictionary<eFusionSectorBattleRank, FusionSectorBattleRankReward> GetRewards(this EB.Sparx.eFusionSectorBattleInstanceResult result, FusionSectorBattleInstance battle)
	{
		switch (result)
		{
		case EB.Sparx.eFusionSectorBattleInstanceResult.Defeat:
			return battle.DefeatRankRewards;
		case EB.Sparx.eFusionSectorBattleInstanceResult.Victory:
			return battle.VictoryRankRewards;
		case EB.Sparx.eFusionSectorBattleInstanceResult.StrongVictory:
			return battle.StrongVictoryRankRewards;
		case EB.Sparx.eFusionSectorBattleInstanceResult.OverwhelmingVictory:
			return battle.OverwhelmingVictoryRankRewards;
		default:
			return null;
		}
	}

	// Token: 0x06003902 RID: 14594 RVA: 0x00141B74 File Offset: 0x0013FD74
	public static Dictionary<eFusionSectorBattleCartelInfluenceLevel, FusionSectorBattleCartelRankReward> GetCartelRewards(this EB.Sparx.eFusionSectorBattleInstanceResult result, FusionSectorBattleInstance battle)
	{
		switch (result)
		{
		case EB.Sparx.eFusionSectorBattleInstanceResult.Defeat:
			return battle.DefeatCartelRankRewards;
		case EB.Sparx.eFusionSectorBattleInstanceResult.Victory:
			return battle.VictoryCartelRankRewards;
		case EB.Sparx.eFusionSectorBattleInstanceResult.StrongVictory:
			return battle.StrongVictoryCartelRankRewards;
		case EB.Sparx.eFusionSectorBattleInstanceResult.OverwhelmingVictory:
			return battle.OverwhelmingVictoryCartelRankRewards;
		default:
			return null;
		}
	}

	// Token: 0x06003903 RID: 14595 RVA: 0x00141BBC File Offset: 0x0013FDBC
	public static string GetLocalizedName(this eFusionSectorBattleRank rank)
	{
		string text = string.Empty;
		switch (rank + 1)
		{
		case eFusionSectorBattleRank.Recruit:
			text = "ID_UI_UNRANKED";
			break;
		case eFusionSectorBattleRank.Lieutenant:
			text = "ID_UI_BATTLERANK_RECRUIT";
			break;
		case eFusionSectorBattleRank.Captain:
			text = "ID_UI_BATTLERANK_LIEUTENANT";
			break;
		case eFusionSectorBattleRank.Commander:
			text = "ID_UI_BATTLERANK_CAPTAIN";
			break;
		case eFusionSectorBattleRank.General:
			text = "ID_UI_BATTLERANK_COMMANDER";
			break;
		case (eFusionSectorBattleRank)5:
			text = "ID_UI_BATTLERANK_GENERAL";
			break;
		}
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		return GlobalStringData.GetLocalizedString(text, true);
	}

	// Token: 0x06003904 RID: 14596 RVA: 0x00141C4C File Offset: 0x0013FE4C
	public static Color GetColor(this eFusionSectorBattleRank rank)
	{
		switch (rank)
		{
		case eFusionSectorBattleRank.Lieutenant:
			return GlobalUIData.Instance.lieutenantRewardColor;
		case eFusionSectorBattleRank.Captain:
			return GlobalUIData.Instance.captainRewardColor;
		case eFusionSectorBattleRank.Commander:
			return GlobalUIData.Instance.commanderRewardColor;
		case eFusionSectorBattleRank.General:
			return GlobalUIData.Instance.generalRewardColor;
		default:
			return GlobalUIData.Instance.recruitRewardColor;
		}
	}
}
