using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200086D RID: 2157
	public class PrizeData
	{
		// Token: 0x06003F16 RID: 16150 RVA: 0x001529F8 File Offset: 0x00150BF8
		public PrizeData(Hashtable data)
		{
			this.PrizeId = Dot.String("_id", data, string.Empty);
			this.IsClaimed = Dot.Bool("claimed", data, false);
			this.ItemInfo = Dot.Object("item", data, null);
			this.Data = Dot.String("n", this.ItemInfo, string.Empty);
			this.Quantity = Dot.Integer("q", this.ItemInfo, 0);
			try
			{
				this.Type = PrizeData.TypeFromString(Dot.String("t", this.ItemInfo, string.Empty), this.Data);
			}
			catch (Exception)
			{
				this.Type = PrizeData.PrizeType.Unknown;
			}
		}

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x06003F17 RID: 16151 RVA: 0x00152ACC File Offset: 0x00150CCC
		// (set) Token: 0x06003F18 RID: 16152 RVA: 0x00152AD4 File Offset: 0x00150CD4
		public string PrizeId { get; set; }

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x06003F19 RID: 16153 RVA: 0x00152AE0 File Offset: 0x00150CE0
		// (set) Token: 0x06003F1A RID: 16154 RVA: 0x00152AE8 File Offset: 0x00150CE8
		public bool IsClaimed { get; set; }

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x06003F1B RID: 16155 RVA: 0x00152AF4 File Offset: 0x00150CF4
		// (set) Token: 0x06003F1C RID: 16156 RVA: 0x00152AFC File Offset: 0x00150CFC
		public PrizeData.PrizeType Type { get; set; }

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x06003F1D RID: 16157 RVA: 0x00152B08 File Offset: 0x00150D08
		// (set) Token: 0x06003F1E RID: 16158 RVA: 0x00152B10 File Offset: 0x00150D10
		public int Quantity { get; set; }

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x06003F1F RID: 16159 RVA: 0x00152B1C File Offset: 0x00150D1C
		// (set) Token: 0x06003F20 RID: 16160 RVA: 0x00152B24 File Offset: 0x00150D24
		public string Data { get; set; }

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x06003F21 RID: 16161 RVA: 0x00152B30 File Offset: 0x00150D30
		// (set) Token: 0x06003F22 RID: 16162 RVA: 0x00152B38 File Offset: 0x00150D38
		public Hashtable ItemInfo { get; set; }

		// Token: 0x06003F23 RID: 16163 RVA: 0x00152B44 File Offset: 0x00150D44
		public string GetLocalizedName()
		{
			GearModel gear = this.GetGear();
			if (gear != null)
			{
				return string.Format("{0} {1}", this.Quantity, GlobalStringData.GetLocalizedString(gear.DisplayName, true));
			}
			return this.Type.GetLocalizedPrizeName(this.Quantity);
		}

		// Token: 0x06003F24 RID: 16164 RVA: 0x00152B98 File Offset: 0x00150D98
		public GearModel GetGear()
		{
			if (this.Type == PrizeData.PrizeType.CharacterSpirit)
			{
				return SpiritCatalog.Instance.GetModel(this.Data);
			}
			if (this.Type == PrizeData.PrizeType.CharacterEquipment)
			{
				return ItemCatalog.Instance.GetModel(this.Data);
			}
			return null;
		}

		// Token: 0x06003F25 RID: 16165 RVA: 0x00152BE0 File Offset: 0x00150DE0
		public RedeemerItem ToRedeemer()
		{
			return new RedeemerItem(this.ItemInfo);
		}

		// Token: 0x06003F26 RID: 16166 RVA: 0x00152BF0 File Offset: 0x00150DF0
		public static PrizeData.PrizeType TypeFromString(string typeString, string dataString)
		{
			if (string.IsNullOrEmpty(typeString))
			{
				return PrizeData.PrizeType.Unknown;
			}
			switch (typeString)
			{
			case "res":
				return (!string.IsNullOrEmpty(dataString)) ? PrizeData.TypeFromString(dataString, null) : PrizeData.PrizeType.Unknown;
			case "hc":
			case "adminmailprizemoonstone":
			case "treasurespotmoonstone":
				return PrizeData.PrizeType.HardCurrency;
			case "sc":
			case "adminprizesocialcurrency":
			case "treasurespotsocialcurrency":
				return PrizeData.PrizeType.SocialCurrency;
			case "charactergold":
			case "adminprizegold":
			case "treasurespotgold":
				return PrizeData.PrizeType.CharacterGold;
			case "characterstamina":
				return PrizeData.PrizeType.CharacterStamina;
			case "adminmailprizestamp":
			case "stamp":
			case "treasurespotstamp":
				return PrizeData.PrizeType.Stamp;
			case "adminmailprizecharacterspirit":
			case "characterspirit":
			case "characterspiritbasicrelicmachine":
			case "characterspirit3starrelicmachine":
			case "characterspirit4starrelicmachine":
			case "characterspirit5starrelicmachine":
			case "paymentprizecharacterspirit":
			case "treasurespotcharacterspirit":
				return PrizeData.PrizeType.CharacterSpirit;
			case "adminmailprizecharacterequipment":
			case "characterequipment":
			case "genericequipment":
			case "treasurespotcharacterequipment":
				return PrizeData.PrizeType.CharacterEquipment;
			case "adminmailprizecharacterinventoryslots":
			case "characterinventoryslots":
			case "treasurespotcharacterinventoryslots":
				return PrizeData.PrizeType.CharacterInventorySlots;
			case "adminmailprizecharacterspiritinventoryslot":
			case "characterspiritinventoryslots":
			case "treasurespotcharacterspiritinventoryslots":
				return PrizeData.PrizeType.CharacterSpiritInventorySlots;
			case "paymentprizeequipment":
				return PrizeData.PrizeType.PaymentPrizeEquipment;
			case "paymentprizegold":
				return PrizeData.PrizeType.PaymentPrizeGold;
			case "paymentprizeinventoryslots":
				return PrizeData.PrizeType.PaymentPrizeInventorySlots;
			case "adminmailprizecharactershards":
			case "charactershards":
			case "paymentprizecharactershards":
			case "treasurespotcharactershards":
				return PrizeData.PrizeType.CharacterShards;
			case "asb":
				return PrizeData.PrizeType.AutoSpinBox;
			case "gs":
				return PrizeData.PrizeType.GachaSpinToken;
			case "grubbinsfamily":
				return PrizeData.PrizeType.GrubbinsFamily;
			case "adminmailprizegenericlootlist":
			case "genericlootlist":
			case "lootlist":
			case "noerrorgenericlootlist":
			case "paymentprizegenericlootlist":
				return PrizeData.PrizeType.LootList;
			case "characterfactionrep":
				return PrizeData.PrizeType.CharacterFactionRep;
			case "characterbattleplans":
			case "errorcharacterbattleplans":
				return PrizeData.PrizeType.CharacterBattlePlans;
			case "sectorbattlereadiness":
				return PrizeData.PrizeType.SectorBattleReadiness;
			case "sectorbattlevictorypoints":
				return PrizeData.PrizeType.SectorBattleVictoryPoints;
			case "characterability":
				return PrizeData.PrizeType.CharacterAbility;
			case "charactertitle":
				return PrizeData.PrizeType.CharacterTitle;
			case "cooldowndays":
				return PrizeData.PrizeType.Cooldown;
			case "longtermsmugglingcontract":
				return PrizeData.PrizeType.Subscription;
			case "rewardtable":
				return PrizeData.PrizeType.RewardTable;
			}
			return PrizeData.PrizeType.Unknown;
		}

		// Token: 0x0200086E RID: 2158
		public enum PrizeType
		{
			// Token: 0x04004734 RID: 18228
			Unknown,
			// Token: 0x04004735 RID: 18229
			HardCurrency,
			// Token: 0x04004736 RID: 18230
			SocialCurrency,
			// Token: 0x04004737 RID: 18231
			CharacterGold,
			// Token: 0x04004738 RID: 18232
			CharacterEquipment,
			// Token: 0x04004739 RID: 18233
			CharacterInventorySlots,
			// Token: 0x0400473A RID: 18234
			CharacterSpiritInventorySlots,
			// Token: 0x0400473B RID: 18235
			CharacterSpirit,
			// Token: 0x0400473C RID: 18236
			CharacterTitle,
			// Token: 0x0400473D RID: 18237
			CharacterStamina,
			// Token: 0x0400473E RID: 18238
			PaymentPrizeEquipment,
			// Token: 0x0400473F RID: 18239
			PaymentPrizeGold,
			// Token: 0x04004740 RID: 18240
			PaymentPrizeInventorySlots,
			// Token: 0x04004741 RID: 18241
			Stamp,
			// Token: 0x04004742 RID: 18242
			GrubbinsFamily,
			// Token: 0x04004743 RID: 18243
			CharacterShards,
			// Token: 0x04004744 RID: 18244
			LootList,
			// Token: 0x04004745 RID: 18245
			AutoSpinBox,
			// Token: 0x04004746 RID: 18246
			CharacterFactionRep,
			// Token: 0x04004747 RID: 18247
			CharacterBattlePlans,
			// Token: 0x04004748 RID: 18248
			SectorBattleReadiness,
			// Token: 0x04004749 RID: 18249
			SectorBattleVictoryPoints,
			// Token: 0x0400474A RID: 18250
			CharacterAbility,
			// Token: 0x0400474B RID: 18251
			GachaSpinToken,
			// Token: 0x0400474C RID: 18252
			Cooldown,
			// Token: 0x0400474D RID: 18253
			Subscription,
			// Token: 0x0400474E RID: 18254
			RewardTable
		}
	}
}
