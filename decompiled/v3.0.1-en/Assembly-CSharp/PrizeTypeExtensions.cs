using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200086F RID: 2159
public static class PrizeTypeExtensions
{
	// Token: 0x06003F27 RID: 16167 RVA: 0x00152FDC File Offset: 0x001511DC
	public static string GetLocalizedPrizeName(this RedeemerItem redeemer)
	{
		GearModel prizeGear = redeemer.GetPrizeGear();
		if (prizeGear != null)
		{
			if (prizeGear is ShardModel)
			{
				return string.Format("{0} {1}", redeemer.Quantity, GlobalStringData.GetLocalizedQuantity(prizeGear.DisplayName, redeemer.Quantity));
			}
			return string.Format("{0} {1}", redeemer.Quantity, GlobalStringData.GetLocalizedString(prizeGear.DisplayName, true));
		}
		else
		{
			LootListServerData.DisplayInformation lootList = redeemer.GetLootList();
			if (lootList != null)
			{
				return string.Format("{0} {1}", redeemer.Quantity, GlobalStringData.GetLocalizedString(lootList.displayName, true));
			}
			PrizeData.PrizeType prizeType = redeemer.GetPrizeType();
			if (prizeType == PrizeData.PrizeType.CharacterFactionRep)
			{
				eFaction? faction = redeemer.GetFaction();
				return (faction == null) ? string.Empty : string.Format(faction.Value.GetLocalizedReputationRewardString(), redeemer.Quantity);
			}
			if (prizeType != PrizeData.PrizeType.CharacterTitle)
			{
				return prizeType.GetLocalizedPrizeName(redeemer.Quantity);
			}
			string data = redeemer.Data;
			TitleManager manager = Hub.Instance.GetManager<TitleManager>();
			TitleData titleData = manager.FindTitleByInternalName(data);
			if (titleData == null)
			{
				UnityEngine.Debug.LogError("Title doesn't exist in database.");
				return null;
			}
			string formattedTitle = UIUtils.GetFormattedTitle(titleData, CharacterManager.Instance.CurrentCharacter.GeneralRecord.name, UIUtils.titleColor, Color.white, false);
			return string.Format("{0}\n{1}", StringUtils.GetLocalized("ID_UI_CharacterTitle"), formattedTitle);
		}
	}

	// Token: 0x06003F28 RID: 16168 RVA: 0x0015314C File Offset: 0x0015134C
	public static PrizeData.PrizeType GetPrizeType(this RedeemerItem redeemer)
	{
		return (!(redeemer == null)) ? PrizeData.TypeFromString(redeemer.Type, redeemer.Data) : PrizeData.PrizeType.Unknown;
	}

	// Token: 0x06003F29 RID: 16169 RVA: 0x0015317C File Offset: 0x0015137C
	private static T GetLootListProperty<T>(RedeemerItem redeemer, Func<int, T> intIDFunc, Func<string, T> stringIDFunc) where T : class
	{
		if (redeemer == null)
		{
			return (T)((object)null);
		}
		PrizeData.PrizeType prizeType = redeemer.GetPrizeType();
		if (prizeType != PrizeData.PrizeType.LootList && prizeType != PrizeData.PrizeType.AutoSpinBox)
		{
			return (T)((object)null);
		}
		int arg;
		if (int.TryParse(redeemer.Data, out arg))
		{
			return intIDFunc(arg);
		}
		return stringIDFunc(redeemer.Data);
	}

	// Token: 0x06003F2A RID: 16170 RVA: 0x001531E0 File Offset: 0x001513E0
	public static LootListServerData.DisplayInformation GetLootList(this RedeemerItem redeemer)
	{
		return PrizeTypeExtensions.GetLootListProperty<LootListServerData.DisplayInformation>(redeemer, new Func<int, LootListServerData.DisplayInformation>(LootListReader.Instance.GetLootListDisplayInfo), new Func<string, LootListServerData.DisplayInformation>(LootListReader.Instance.GetLootListDisplayInfo));
	}

	// Token: 0x06003F2B RID: 16171 RVA: 0x00153214 File Offset: 0x00151414
	public static LootSubListServerData GetLootListItems(this RedeemerItem redeemer)
	{
		return PrizeTypeExtensions.GetLootListProperty<LootSubListServerData>(redeemer, new Func<int, LootSubListServerData>(LootListReader.Instance.GetItemsFor), new Func<string, LootSubListServerData>(LootListReader.Instance.GetItemsFor));
	}

	// Token: 0x06003F2C RID: 16172 RVA: 0x00153248 File Offset: 0x00151448
	public static GearModel GetPrizeGear(this RedeemerItem redeemer)
	{
		if (redeemer == null)
		{
			return null;
		}
		PrizeData.PrizeType prizeType = redeemer.GetPrizeType();
		int id = 0;
		if (int.TryParse(redeemer.Data, out id))
		{
			if (prizeType == PrizeData.PrizeType.CharacterSpirit)
			{
				return SpiritCatalog.Instance.GetModel(id);
			}
			if (prizeType == PrizeData.PrizeType.CharacterEquipment || prizeType == PrizeData.PrizeType.PaymentPrizeEquipment)
			{
				return ItemCatalog.Instance.GetModel(id);
			}
			if (prizeType == PrizeData.PrizeType.CharacterShards)
			{
				return ShardCatalog.Instance.GetModel(id);
			}
			if (prizeType == PrizeData.PrizeType.CharacterAbility)
			{
				return AbilityCatalog.Instance.GetModel(id);
			}
		}
		else
		{
			if (JSON.Parse(redeemer.Data) is Hashtable)
			{
				return redeemer.GetPrizeGearInstance().GearModel;
			}
			if (prizeType == PrizeData.PrizeType.CharacterSpirit)
			{
				return SpiritCatalog.Instance.GetModel(redeemer.Data);
			}
			if (prizeType == PrizeData.PrizeType.CharacterEquipment || prizeType == PrizeData.PrizeType.PaymentPrizeEquipment)
			{
				return ItemCatalog.Instance.GetModel(redeemer.Data);
			}
			if (prizeType == PrizeData.PrizeType.CharacterShards)
			{
				return ShardCatalog.Instance.GetModel(redeemer.Data);
			}
			if (prizeType == PrizeData.PrizeType.CharacterAbility)
			{
				return AbilityCatalog.Instance.GetModel(redeemer.Data);
			}
		}
		return null;
	}

	// Token: 0x06003F2D RID: 16173 RVA: 0x00153368 File Offset: 0x00151568
	public static GearInstance GetPrizeGearInstance(this RedeemerItem redeemer)
	{
		Hashtable hashtable = JSON.Parse(redeemer.Data) as Hashtable;
		if (hashtable != null)
		{
			PrizeData.PrizeType prizeType = redeemer.GetPrizeType();
			switch (prizeType)
			{
			case PrizeData.PrizeType.CharacterEquipment:
			{
				ItemInstance itemInstance = ItemInstance.FromHashtable(hashtable);
				if (itemInstance == null || itemInstance.Model == null)
				{
					ItemModel itemModel = redeemer.GetPrizeGear() as ItemModel;
					if (itemModel != null)
					{
						itemInstance = new ItemInstance(itemModel);
					}
				}
				return itemInstance;
			}
			default:
				if (prizeType == PrizeData.PrizeType.CharacterAbility)
				{
					AbilityInstance abilityInstance = AbilityInstance.FromHashtable(hashtable);
					if (abilityInstance == null || abilityInstance.Model == null)
					{
						AbilityModel abilityModel = redeemer.GetPrizeGear() as AbilityModel;
						if (abilityModel != null)
						{
							abilityInstance = new AbilityInstance(abilityModel);
						}
					}
					return abilityInstance;
				}
				break;
			case PrizeData.PrizeType.CharacterSpirit:
			{
				SpiritInstance spiritInstance = SpiritInstance.FromHashtable(hashtable, null);
				if (spiritInstance == null || spiritInstance.Model == null)
				{
					SpiritModel spiritModel = redeemer.GetPrizeGear() as SpiritModel;
					if (spiritModel != null)
					{
						spiritInstance = new SpiritInstance(spiritModel);
					}
				}
				return spiritInstance;
			}
			}
		}
		return null;
	}

	// Token: 0x06003F2E RID: 16174 RVA: 0x00153488 File Offset: 0x00151688
	public static UIAtlas GetPrizeIconAtlas(this RedeemerItem redeemer)
	{
		if (redeemer.GetPrizeGear() != null)
		{
			return null;
		}
		return redeemer.GetPrizeType().GetPrizeIconAtlas();
	}

	// Token: 0x06003F2F RID: 16175 RVA: 0x001534A8 File Offset: 0x001516A8
	public static string GetPrizeIcon(this RedeemerItem redeemer)
	{
		if (redeemer.GetPrizeGear() != null)
		{
			return redeemer.GetPrizeGear().TexturePath;
		}
		if (redeemer.GetPrizeType() == PrizeData.PrizeType.CharacterFactionRep)
		{
			eFaction? faction = redeemer.GetFaction();
			return (faction == null) ? string.Empty : faction.Value.GetRawRewardTexture();
		}
		if (redeemer.GetPrizeType() == PrizeData.PrizeType.LootList)
		{
			LootListServerData.DisplayInformation lootList = redeemer.GetLootList();
			if (lootList != null && lootList.icon != null)
			{
				return lootList.icon;
			}
		}
		else if (redeemer.GetPrizeType() == PrizeData.PrizeType.Cooldown)
		{
			string data = redeemer.Data;
			if (data != null)
			{
				if (PrizeTypeExtensions.<>f__switch$map1D == null)
				{
					PrizeTypeExtensions.<>f__switch$map1D = new Dictionary<string, int>(2)
					{
						{
							"shadowMarketExchange",
							0
						},
						{
							"longTermSmugglingContract",
							1
						}
					};
				}
				int num;
				if (PrizeTypeExtensions.<>f__switch$map1D.TryGetValue(data, out num))
				{
					if (num == 0)
					{
						return "Bundles/UI/UI_ShopItems/Icon_Package_DailyCredits.png";
					}
					if (num == 1)
					{
						return "Bundles/UI/UI_ShopItems/Icon_Package_SmugglingContract_icon.png";
					}
				}
			}
		}
		return redeemer.GetPrizeType().GetPrizeIcon();
	}

	// Token: 0x06003F30 RID: 16176 RVA: 0x001535C0 File Offset: 0x001517C0
	public static UIAtlas GetPrizeIconAtlas(this PrizeData.PrizeType type)
	{
		if (UIConstants.IsPrizeAtlased(type))
		{
			return Assets.Load<UIAtlas>("UIPrefabs/AtlasRefs/UI_HUDAtlasRef");
		}
		return null;
	}

	// Token: 0x06003F31 RID: 16177 RVA: 0x001535DC File Offset: 0x001517DC
	public static string GetPrizeIcon(this PrizeData.PrizeType type)
	{
		return UIConstants.GetPrizeIconPath(type);
	}

	// Token: 0x06003F32 RID: 16178 RVA: 0x001535E4 File Offset: 0x001517E4
	public static bool ShouldShowQuantity(this PrizeData.PrizeType type)
	{
		switch (type)
		{
		case PrizeData.PrizeType.HardCurrency:
		case PrizeData.PrizeType.CharacterGold:
		case PrizeData.PrizeType.CharacterEquipment:
		case PrizeData.PrizeType.CharacterSpirit:
			break;
		default:
			switch (type)
			{
			case PrizeData.PrizeType.CharacterShards:
			case PrizeData.PrizeType.LootList:
			case PrizeData.PrizeType.SectorBattleReadiness:
			case PrizeData.PrizeType.SectorBattleVictoryPoints:
				return true;
			}
			return false;
		}
		return true;
	}

	// Token: 0x06003F33 RID: 16179 RVA: 0x00153644 File Offset: 0x00151844
	public static string GetLocalizedPrizeName(this PrizeData.PrizeType type, int prizeCount)
	{
		string localizedPrizeKey = PrizeTypeExtensions.GetLocalizedPrizeKey(type);
		if (localizedPrizeKey == string.Empty)
		{
			return string.Empty;
		}
		return GlobalStringData.GetLocalizedQuantity(localizedPrizeKey, prizeCount);
	}

	// Token: 0x06003F34 RID: 16180 RVA: 0x00153678 File Offset: 0x00151878
	public static string GetLocalizedPrizeNameNoQuantity(this PrizeData.PrizeType type)
	{
		string localizedPrizeKey = PrizeTypeExtensions.GetLocalizedPrizeKey(type);
		return string.Format(GlobalStringData.GetLocalizedString(localizedPrizeKey + "_PLURAL", true), string.Empty).Trim();
	}

	// Token: 0x06003F35 RID: 16181 RVA: 0x001536AC File Offset: 0x001518AC
	private static string GetLocalizedPrizeKey(PrizeData.PrizeType type)
	{
		string result = string.Empty;
		switch (type)
		{
		case PrizeData.PrizeType.HardCurrency:
			result = "ID_UI_SHOPPACKAGE_HARDCURRENCY";
			break;
		case PrizeData.PrizeType.SocialCurrency:
			result = "ID_UI_SHOPPACKAGE_TICKETS";
			break;
		case PrizeData.PrizeType.CharacterGold:
		case PrizeData.PrizeType.PaymentPrizeGold:
			result = "ID_UI_SHOPPACKAGE_GOLD";
			break;
		case PrizeData.PrizeType.CharacterEquipment:
		case PrizeData.PrizeType.PaymentPrizeEquipment:
			result = "ID_UI_SHOPPACKAGE_EQUIPMENT";
			break;
		case PrizeData.PrizeType.CharacterInventorySlots:
		case PrizeData.PrizeType.PaymentPrizeInventorySlots:
			result = "ID_UI_SHOPPACKAGE_INVSLOTS";
			break;
		case PrizeData.PrizeType.CharacterSpiritInventorySlots:
			result = "ID_UI_SHOPPACKAGE_SPIRITSLOTS";
			break;
		case PrizeData.PrizeType.CharacterSpirit:
			result = "ID_UI_SHOPPACKAGE_SPIRIT";
			break;
		case PrizeData.PrizeType.Stamp:
			result = "ID_UI_SHOPPACKAGE_STAMP";
			break;
		case PrizeData.PrizeType.GrubbinsFamily:
			result = "ID_UI_Grubbins_Family";
			break;
		case PrizeData.PrizeType.AutoSpinBox:
			result = "ID_UI_SHOPPACKAGE_MYSTERYCHEST";
			break;
		case PrizeData.PrizeType.CharacterBattlePlans:
			result = "ID_UI_SHOPPACKAGE_BATTLEPLANS";
			break;
		case PrizeData.PrizeType.SectorBattleReadiness:
			result = "ID_UI_SHOPPACKAGE_BATTLEREADINESS";
			break;
		case PrizeData.PrizeType.SectorBattleVictoryPoints:
			result = "ID_UI_SHOPPACKAGE_VICTORYPOINTS";
			break;
		}
		return result;
	}

	// Token: 0x06003F36 RID: 16182 RVA: 0x001537B4 File Offset: 0x001519B4
	public static bool IsSpirit(this PrizeData.PrizeType type)
	{
		return type == PrizeData.PrizeType.CharacterSpirit;
	}

	// Token: 0x06003F37 RID: 16183 RVA: 0x001537BC File Offset: 0x001519BC
	public static bool IsItem(this PrizeData.PrizeType type)
	{
		return type == PrizeData.PrizeType.PaymentPrizeEquipment;
	}

	// Token: 0x06003F38 RID: 16184 RVA: 0x001537C4 File Offset: 0x001519C4
	public static bool IsEquipmentLootList(this PrizeData.PrizeType type)
	{
		return type == PrizeData.PrizeType.CharacterEquipment;
	}

	// Token: 0x06003F39 RID: 16185 RVA: 0x001537CC File Offset: 0x001519CC
	public static bool IsLootList(this PrizeData.PrizeType type)
	{
		return type == PrizeData.PrizeType.LootList;
	}

	// Token: 0x06003F3A RID: 16186 RVA: 0x001537D4 File Offset: 0x001519D4
	public static bool IsGold(this PrizeData.PrizeType type)
	{
		return type == PrizeData.PrizeType.CharacterGold || type == PrizeData.PrizeType.PaymentPrizeGold;
	}
}
