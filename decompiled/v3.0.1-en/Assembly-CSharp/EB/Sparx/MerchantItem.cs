using System;

namespace EB.Sparx
{
	// Token: 0x020008B1 RID: 2225
	public class MerchantItem
	{
		// Token: 0x060041F0 RID: 16880 RVA: 0x0015AF28 File Offset: 0x00159128
		public MerchantItem(GameStoreItem storeItem, GameStorePricing pricing)
		{
			this.StoreItem = storeItem;
			this.Pricing = pricing;
			this.Item = StoreHelper.FindReedemerData(this.Redeemer);
			this.priority = this.FindPriority();
			this.tabModel = MerchantTabCatalog.Instance.GetModel(pricing.GetTabName());
		}

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x060041F1 RID: 16881 RVA: 0x0015AF84 File Offset: 0x00159184
		public bool IsNew
		{
			get
			{
				return this.Pricing.HasTagByName("new");
			}
		}

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x060041F2 RID: 16882 RVA: 0x0015AF98 File Offset: 0x00159198
		public int Priority
		{
			get
			{
				if (this.OwnItem)
				{
					return 101;
				}
				return this.priority;
			}
		}

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x060041F3 RID: 16883 RVA: 0x0015AFB0 File Offset: 0x001591B0
		// (set) Token: 0x060041F4 RID: 16884 RVA: 0x0015AFB8 File Offset: 0x001591B8
		public GameStoreItem StoreItem { get; private set; }

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x060041F5 RID: 16885 RVA: 0x0015AFC4 File Offset: 0x001591C4
		// (set) Token: 0x060041F6 RID: 16886 RVA: 0x0015AFCC File Offset: 0x001591CC
		public object Item { get; private set; }

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x060041F7 RID: 16887 RVA: 0x0015AFD8 File Offset: 0x001591D8
		// (set) Token: 0x060041F8 RID: 16888 RVA: 0x0015AFE0 File Offset: 0x001591E0
		public GameStorePricing Pricing { get; private set; }

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x060041F9 RID: 16889 RVA: 0x0015AFEC File Offset: 0x001591EC
		public bool ValidPricing
		{
			get
			{
				if (this.Pricing == null || this.Pricing.Buy.Count == 0 || this.Pricing.Buy.Count > 2)
				{
					DebugSystem.LogError(string.Concat(new string[]
					{
						"Invalid pricing on: ",
						this.Pricing.PricingID,
						" for item: ",
						this.StoreItem.Name,
						"!"
					}));
					return false;
				}
				return true;
			}
		}

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x060041FA RID: 16890 RVA: 0x0015B078 File Offset: 0x00159278
		public int TotalPricings
		{
			get
			{
				if (this.ValidPricing)
				{
					return this.Pricing.Buy.Count;
				}
				return 0;
			}
		}

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x060041FB RID: 16891 RVA: 0x0015B0A4 File Offset: 0x001592A4
		public RedeemerItem Redeemer
		{
			get
			{
				return (this.StoreItem == null || this.StoreItem.Redeemers.Count <= 0) ? null : this.StoreItem.Redeemers[0];
			}
		}

		// Token: 0x060041FC RID: 16892 RVA: 0x0015B0EC File Offset: 0x001592EC
		public RedeemerItem GetPricing(int index)
		{
			if (index + 1 > this.TotalPricings || index < 0)
			{
				DebugSystem.LogWarning("Attempting to get pricing that is does not exist!");
				return null;
			}
			return this.Pricing.Buy[index];
		}

		// Token: 0x060041FD RID: 16893 RVA: 0x0015B12C File Offset: 0x0015932C
		private int FindPriority()
		{
			for (int i = 1; i <= 99; i++)
			{
				if (this.Pricing.HasTagByName(i.ToString()))
				{
					return i;
				}
			}
			return 100;
		}

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x060041FE RID: 16894 RVA: 0x0015B168 File Offset: 0x00159368
		public bool IsGeneric
		{
			get
			{
				return this.Item == null || this.Item is QuestLine || this.Item is ItemModel || this.Item is SpiritModel;
			}
		}

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x060041FF RID: 16895 RVA: 0x0015B1B4 File Offset: 0x001593B4
		public bool MeetsRequirements
		{
			get
			{
				if (this.Item != null)
				{
					if (this.Item is QuestLine)
					{
						return StoryPrereqs.AreQuestLinePrereqsMet(this.Item as QuestLine);
					}
					if (this.Item is AbilityModel)
					{
						PlayerController playerController = PlayerManager.LocalPlayerController();
						return playerController.AbilityComponent.MeetsAbilityWeaponRequirements(this.Item as AbilityModel);
					}
				}
				return true;
			}
		}

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x06004200 RID: 16896 RVA: 0x0015B21C File Offset: 0x0015941C
		public bool PreventPurchaseWithRequirements
		{
			get
			{
				return this.Item == null || !(this.Item is AbilityModel);
			}
		}

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x06004201 RID: 16897 RVA: 0x0015B23C File Offset: 0x0015943C
		public bool OwnItem
		{
			get
			{
				if (this.Item == null)
				{
					return false;
				}
				if (this.Item is AbilityModel)
				{
					AbilityModel abilityModel = this.Item as AbilityModel;
					return PlayerManager.LocalPlayerController().AbilityComponent.HasAbilityInstanceById(abilityModel.id);
				}
				return this.Item is QuestLine && StoryLogQuery.IsQuestLineInLog((this.Item as QuestLine).Id);
			}
		}

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x06004202 RID: 16898 RVA: 0x0015B2B0 File Offset: 0x001594B0
		public bool UseBasicTexture
		{
			get
			{
				return this.Item is QuestLine || (this.Item == null && !string.IsNullOrEmpty(this.StoreItem.Image));
			}
		}

		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x06004203 RID: 16899 RVA: 0x0015B2F4 File Offset: 0x001594F4
		public string Image
		{
			get
			{
				if (this.Item == null || this.Item is QuestLine)
				{
					return this.StoreItem.Image;
				}
				if (this.Item is AbilityModel)
				{
					return (this.Item as AbilityModel).TexturePath;
				}
				return string.Empty;
			}
		}

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x06004204 RID: 16900 RVA: 0x0015B350 File Offset: 0x00159550
		public MerchantTabModel TabModel
		{
			get
			{
				return this.tabModel;
			}
		}

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x06004205 RID: 16901 RVA: 0x0015B358 File Offset: 0x00159558
		public string Type
		{
			get
			{
				if (this.Redeemer.Type == "asb")
				{
					return "ID_VENDOR_ITEM_CONTRABAND";
				}
				if (this.Item is QuestLine)
				{
					return "ID_VENDOR_ITEM_RUMOUR";
				}
				if (this.Item is AbilityModel)
				{
					return "ID_SLOT_" + (this.Item as AbilityModel).slotNumber.ToString();
				}
				if (this.Item is ItemModel)
				{
					return "ID_VENDOR_ITEM_SPECIALTY_GOOD";
				}
				return string.Empty;
			}
		}

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06004206 RID: 16902 RVA: 0x0015B3EC File Offset: 0x001595EC
		public string LocalizedRequirements
		{
			get
			{
				if (this.Item != null)
				{
					if (this.Item is AbilityModel)
					{
						AbilityModel abilityModel = this.Item as AbilityModel;
						if (abilityModel.weaponRequirements.Count == 0)
						{
							return string.Empty;
						}
						return StringUtils.PrereqTag(this.MeetsRequirements) + StringUtils.GetLocalized(abilityModel.WeaponRequirementString);
					}
					else if (this.Item is QuestLine)
					{
						return StoryPrereqs.GetLocalizedConditions(this.Item as QuestLine, true, "\n");
					}
				}
				return string.Empty;
			}
		}

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x06004207 RID: 16903 RVA: 0x0015B480 File Offset: 0x00159680
		public string LocalizedTitle
		{
			get
			{
				if (this.Item == null || this.Item is QuestLine)
				{
					return this.StoreItem.Title;
				}
				if (this.Item is AbilityModel)
				{
					return StringUtils.GetLocalized((this.Item as AbilityModel).DisplayName);
				}
				if (this.Item is ItemModel)
				{
					return (!string.IsNullOrEmpty(this.StoreItem.Title)) ? this.StoreItem.Title : StringUtils.GetLocalized((this.Item as ItemModel).displayName);
				}
				return string.Empty;
			}
		}

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x06004208 RID: 16904 RVA: 0x0015B52C File Offset: 0x0015972C
		public string LocalizedDescription
		{
			get
			{
				if (this.Item == null || this.Item is QuestLine)
				{
					return this.StoreItem.Description;
				}
				if (this.Item is AbilityModel)
				{
					PlayerController playerController = PlayerManager.LocalPlayerController();
					return playerController.Stats.GetTaggedDescription(GlobalStringData.GetLocalizedString((this.Item as AbilityModel).description, true));
				}
				if (this.Item is ItemModel)
				{
					return (!string.IsNullOrEmpty(this.StoreItem.Description)) ? this.StoreItem.Description : StringUtils.GetLocalized((this.Item as ItemModel).description);
				}
				return string.Empty;
			}
		}

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x06004209 RID: 16905 RVA: 0x0015B5E8 File Offset: 0x001597E8
		public string ItemPrefab
		{
			get
			{
				if (this.Item == null || this.Item is ItemModel || this.Item is SpiritModel)
				{
					return "UIPrefabs/Merchant/UI_MerchantBoxItem_Container";
				}
				if (this.Item is QuestLine)
				{
					return "UIPrefabs/Merchant/UI_MerchantQuestItem_Container";
				}
				if (this.Item is AbilityModel)
				{
					return "UIPrefabs/Merchant/UI_MerchantAbilityItem_Container";
				}
				return string.Empty;
			}
		}

		// Token: 0x040048E7 RID: 18663
		private const string NEW_TAG = "new";

		// Token: 0x040048E8 RID: 18664
		private const int MAX_PRICINGS = 2;

		// Token: 0x040048E9 RID: 18665
		private const int MIN_PRIORITY = 1;

		// Token: 0x040048EA RID: 18666
		private const int MAX_PRIORITY = 99;

		// Token: 0x040048EB RID: 18667
		private const int NO_PRIORITY = 100;

		// Token: 0x040048EC RID: 18668
		private const int OWNED_PRIORITY = 101;

		// Token: 0x040048ED RID: 18669
		private int priority = 100;

		// Token: 0x040048EE RID: 18670
		private MerchantTabModel tabModel;
	}
}
