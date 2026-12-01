using System;
using System.Collections.Generic;
using EB.Sparx;

// Token: 0x02000964 RID: 2404
public class StoreHelper
{
	// Token: 0x0600485E RID: 18526 RVA: 0x00174750 File Offset: 0x00172950
	public static long CurrencyToQuantityOwned(RedeemerItem redeemer)
	{
		string type = redeemer.Type;
		switch (type)
		{
		case "charactergold":
			return CharacterManager.Instance.CurrentCharacter.SparxCharacterData.Gold;
		case "hc":
			return (long)ProfileManager.Instance.HardCurrency;
		case "sc":
			return (long)ProfileManager.Instance.SocialCurrency;
		case "characterbattleplans":
			return (long)SectorMapHelper.GetCurrentBattlePlans();
		case "genericequipment":
		{
			ItemModel model = ItemCatalog.Instance.GetModel(redeemer.Data);
			if (model == null)
			{
				DebugSystem.LogError("Could not find ItemModel!");
				return 0L;
			}
			return (long)CharacterManager.Instance.CurrentCharacter.EquipmentRecord.GetTotalItems(model);
		}
		case "charactershards":
		{
			ShardModel model2 = ShardCatalog.Instance.GetModel(redeemer.Data);
			if (model2 == null)
			{
				DebugSystem.LogError("Could not find ShardModel: " + redeemer.Data);
				return 0L;
			}
			ShardInstance shardInstance = CharacterManager.Instance.CurrentCharacter.CurrencyRecord.GetShardInstance(model2);
			return (long)shardInstance.Quantity;
		}
		}
		return 0L;
	}

	// Token: 0x0600485F RID: 18527 RVA: 0x001748D4 File Offset: 0x00172AD4
	public static object FindReedemerData(RedeemerItem item)
	{
		string type = item.Type;
		switch (type)
		{
		case "characterability":
			return AbilityCatalog.Instance.GetModel(item.Data);
		case "characterquestline":
			return StoryDataInterface.FindQuestLineByName(item.Data);
		case "genericequipment":
			return ItemCatalog.Instance.GetModel(item.Data);
		}
		return null;
	}

	// Token: 0x06004860 RID: 18528 RVA: 0x00174994 File Offset: 0x00172B94
	public static bool CharacterHasCurrency(RedeemerItem redeemer)
	{
		return (long)redeemer.Quantity <= StoreHelper.CurrencyToQuantityOwned(redeemer);
	}

	// Token: 0x06004861 RID: 18529 RVA: 0x001749A8 File Offset: 0x00172BA8
	public static string CurrencyToName(RedeemerItem redeemer)
	{
		string type = redeemer.Type;
		switch (type)
		{
		case "charactergold":
			return "ID_CURRENCY_NAME_Gold";
		case "hc":
			return "ID_CURRENCY_NAME_MoonStone";
		case "sc":
			return "ID_CURRENCY_NAME_Social";
		case "characterbattleplans":
			return "ID_CURRENCY_NAME_BattlePlans";
		case "charactershards":
		{
			ShardModel model = ShardCatalog.Instance.GetModel(redeemer.Data);
			if (model == null)
			{
				DebugSystem.LogError("Could not find ShardModel!");
				return string.Empty;
			}
			if (redeemer.Quantity != 1)
			{
				return model.DisplayName + "_PLURAL";
			}
			return model.DisplayName;
		}
		case "genericequipment":
		{
			ItemModel model2 = ItemCatalog.Instance.GetModel(redeemer.Data);
			if (model2 == null)
			{
				DebugSystem.LogError("Could not find ItemModel!");
				return string.Empty;
			}
			return model2.DisplayName;
		}
		}
		return string.Empty;
	}

	// Token: 0x06004862 RID: 18530 RVA: 0x00174AFC File Offset: 0x00172CFC
	public static string CurrencyToDescription(RedeemerItem redeemer)
	{
		string type = redeemer.Type;
		switch (type)
		{
		case "charactergold":
			return "ID_CURRENCY_DESCRIPTION_Gold";
		case "hc":
			return "ID_CURRENCY_DESCRIPTION_MoonStone";
		case "sc":
			return "ID_CURRENCY_DESCRIPTION_Social";
		case "characterbattleplans":
			return "ID_CURRENCY_DESCRIPTION_BattlePlans";
		case "charactershards":
		{
			ShardModel model = ShardCatalog.Instance.GetModel(redeemer.Data);
			if (model == null)
			{
				DebugSystem.LogError("Could not find ShardModel!");
				return string.Empty;
			}
			return model.description;
		}
		case "genericequipment":
		{
			ItemModel model2 = ItemCatalog.Instance.GetModel(redeemer.Data);
			if (model2 == null)
			{
				DebugSystem.LogError("Could not find ItemModel!");
				return string.Empty;
			}
			return model2.description;
		}
		}
		return string.Empty;
	}

	// Token: 0x06004863 RID: 18531 RVA: 0x00174C30 File Offset: 0x00172E30
	public static string CurrencyToIcon(RedeemerItem redeemer)
	{
		string type = redeemer.Type;
		switch (type)
		{
		case "charactergold":
			return "SWK_Icon_Currency_Gold";
		case "hc":
			return "SWK_Icon_Currency_MoonStone";
		case "sc":
			return "Icon_RequisitionTicket";
		case "characterbattleplans":
			return "Bundles/UI/UI_Rewards/Icon_Currency_BattlePlans.png";
		case "charactershards":
		{
			ShardModel model = ShardCatalog.Instance.GetModel(redeemer.Data);
			if (model == null)
			{
				DebugSystem.LogError("Could not find ShardModel!");
				return string.Empty;
			}
			return model.TexturePath;
		}
		case "genericequipment":
		{
			ItemModel model2 = ItemCatalog.Instance.GetModel(redeemer.Data);
			if (model2 == null)
			{
				DebugSystem.LogError("Could not find ItemModel!");
				return string.Empty;
			}
			return model2.TexturePath;
		}
		}
		return string.Empty;
	}

	// Token: 0x06004864 RID: 18532 RVA: 0x00174D64 File Offset: 0x00172F64
	public static bool ItemUsesTexture(RedeemerItem redeemer)
	{
		string type = redeemer.Type;
		if (type != null)
		{
			if (StoreHelper.<>f__switch$map2E == null)
			{
				StoreHelper.<>f__switch$map2E = new Dictionary<string, int>(3)
				{
					{
						"characterbattleplans",
						0
					},
					{
						"charactershards",
						0
					},
					{
						"genericequipment",
						0
					}
				};
			}
			int num;
			if (StoreHelper.<>f__switch$map2E.TryGetValue(type, out num))
			{
				if (num == 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06004865 RID: 18533 RVA: 0x00174DDC File Offset: 0x00172FDC
	public static string RecurringOfferToName(RecurringOfferPanelUI.eRecurringOfferType type)
	{
		if (type == RecurringOfferPanelUI.eRecurringOfferType.CreditExchange)
		{
			return "ID_UIPREFAB_CREDIT_EXCHANGE";
		}
		if (type != RecurringOfferPanelUI.eRecurringOfferType.Subscription)
		{
			return string.Empty;
		}
		return "ID_UIPREFAB_SMUGGLING_CONTRACT";
	}

	// Token: 0x06004866 RID: 18534 RVA: 0x00174E10 File Offset: 0x00173010
	public static string RecurringOfferToDescription(RecurringOfferPanelUI.eRecurringOfferType type)
	{
		if (type == RecurringOfferPanelUI.eRecurringOfferType.CreditExchange)
		{
			return "ID_UI_CREDITEXCHANGE_DESC";
		}
		if (type != RecurringOfferPanelUI.eRecurringOfferType.Subscription)
		{
			return string.Empty;
		}
		return "ID_UI_SUBSCRIPTION_HINT";
	}

	// Token: 0x06004867 RID: 18535 RVA: 0x00174E44 File Offset: 0x00173044
	public static string RecurringOfferToIcon(RecurringOfferPanelUI.eRecurringOfferType type)
	{
		if (type == RecurringOfferPanelUI.eRecurringOfferType.CreditExchange)
		{
			return "Bundles/UI/UI_ShopItems/Icon_Package_DailyCredits.png";
		}
		if (type != RecurringOfferPanelUI.eRecurringOfferType.Subscription)
		{
			return string.Empty;
		}
		return "Bundles/UI/UI_ShopItems/Icon_Package_SmugglingContract_icon.png";
	}

	// Token: 0x06004868 RID: 18536 RVA: 0x00174E78 File Offset: 0x00173078
	public static bool CanBuyItems(GameStorePricing pricing, eBuyLocation buyLocation = eBuyLocation.Any)
	{
		foreach (RedeemerItem redeemer in pricing.Buy)
		{
			if (!StoreHelper.CharacterHasCurrency(redeemer) && StoreHelper.CanBuyFromLocation(redeemer, buyLocation))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06004869 RID: 18537 RVA: 0x00174EF8 File Offset: 0x001730F8
	public static bool CanBuyFromLocation(RedeemerItem redeemer, eBuyLocation location)
	{
		eBuyLocation buyLocation = StoreHelper.GetBuyLocation(redeemer);
		if (buyLocation == eBuyLocation.None)
		{
			return false;
		}
		string type = redeemer.Type;
		if (type != null)
		{
			if (StoreHelper.<>f__switch$map2F == null)
			{
				StoreHelper.<>f__switch$map2F = new Dictionary<string, int>(2)
				{
					{
						"hc",
						0
					},
					{
						"characterbattleplans",
						0
					}
				};
			}
			int num;
			if (StoreHelper.<>f__switch$map2F.TryGetValue(type, out num))
			{
				if (num == 0)
				{
					return location == buyLocation || location == eBuyLocation.Any;
				}
			}
		}
		return false;
	}

	// Token: 0x0600486A RID: 18538 RVA: 0x00174F80 File Offset: 0x00173180
	public static eBuyLocation GetBuyLocation(RedeemerItem redeemer)
	{
		string type = redeemer.Type;
		switch (type)
		{
		case "characterbattleplans":
			return eBuyLocation.DirectPurchase;
		case "charactershards":
		{
			string text = StoreHelper.DirectPurchaseStoreItem(redeemer);
			if (text != string.Empty && Hub.Instance.GetManager<GameStoreManager>().GetItem(text) != null)
			{
				return eBuyLocation.DirectPurchase;
			}
			return eBuyLocation.None;
		}
		case "hc":
			return eBuyLocation.InStore;
		}
		return eBuyLocation.None;
	}

	// Token: 0x0600486B RID: 18539 RVA: 0x00175034 File Offset: 0x00173234
	public static bool CanBuyItem(RedeemerItem redeemer)
	{
		string type = redeemer.Type;
		if (type != null)
		{
			if (StoreHelper.<>f__switch$map31 == null)
			{
				StoreHelper.<>f__switch$map31 = new Dictionary<string, int>(2)
				{
					{
						"characterbattleplans",
						0
					},
					{
						"hc",
						0
					}
				};
			}
			int num;
			if (StoreHelper.<>f__switch$map31.TryGetValue(type, out num))
			{
				if (num == 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600486C RID: 18540 RVA: 0x001750A0 File Offset: 0x001732A0
	public static string DirectPurchaseStoreItem(RedeemerItem redeemer)
	{
		string type = redeemer.Type;
		if (type != null)
		{
			if (StoreHelper.<>f__switch$map32 == null)
			{
				StoreHelper.<>f__switch$map32 = new Dictionary<string, int>(2)
				{
					{
						"characterbattleplans",
						0
					},
					{
						"charactershards",
						1
					}
				};
			}
			int num;
			if (StoreHelper.<>f__switch$map32.TryGetValue(type, out num))
			{
				if (num == 0)
				{
					return "inline_battleplans";
				}
				if (num == 1)
				{
					return "inline_" + redeemer.Data.Replace("/", "_").ToLower();
				}
			}
		}
		return string.Empty;
	}

	// Token: 0x0600486D RID: 18541 RVA: 0x00175140 File Offset: 0x00173340
	public static List<RedeemerItem> GetBuyableCosts(List<RedeemerItem> costs)
	{
		if (costs != null)
		{
			return costs.FindAll((RedeemerItem cost) => StoreHelper.CanBuyItem(cost));
		}
		return new List<RedeemerItem>();
	}

	// Token: 0x0600486E RID: 18542 RVA: 0x00175174 File Offset: 0x00173374
	public static bool CanAffordCosts(List<RedeemerItem> costs)
	{
		if (costs != null)
		{
			foreach (RedeemerItem redeemer in costs)
			{
				if (!StoreHelper.CharacterHasCurrency(redeemer))
				{
					return false;
				}
			}
			return true;
		}
		return true;
	}

	// Token: 0x04004DA5 RID: 19877
	public const string SOFT_CURRENCY = "charactergold";

	// Token: 0x04004DA6 RID: 19878
	public const string HARD_CURRENCY = "hc";

	// Token: 0x04004DA7 RID: 19879
	public const string SOCIAL_CURRENCY = "sc";

	// Token: 0x04004DA8 RID: 19880
	public const string BATTLE_PLANS = "characterbattleplans";

	// Token: 0x04004DA9 RID: 19881
	public const string SHARDS = "charactershards";

	// Token: 0x04004DAA RID: 19882
	public const string INVENTORY_ITEMS = "genericequipment";

	// Token: 0x04004DAB RID: 19883
	public const string QUEST_LINE = "characterquestline";

	// Token: 0x04004DAC RID: 19884
	public const string ABILITY = "characterability";

	// Token: 0x04004DAD RID: 19885
	public const string MYSTERY_BOX = "asb";

	// Token: 0x04004DAE RID: 19886
	public const string HOLODISC_SHARD = "Currency/Holodisc/1";
}
