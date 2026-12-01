using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200077D RID: 1917
[Tutorial("Merchant Purchase Confirmation", null, null, false, -1, null)]
public class MerchantPopupController : FusionScreenUI
{
	// Token: 0x140000AD RID: 173
	// (add) Token: 0x06003819 RID: 14361 RVA: 0x0013CCA8 File Offset: 0x0013AEA8
	// (remove) Token: 0x0600381A RID: 14362 RVA: 0x0013CCC4 File Offset: 0x0013AEC4
	public event System.Action<bool> onPurchased = delegate(bool success)
	{
	};

	// Token: 0x17000787 RID: 1927
	// (get) Token: 0x0600381B RID: 14363 RVA: 0x0013CCE0 File Offset: 0x0013AEE0
	// (set) Token: 0x0600381C RID: 14364 RVA: 0x0013CCE8 File Offset: 0x0013AEE8
	public MerchantItem Item
	{
		get
		{
			return this._item;
		}
		set
		{
			this._item = value;
			this.RenderPricing();
		}
	}

	// Token: 0x0600381D RID: 14365 RVA: 0x0013CCF8 File Offset: 0x0013AEF8
	public void PurchaseItem()
	{
		MerchantManager manager = Hub.Instance.GetManager<MerchantManager>();
		if (manager != null)
		{
			DebugSystem.Log("Buying Merchant Item ...", LogType.Log);
			this.purchaseButton.enabled = false;
			base.SetAllowBackAndClose(false);
			if (this.Item.Item == null)
			{
				manager.PurchaseItem(this.Item.Pricing, new EB.Action<List<RedeemerItem>>(this.OnMisteryBoxPurchased));
			}
			else
			{
				manager.PurchaseItem(this.Item.Pricing, new EB.Action<bool>(this.OnItemPurchased));
			}
		}
		else
		{
			DebugSystem.LogError("Could not find merchant manager to purchase merchant item!");
		}
	}

	// Token: 0x0600381E RID: 14366 RVA: 0x0013CD94 File Offset: 0x0013AF94
	private void OnMisteryBoxPurchased(List<RedeemerItem> items)
	{
		items.RemoveAll((RedeemerItem redeemer) => redeemer.Action == "spend");
		StoryQuestLineRewardsModalModel.QueueRewardModal(items, string.Empty, true, "ID_UIPREFAB_Cart_Results");
		StoryQuestLineRewardsModalModel.ShowRewardModals(delegate
		{
			this.OnItemPurchased(items.Count > 0);
		});
		base.KeepHidden = true;
	}

	// Token: 0x0600381F RID: 14367 RVA: 0x0013CE0C File Offset: 0x0013B00C
	private void OnItemPurchased(bool success)
	{
		base.SetAllowBackAndClose(true);
		if (this.onPurchased != null)
		{
			this.onPurchased(success);
			base.Close();
		}
	}

	// Token: 0x06003820 RID: 14368 RVA: 0x0013CE40 File Offset: 0x0013B040
	private void RenderPricing()
	{
		if (this.Item.Pricing == null || this.Item.Pricing.Buy.Count == 0 || this.Item.Pricing.Buy.Count > 2)
		{
			DebugSystem.LogError("Invalid pricing!");
			return;
		}
		bool flag = this.Item.Pricing.Buy.Count > 1;
		this.dualCurrencyContainer.SetActive(flag);
		this.singularCurrencyContainer.SetActive(!flag);
		if (flag)
		{
			int num = 0;
			foreach (UICurrency uicurrency in this.dualCurrencies)
			{
				uicurrency.SetRedeemer(this.Item.Pricing.Buy[num], false);
				num++;
			}
		}
		else
		{
			this.singularCurrency.SetRedeemer(this.Item.Pricing.Buy[0], false);
		}
	}

	// Token: 0x04004114 RID: 16660
	[Tutorial("Buy Button", null, null, true, -1, null)]
	public UIButton purchaseButton;

	// Token: 0x04004115 RID: 16661
	public UICurrency singularCurrency;

	// Token: 0x04004116 RID: 16662
	public List<UICurrency> dualCurrencies;

	// Token: 0x04004117 RID: 16663
	public GameObject singularCurrencyContainer;

	// Token: 0x04004118 RID: 16664
	public GameObject dualCurrencyContainer;

	// Token: 0x04004119 RID: 16665
	private MerchantItem _item;
}
