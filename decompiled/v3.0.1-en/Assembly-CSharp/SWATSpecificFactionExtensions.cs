using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000554 RID: 1364
public static class SWATSpecificFactionExtensions
{
	// Token: 0x06002B6C RID: 11116 RVA: 0x000FE1DC File Offset: 0x000FC3DC
	public static eFaction? GetFaction(this RedeemerItem redeemer)
	{
		if (redeemer.GetPrizeType() == PrizeData.PrizeType.CharacterFactionRep)
		{
			string data = redeemer.Data;
			switch (data)
			{
			case "syndicate":
				return new eFaction?(eFaction.Syndicate);
			case "tradeleague":
				return new eFaction?(eFaction.CorellianTradeSpineShippingLeague);
			case "rebels":
				return new eFaction?(eFaction.RebelAlliance);
			case "nobles":
				return new eFaction?(eFaction.NobleCourt);
			case "kouhun":
				return new eFaction?(eFaction.Kouhun);
			case "empire":
				return new eFaction?(eFaction.GalacticEmpire);
			}
		}
		return null;
	}

	// Token: 0x06002B6D RID: 11117 RVA: 0x000FE2CC File Offset: 0x000FC4CC
	public static bool TryParseFaction(string text, out eFaction faction)
	{
		switch (text)
		{
		case "syndicate":
			faction = eFaction.Syndicate;
			return true;
		case "tradeleague":
			faction = eFaction.CorellianTradeSpineShippingLeague;
			return true;
		case "rebels":
			faction = eFaction.RebelAlliance;
			return true;
		case "nobles":
			faction = eFaction.NobleCourt;
			return true;
		case "kouhun":
			faction = eFaction.Kouhun;
			return true;
		case "empire":
			faction = eFaction.GalacticEmpire;
			return true;
		}
		faction = eFaction.Neutral;
		return false;
	}

	// Token: 0x06002B6E RID: 11118 RVA: 0x000FE398 File Offset: 0x000FC598
	public static string ToServerString(this eFaction faction)
	{
		switch (faction)
		{
		case eFaction.Syndicate:
			return "syndicate";
		case eFaction.CorellianTradeSpineShippingLeague:
			return "tradeleague";
		case eFaction.RebelAlliance:
			return "rebels";
		case eFaction.NobleCourt:
			return "nobles";
		case eFaction.Kouhun:
			return "kouhun";
		case eFaction.GalacticEmpire:
			return "empire";
		default:
			return string.Empty;
		}
	}

	// Token: 0x06002B6F RID: 11119 RVA: 0x000FE3F4 File Offset: 0x000FC5F4
	public static string GetSprite(this eFaction faction)
	{
		if (faction != eFaction.GalacticEmpire && faction.GetRank(eFactionDataTime.Current) == FusionGlobalSettingsFactionReputationData.eRankType.Undiscovered)
		{
			return "Icon_Help";
		}
		return faction.GetRawSprite();
	}

	// Token: 0x06002B70 RID: 11120 RVA: 0x000FE424 File Offset: 0x000FC624
	public static string GetRawSprite(this eFaction faction)
	{
		switch (faction)
		{
		case eFaction.Syndicate:
			return "SWK_Icon_Faction_RingSyndicate";
		case eFaction.CorellianTradeSpineShippingLeague:
			return "SWK_Icon_Faction_TradeSpineLeague";
		case eFaction.RebelAlliance:
			return "SWK_Icon_Faction_Rebel";
		case eFaction.NobleCourt:
			return "SWK_Icon_Faction_NobleCourt";
		case eFaction.Kouhun:
			return "SWK_Icon_Faction_Kouhun";
		case eFaction.GalacticEmpire:
			return "SWK_Icon_Imperial";
		default:
			return string.Empty;
		}
	}

	// Token: 0x06002B71 RID: 11121 RVA: 0x000FE480 File Offset: 0x000FC680
	public static string GetSalvageSprite(this eFaction faction)
	{
		switch (faction)
		{
		case eFaction.Syndicate:
			return "Icon_Salvage_Ivax";
		case eFaction.CorellianTradeSpineShippingLeague:
			return "Icon_Salvage_TradeSpine";
		case eFaction.RebelAlliance:
			return "Icon_Salvage_Rebel";
		case eFaction.NobleCourt:
			return "Icon_Salvage_NobleCourt";
		case eFaction.Kouhun:
			return "Icon_Salvage_Kouhun";
		case eFaction.GalacticEmpire:
			return "Icon_Salvage_Empire";
		default:
			return string.Empty;
		}
	}

	// Token: 0x06002B72 RID: 11122 RVA: 0x000FE4DC File Offset: 0x000FC6DC
	public static string GetRawTypeTexture(this eFaction faction)
	{
		switch (faction)
		{
		case eFaction.Syndicate:
			return "Bundles/UI/UI_Rewards/Icon_Faction_Ivax.png";
		case eFaction.CorellianTradeSpineShippingLeague:
			return "Bundles/UI/UI_Rewards/Icon_Faction_TradeSpine.png";
		case eFaction.RebelAlliance:
			return "Bundles/UI/UI_Rewards/Icon_Faction_Rebel.png";
		case eFaction.NobleCourt:
			return "Bundles/UI/UI_Rewards/Icon_Faction_NobleCourt.png";
		case eFaction.Kouhun:
			return "Bundles/UI/UI_Rewards/Icon_Faction_Kouhun.png";
		case eFaction.GalacticEmpire:
			return "Bundles/UI/UI_Rewards/Icon_Faction_Imperial.png";
		default:
			return string.Empty;
		}
	}

	// Token: 0x06002B73 RID: 11123 RVA: 0x000FE538 File Offset: 0x000FC738
	public static string GetRawRewardTexture(this eFaction faction)
	{
		switch (faction)
		{
		case eFaction.Syndicate:
			return "Bundles/UI/UI_Rewards/Icon_Reward_FRPIvax.png";
		case eFaction.CorellianTradeSpineShippingLeague:
			return "Bundles/UI/UI_Rewards/Icon_Reward_FRPTrade.png";
		case eFaction.RebelAlliance:
			return "Bundles/UI/UI_Rewards/Icon_Reward_FRPRebel.png";
		case eFaction.NobleCourt:
			return "Bundles/UI/UI_Rewards/Icon_Reward_FRPNoble.png";
		case eFaction.Kouhun:
			return "Bundles/UI/UI_Rewards/Icon_Reward_FRPKouhun.png";
		case eFaction.GalacticEmpire:
			return "Bundles/UI/UI_Rewards/Icon_Reward_FRPImperial.png";
		default:
			return string.Empty;
		}
	}

	// Token: 0x06002B74 RID: 11124 RVA: 0x000FE594 File Offset: 0x000FC794
	public static FactionModel GetModel(this eFaction faction)
	{
		return FactionCatalog.Instance.GetFactionModel(faction);
	}

	// Token: 0x06002B75 RID: 11125 RVA: 0x000FE5A4 File Offset: 0x000FC7A4
	public static string GetName(this eFaction faction)
	{
		switch (faction)
		{
		case eFaction.Syndicate:
			return "ID_FACTION_SYNDICATE";
		case eFaction.CorellianTradeSpineShippingLeague:
			return "ID_FACTION_TRADELEAGUE";
		case eFaction.RebelAlliance:
			return "ID_FACTION_REBELALLIANCE";
		case eFaction.NobleCourt:
			return "ID_FACTION_NOBLECOURT";
		case eFaction.Kouhun:
			return "ID_FACTION_KOUHUN";
		case eFaction.GalacticEmpire:
			return "ID_FACTION_GALACTICEMPIRE";
		default:
			return string.Empty;
		}
	}

	// Token: 0x06002B76 RID: 11126 RVA: 0x000FE600 File Offset: 0x000FC800
	public static string GetLeaderboardName(this eFaction faction, eFactionDataTime time)
	{
		switch (faction)
		{
		case eFaction.Syndicate:
			return (time != eFactionDataTime.Current) ? "factionRepMonthly_syndicate" : "factionRepDaily_syndicate";
		case eFaction.CorellianTradeSpineShippingLeague:
			return (time != eFactionDataTime.Current) ? "factionRepMonthly_tradeleague" : "factionRepDaily_tradeleague";
		case eFaction.RebelAlliance:
			return (time != eFactionDataTime.Current) ? "factionRepMonthly_rebels" : "factionRepDaily_rebels";
		case eFaction.NobleCourt:
			return (time != eFactionDataTime.Current) ? "factionRepMonthly_nobles" : "factionRepDaily_nobles";
		case eFaction.Kouhun:
			return (time != eFactionDataTime.Current) ? "factionRepMonthly_kouhun" : "factionRepDaily_kouhun";
		default:
			return "factionRepDaily_syndicate";
		}
	}

	// Token: 0x06002B77 RID: 11127 RVA: 0x000FE6A4 File Offset: 0x000FC8A4
	public static string GetLocalizedReputationRewardString(this eFaction faction)
	{
		switch (faction)
		{
		case eFaction.Syndicate:
			return GlobalStringData.GetLocalizedString("ID_FactionRep_Reward_Syndicate", true);
		case eFaction.CorellianTradeSpineShippingLeague:
			return GlobalStringData.GetLocalizedString("ID_FactionRep_Reward_Trade", true);
		case eFaction.RebelAlliance:
			return GlobalStringData.GetLocalizedString("ID_FactionRep_Reward_Rebel", true);
		case eFaction.NobleCourt:
			return GlobalStringData.GetLocalizedString("ID_FactionRep_Reward_Noble", true);
		case eFaction.Kouhun:
			return GlobalStringData.GetLocalizedString("ID_FactionRep_Reward_Kouhoun", true);
		case eFaction.GalacticEmpire:
			return GlobalStringData.GetLocalizedString("ID_FactionRep_Reward_Empire", true);
		default:
			return string.Empty;
		}
	}

	// Token: 0x06002B78 RID: 11128 RVA: 0x000FE724 File Offset: 0x000FC924
	public static string GetShardString(this eFaction faction, int level = 1)
	{
		level = Mathf.Clamp(level, 1, 3);
		string result = string.Empty;
		switch (faction)
		{
		case eFaction.Syndicate:
			result = "Currency/Syndicate/" + level;
			break;
		case eFaction.CorellianTradeSpineShippingLeague:
			result = "Currency/TradeSpine/" + level;
			break;
		case eFaction.RebelAlliance:
			result = "Currency/RebelAlliance/" + level;
			break;
		case eFaction.NobleCourt:
			result = "Currency/NobleCourt/" + level;
			break;
		case eFaction.Kouhun:
			result = "Currency/Kouhun/" + level;
			break;
		case eFaction.GalacticEmpire:
			result = "Currency/Imperial/" + level;
			break;
		}
		return result;
	}

	// Token: 0x06002B79 RID: 11129 RVA: 0x000FE7EC File Offset: 0x000FC9EC
	public static string GetMedalsShardString(this eFaction faction, int level = 1)
	{
		level = Mathf.Clamp(level, 1, 2);
		switch (faction)
		{
		case eFaction.Syndicate:
			return "Currency/Medals/Syndicate/" + level;
		case eFaction.CorellianTradeSpineShippingLeague:
			return "Currency/Medals/TradeSpine/" + level;
		case eFaction.RebelAlliance:
			return "Currency/Medals/Rebel/" + level;
		case eFaction.NobleCourt:
			return "Currency/Medals/NobleCourt/" + level;
		case eFaction.Kouhun:
			return "Currency/Medals/Kouhun/" + level;
		case eFaction.GalacticEmpire:
			return "Currency/Medals/Imperial/" + level;
		default:
			return string.Empty;
		}
	}

	// Token: 0x06002B7A RID: 11130 RVA: 0x000FE894 File Offset: 0x000FCA94
	public static bool TryParseFactionReputationRank(string factionName, out FusionGlobalSettingsFactionReputationData.eRankType rank)
	{
		factionName = factionName.ToLower();
		string text = factionName;
		switch (text)
		{
		case "member":
			rank = FusionGlobalSettingsFactionReputationData.eRankType.Tier1;
			return true;
		case "warrior":
			rank = FusionGlobalSettingsFactionReputationData.eRankType.Tier2;
			return true;
		case "hero":
			rank = FusionGlobalSettingsFactionReputationData.eRankType.Tier3;
			return true;
		case "champion":
			rank = FusionGlobalSettingsFactionReputationData.eRankType.Tier4;
			return true;
		case "paragon":
			rank = FusionGlobalSettingsFactionReputationData.eRankType.Tier5;
			return true;
		}
		rank = FusionGlobalSettingsFactionReputationData.eRankType.Joined;
		return false;
	}

	// Token: 0x06002B7B RID: 11131 RVA: 0x000FE954 File Offset: 0x000FCB54
	public static Color GetColor(this FusionGlobalSettingsFactionReputationData.eRankType rank)
	{
		switch (rank)
		{
		case FusionGlobalSettingsFactionReputationData.eRankType.Tier1:
			return GlobalUIData.Instance.recruitRewardColor;
		case FusionGlobalSettingsFactionReputationData.eRankType.Tier2:
			return GlobalUIData.Instance.lieutenantRewardColor;
		case FusionGlobalSettingsFactionReputationData.eRankType.Tier3:
			return GlobalUIData.Instance.captainRewardColor;
		case FusionGlobalSettingsFactionReputationData.eRankType.Tier4:
			return GlobalUIData.Instance.commanderRewardColor;
		case FusionGlobalSettingsFactionReputationData.eRankType.Tier5:
			return GlobalUIData.Instance.generalRewardColor;
		default:
			return GlobalUIData.Instance.recruitRewardColor;
		}
	}

	// Token: 0x06002B7C RID: 11132 RVA: 0x000FE9C8 File Offset: 0x000FCBC8
	public static string GetIcon(this FusionGlobalSettingsFactionReputationData.eRankType rank)
	{
		switch (rank)
		{
		case FusionGlobalSettingsFactionReputationData.eRankType.Tier1:
			return "Bundles/UI/UI_Rewards/Icon_FactionRank_0.png";
		case FusionGlobalSettingsFactionReputationData.eRankType.Tier2:
			return "Bundles/UI/UI_Rewards/Icon_FactionRank_1.png";
		case FusionGlobalSettingsFactionReputationData.eRankType.Tier3:
			return "Bundles/UI/UI_Rewards/Icon_FactionRank_3.png";
		case FusionGlobalSettingsFactionReputationData.eRankType.Tier4:
			return "Bundles/UI/UI_Rewards/Icon_FactionRank_2.png";
		case FusionGlobalSettingsFactionReputationData.eRankType.Tier5:
			return "Bundles/UI/UI_Rewards/Icon_FactionRank_4.png";
		default:
			return string.Empty;
		}
	}

	// Token: 0x040034F8 RID: 13560
	public static eFaction[] kPlayerFacingFactions = new eFaction[]
	{
		eFaction.Syndicate,
		eFaction.CorellianTradeSpineShippingLeague,
		eFaction.RebelAlliance,
		eFaction.NobleCourt,
		eFaction.Kouhun
	};
}
