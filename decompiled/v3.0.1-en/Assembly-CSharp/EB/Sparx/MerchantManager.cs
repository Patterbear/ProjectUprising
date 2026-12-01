using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020008B0 RID: 2224
	public class MerchantManager : Manager
	{
		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x060041E7 RID: 16871 RVA: 0x0015ABF8 File Offset: 0x00158DF8
		public MerchantController Controller
		{
			get
			{
				return this._controller;
			}
		}

		// Token: 0x060041E8 RID: 16872 RVA: 0x0015AC00 File Offset: 0x00158E00
		public override void Initialize(Config config)
		{
			this.gameStoreManager = Hub.Instance.GetManager<GameStoreManager>();
			this._controller = new MerchantController();
			this._controller.Initialize(this);
		}

		// Token: 0x060041E9 RID: 16873 RVA: 0x0015AC2C File Offset: 0x00158E2C
		public override void Dispose()
		{
			this._controller.Destroy();
			this._controller = null;
		}

		// Token: 0x060041EA RID: 16874 RVA: 0x0015AC40 File Offset: 0x00158E40
		public void PurchaseItem(GameStorePricing pricing, Action<bool> callback)
		{
			SparxAPI.ShowLoadingSpinner();
			this.gameStoreManager.BuyItem(new GameStoreBuyOrder(pricing, 1, null), delegate(string error, List<RedeemerItem> items)
			{
				bool flag = string.IsNullOrEmpty(error);
				if (!flag)
				{
					DebugSystem.LogError(error);
				}
				callback(flag);
				SparxAPI.HideLoadingSpinner();
			}, true, false);
		}

		// Token: 0x060041EB RID: 16875 RVA: 0x0015AC80 File Offset: 0x00158E80
		public void PurchaseItem(GameStorePricing pricing, Action<List<RedeemerItem>> callback)
		{
			SparxAPI.ShowLoadingSpinner();
			this.gameStoreManager.BuyItem(new GameStoreBuyOrder(pricing, 1, null), delegate(string error, List<RedeemerItem> items)
			{
				if (!string.IsNullOrEmpty(error))
				{
					DebugSystem.LogError(error);
				}
				else
				{
					callback(items);
				}
				SparxAPI.HideLoadingSpinner();
			}, true, false);
		}

		// Token: 0x060041EC RID: 16876 RVA: 0x0015ACC0 File Offset: 0x00158EC0
		public List<MerchantItem> GetInventory(CharacterModel character)
		{
			if (!character.isMerchant || character.merchantType == eMerchantType.None)
			{
				DebugSystem.LogError("Attempting to get inventory from character who is not a merchant (" + character.name + ")!");
				return null;
			}
			string text = this.InternalNameToStoreSet(character.name);
			List<GameStoreItem> itemsForCategory = this.gameStoreManager.GetItemsForCategory("merchant");
			List<MerchantItem> list = new List<MerchantItem>();
			foreach (GameStoreItem gameStoreItem in itemsForCategory)
			{
				if (!gameStoreItem.Enabled)
				{
					DebugSystem.LogWarning("Skipping item because it is not enabled: " + gameStoreItem.Name);
				}
				else
				{
					foreach (GameStorePricing gameStorePricing in gameStoreItem.Pricings)
					{
						if (gameStorePricing.HasTagByName(text))
						{
							MerchantItem merchantItem = new MerchantItem(gameStoreItem, gameStorePricing);
							if (merchantItem.ValidPricing)
							{
								list.Add(merchantItem);
							}
						}
					}
				}
			}
			list.Sort(delegate(MerchantItem a, MerchantItem b)
			{
				if (a.Priority == b.Priority)
				{
					return a.LocalizedTitle.CompareTo(b.LocalizedTitle);
				}
				return a.Priority.CompareTo(b.Priority);
			});
			DebugSystem.Log(string.Concat(new object[]
			{
				"Loaded merchant store: ",
				text,
				" found ",
				list.Count,
				" items."
			}), LogType.Log);
			return list;
		}

		// Token: 0x060041ED RID: 16877 RVA: 0x0015AE74 File Offset: 0x00159074
		public void OnOpportunity(ActiveFusionOpportunity activeOpportunity)
		{
			if (activeOpportunity == null || activeOpportunity.Opportunity.NPC == null || this._controller == null)
			{
				DebugSystem.LogError("Null data when trying to handle opportunity!");
				return;
			}
			this._controller.ShowMerchantModal(activeOpportunity.Opportunity.NPC);
		}

		// Token: 0x060041EE RID: 16878 RVA: 0x0015AECC File Offset: 0x001590CC
		private string InternalNameToStoreSet(string name)
		{
			return name.ToLower().Replace("/", "_");
		}

		// Token: 0x040048E3 RID: 18659
		private const string MERCHANT_CATEGORY = "merchant";

		// Token: 0x040048E4 RID: 18660
		private GameStoreManager gameStoreManager;

		// Token: 0x040048E5 RID: 18661
		private MerchantController _controller;
	}
}
