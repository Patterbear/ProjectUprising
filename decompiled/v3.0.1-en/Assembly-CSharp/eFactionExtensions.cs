using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200054F RID: 1359
public static class eFactionExtensions
{
	// Token: 0x06002B54 RID: 11092 RVA: 0x000FDA58 File Offset: 0x000FBC58
	public static string GetLocalizedName(this eFaction faction)
	{
		FactionModel factionModel = FactionCatalog.Instance.GetFactionModel(faction);
		if (factionModel != null)
		{
			return GlobalStringData.GetLocalizedString(factionModel.factionName, true);
		}
		return string.Empty;
	}

	// Token: 0x06002B55 RID: 11093 RVA: 0x000FDA8C File Offset: 0x000FBC8C
	public static string GetLocalizedDescription(this eFaction faction)
	{
		FactionModel factionModel = FactionCatalog.Instance.GetFactionModel(faction);
		if (factionModel != null)
		{
			return GlobalStringData.GetLocalizedString(factionModel.factionDescription, true);
		}
		return string.Empty;
	}

	// Token: 0x06002B56 RID: 11094 RVA: 0x000FDAC0 File Offset: 0x000FBCC0
	public static Color GetColor(this eFaction faction)
	{
		FactionModel factionModel = FactionCatalog.Instance.GetFactionModel(faction);
		if (factionModel != null)
		{
			return factionModel.color;
		}
		return default(Color);
	}

	// Token: 0x06002B57 RID: 11095 RVA: 0x000FDAF0 File Offset: 0x000FBCF0
	public static string GetTexturePath(this eFaction faction)
	{
		FactionModel factionModel = FactionCatalog.Instance.GetFactionModel(faction);
		if (factionModel != null)
		{
			return factionModel.symbolTexturePath.fileName;
		}
		return string.Empty;
	}

	// Token: 0x06002B58 RID: 11096 RVA: 0x000FDB20 File Offset: 0x000FBD20
	public static CharacterModel GetLeader(this eFaction faction)
	{
		FactionModel factionModel = FactionCatalog.Instance.GetFactionModel(faction);
		if (factionModel != null)
		{
			return factionModel.leader;
		}
		return null;
	}

	// Token: 0x06002B59 RID: 11097 RVA: 0x000FDB48 File Offset: 0x000FBD48
	public static string GetLocalizedRankName(this eFaction faction, FusionGlobalSettingsFactionReputationData.eRankType rank)
	{
		int num = rank - FusionGlobalSettingsFactionReputationData.eRankType.Tier1;
		string key;
		if (num >= 0)
		{
			key = FactionCatalog.Instance.GetFactionModel(faction).tierNames[num];
		}
		else
		{
			switch (rank + 1)
			{
			case FusionGlobalSettingsFactionReputationData.eRankType.Joined:
				key = "ID_FACTION_RANK_UNDISCOVERED";
				break;
			case FusionGlobalSettingsFactionReputationData.eRankType.Known:
				key = "ID_FACTION_RANK_JOINED";
				break;
			case FusionGlobalSettingsFactionReputationData.eRankType.Accepted:
				key = "ID_FACTION_RANK_KNOWN";
				break;
			case FusionGlobalSettingsFactionReputationData.eRankType.Trusted:
				key = "ID_FACTION_RANK_ACCEPTED";
				break;
			case FusionGlobalSettingsFactionReputationData.eRankType.Tier1:
				key = "ID_FACTION_RANK_TRUSTED";
				break;
			default:
				key = "ID_FACTION_RANK_UNRANKED";
				break;
			}
		}
		return GlobalStringData.GetLocalizedString(key, true);
	}

	// Token: 0x06002B5A RID: 11098 RVA: 0x000FDBE8 File Offset: 0x000FBDE8
	public static bool IsActualFaction(this eFaction faction)
	{
		return faction != eFaction.Neutral && faction != eFaction.CodeEnd;
	}

	// Token: 0x06002B5B RID: 11099 RVA: 0x000FDBFC File Offset: 0x000FBDFC
	public static bool IsPrimaryFaction(this eFaction faction)
	{
		CharacterRecord currentRecord = GameUtils.GetCurrentRecord();
		return currentRecord != null && currentRecord.ReputationRecord.PrimaryFaction == faction;
	}

	// Token: 0x06002B5C RID: 11100 RVA: 0x000FDC28 File Offset: 0x000FBE28
	public static bool CanSetAsPrimaryFaction(this eFaction faction)
	{
		if (faction.GetRank(eFactionDataTime.Current) == FusionGlobalSettingsFactionReputationData.eRankType.Undiscovered)
		{
			return false;
		}
		FusionGlobalSettingsFactionReputationData factionReputation = Hub.Instance.GetManager<FusionGlobalSettingsManager>().Settings.FactionReputation;
		if (factionReputation != null)
		{
			List<EB.Sparx.Condition> list = null;
			factionReputation.PrimaryFactionCharacterConditions.TryGetValue(faction.ToServerString(), out list);
			if (list != null)
			{
				return ServerConditionTests.AreCharacterConditionsMet(list);
			}
		}
		return false;
	}

	// Token: 0x06002B5D RID: 11101 RVA: 0x000FDC84 File Offset: 0x000FBE84
	public static bool IsNewPrimaryFaction(this eFaction faction)
	{
		CharacterRecord currentRecord = GameUtils.GetCurrentRecord();
		return currentRecord != null && faction.CanSetAsPrimaryFaction() && !currentRecord.ProgressFlagsRecord.seenPrimaryFactions.Contains(faction);
	}

	// Token: 0x06002B5E RID: 11102 RVA: 0x000FDCC4 File Offset: 0x000FBEC4
	public static int GetReputation(this eFaction faction, eFactionDataTime time = eFactionDataTime.Current)
	{
		CharacterRecord currentRecord = GameUtils.GetCurrentRecord();
		if (currentRecord != null)
		{
			return currentRecord.ReputationRecord.GetReputation(faction, time);
		}
		return 0;
	}

	// Token: 0x06002B5F RID: 11103 RVA: 0x000FDCEC File Offset: 0x000FBEEC
	public static int GetLeaderboardRank(this eFaction faction, eFactionDataTime time = eFactionDataTime.Current)
	{
		CharacterRecord currentRecord = GameUtils.GetCurrentRecord();
		if (currentRecord != null)
		{
			return currentRecord.ReputationRecord.GetRank(faction, time);
		}
		return -1;
	}

	// Token: 0x06002B60 RID: 11104 RVA: 0x000FDD14 File Offset: 0x000FBF14
	public static bool IsLeaderboardProcessed(this eFactionDataTime time)
	{
		CharacterRecordEntryProgressFlags progressFlagsRecord = CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord;
		return (time != eFactionDataTime.Current) ? (time != eFactionDataTime.LastMonth || progressFlagsRecord.areMonthlyRanksProcessed) : progressFlagsRecord.areDailyRanksProcessed;
	}

	// Token: 0x06002B61 RID: 11105 RVA: 0x000FDD58 File Offset: 0x000FBF58
	public static FusionGlobalSettingsFactionReputationData.eRankType GetRank(this eFaction faction, eFactionDataTime time = eFactionDataTime.Current)
	{
		if (eFactionExtensions._globalSettingsManager == null)
		{
			eFactionExtensions._globalSettingsManager = Hub.Instance.GetManager<FusionGlobalSettingsManager>();
		}
		return eFactionExtensions._globalSettingsManager.Settings.FactionReputation.GetRank(faction.GetReputation(time), faction.GetLeaderboardRank(time));
	}

	// Token: 0x06002B62 RID: 11106 RVA: 0x000FDDA0 File Offset: 0x000FBFA0
	public static int GetNextRankThreshold(this FusionGlobalSettingsFactionReputationData.eRankType rank)
	{
		if (eFactionExtensions._globalSettingsManager == null)
		{
			eFactionExtensions._globalSettingsManager = Hub.Instance.GetManager<FusionGlobalSettingsManager>();
		}
		for (int i = 0; i < eFactionExtensions._globalSettingsManager.Settings.FactionReputation.RankRequirements.Count; i++)
		{
			if (eFactionExtensions._globalSettingsManager.Settings.FactionReputation.RankRequirements[i].Rank == rank + 1 && eFactionExtensions._globalSettingsManager.Settings.FactionReputation.RankRequirements[i].Entries[0].type == FusionGlobalSettingsFactionReputationData.eRequirementType.Point)
			{
				return eFactionExtensions._globalSettingsManager.Settings.FactionReputation.RankRequirements[i].Entries[0].value;
			}
		}
		return -1;
	}

	// Token: 0x06002B63 RID: 11107 RVA: 0x000FDE74 File Offset: 0x000FC074
	public static void ShowRankUpModal(this eFaction faction, FusionGlobalSettingsFactionReputationData.eRankType rank, UIModalModel.OnButtonClick callback = null)
	{
		UIModalModel factionModal = faction.GetFactionModal();
		string key;
		if (rank == FusionGlobalSettingsFactionReputationData.eRankType.Unknown)
		{
			factionModal.textTitle = "ID_UI_FACTION_RANKNOTYETPROCESSED_TITLE";
			key = "ID_UI_FACTION_RANKNOTYETPROCESSED_BODY";
			factionModal.visualStyle = eModalVisualStyle.ConfirmationWithIcon;
		}
		else if (rank >= FusionGlobalSettingsFactionReputationData.eRankType.Tier1)
		{
			factionModal.textTitle = "ID_UI_FACTION_RANKCHANGE_TITLE";
			key = "ID_UI_FACTION_RANKCHANGE_BODY";
			factionModal.visualStyle = eModalVisualStyle.ConfirmationWithIcon;
		}
		else
		{
			factionModal.textTitle = "ID_UI_FACTION_RANKUP_TITLE";
			key = "ID_UI_FACTION_RANKUP_BODY";
			factionModal.visualStyle = eModalVisualStyle.ConfirmationWithWings;
		}
		factionModal.action = callback;
		factionModal.PreLocalizedTextBody = string.Format(GlobalStringData.GetLocalizedString(key, true), faction.GetLocalizedRankName(rank), faction.GetLocalizedName());
		factionModal.CreateAndShow();
	}

	// Token: 0x06002B64 RID: 11108 RVA: 0x000FDF1C File Offset: 0x000FC11C
	public static void ShowFactionDetails(this eFaction faction)
	{
		UIModalModel factionModal = faction.GetFactionModal();
		factionModal.textTitle = "ID_UI_FACTION_DETAILS";
		factionModal.visualStyle = eModalVisualStyle.ConfirmationWithIcon;
		factionModal.PreLocalizedTextBody = faction.GetLocalizedDescription();
		factionModal.CreateAndShow();
	}

	// Token: 0x06002B65 RID: 11109 RVA: 0x000FDF58 File Offset: 0x000FC158
	private static UIModalModel GetFactionModal(this eFaction faction)
	{
		return new UIModalModel
		{
			iconTexture = faction.GetTexturePath(),
			iconSprite = faction.GetSprite()
		};
	}

	// Token: 0x040034E2 RID: 13538
	private static FusionGlobalSettingsManager _globalSettingsManager;
}
