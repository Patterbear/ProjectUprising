using System;
using EB.Sparx;

// Token: 0x02000824 RID: 2084
public static class eMissionTypeExtensions
{
	// Token: 0x06003C6D RID: 15469 RVA: 0x0014D9C8 File Offset: 0x0014BBC8
	public static string GetMissionIcon(this eMissionType type, eFaction faction)
	{
		string str = "Bundles/UI/UI_Rewards/";
		string format = str + "icon_crewRunType_{0}.png";
		switch (type)
		{
		case eMissionType.Power_Up_XP:
			return string.Format(format, "powerUpXP");
		case eMissionType.Power_Up_Materials:
			return string.Format(format, "powerUpMaterials");
		case eMissionType.Evo_Materials:
			return string.Format(format, "evoSocketMaterials");
		case eMissionType.Spirit_Finder:
			return string.Format(format, "crewMemberFinder");
		case eMissionType.Gear_Finder:
			return string.Format(format, "gearFinder");
		case eMissionType.Gold_Finder:
			return string.Format(format, "creditFinder");
		case eMissionType.Consumable_Finder:
			return string.Format(format, "requisitionTicket");
		case eMissionType.FireShard_Finder:
			return string.Format(format, "medals");
		case eMissionType.WaterShard_Finder:
			return string.Format(format, "medals");
		case eMissionType.NatureShard_Finder:
			return string.Format(format, "medals");
		case eMissionType.VoidShard_Finder:
			return string.Format(format, "medals");
		case eMissionType.ArcaneShard_Finder:
			return string.Format(format, "medals");
		case eMissionType.Shard_Finder:
			switch (faction + 1)
			{
			case eFaction.CorellianTradeSpineShippingLeague:
				return str + "Icon_Currency_FactionIvax_01.png";
			case eFaction.RebelAlliance:
				return str + "Icon_Currency_FactionTradeSpine_01.png";
			case eFaction.NobleCourt:
				return str + "Icon_Currency_FactionRebel_01.png";
			case eFaction.Kouhun:
				return str + "Icon_Currency_FactionNobleCourt_01.png";
			case eFaction.GalacticEmpire:
				return str + "Icon_Currency_FactionKouhun_01.png";
			case eFaction.CodeEnd:
				return str + "Icon_Currency_FactionImperial_01.png";
			}
			return str + "Icon_Currency_Chromium.png";
		case eMissionType.CartelResource_Finder:
			return str + "Icon_Currency_CartelResources.png";
		case eMissionType.BattleRun:
			return string.Format(format, "victoryPoints");
		case eMissionType.Reputation_Finder:
			return faction.GetModel().symbolTexturePath.fileName;
		case eMissionType.ShipPart_Finder:
			return string.Format(format, "shipPartFinder");
		case eMissionType.ResistanceProgress_Finder:
			return string.Format(format, "victoryPoints");
		default:
			return string.Format(format, "Icon_AwardedItemUnknown");
		}
	}

	// Token: 0x06003C6E RID: 15470 RVA: 0x0014DB98 File Offset: 0x0014BD98
	public static string GetMissionTypeLabel(this eMissionType type)
	{
		return "ID_MISSIONTYPE_" + type.ToString();
	}

	// Token: 0x06003C6F RID: 15471 RVA: 0x0014DBB0 File Offset: 0x0014BDB0
	public static eStatType? GetStrongAgainstStat(this eMissionType type)
	{
		switch (type)
		{
		case eMissionType.Power_Up_XP:
			return new eStatType?(eStatType.StrongOnPowerUpXPMissions);
		case eMissionType.Power_Up_Materials:
			return new eStatType?(eStatType.StrongOnPowerUpMaterialMissions);
		case eMissionType.Evo_Materials:
			return new eStatType?(eStatType.StrongOnEvoMaterialMissions);
		case eMissionType.Spirit_Finder:
			return new eStatType?(eStatType.StrongOnSpiritFinderMissions);
		case eMissionType.Gear_Finder:
			return new eStatType?(eStatType.StrongOnGearFinderMissions);
		case eMissionType.Gold_Finder:
			return new eStatType?(eStatType.StrongOnGoldFinderMissions);
		case eMissionType.Consumable_Finder:
			return new eStatType?(eStatType.StrongOnConsumableFinderMissions);
		case eMissionType.FireShard_Finder:
			return new eStatType?(eStatType.StrongOnShardFinderMissions);
		case eMissionType.WaterShard_Finder:
			return new eStatType?(eStatType.StrongOnShardFinderMissions);
		case eMissionType.NatureShard_Finder:
			return new eStatType?(eStatType.StrongOnShardFinderMissions);
		case eMissionType.VoidShard_Finder:
			return new eStatType?(eStatType.StrongOnShardFinderMissions);
		case eMissionType.ArcaneShard_Finder:
			return new eStatType?(eStatType.StrongOnShardFinderMissions);
		case eMissionType.Shard_Finder:
			return new eStatType?(eStatType.StrongOnShardFinderMissions);
		case eMissionType.CartelResource_Finder:
			return new eStatType?(eStatType.StrongOnCartelMissions);
		case eMissionType.BattleRun:
			return new eStatType?(eStatType.StrongOnBattleRunMissions);
		case eMissionType.ShipPart_Finder:
			return new eStatType?(eStatType.StrongOnShipPartFinder);
		case eMissionType.ResistanceProgress_Finder:
			return new eStatType?(eStatType.StrongOnResistanceMissions);
		}
		return null;
	}
}
