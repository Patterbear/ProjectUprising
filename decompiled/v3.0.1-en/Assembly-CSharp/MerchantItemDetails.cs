using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200077C RID: 1916
public class MerchantItemDetails : MerchantItemBase
{
	// Token: 0x17000786 RID: 1926
	// (get) Token: 0x0600380F RID: 14351 RVA: 0x0013C748 File Offset: 0x0013A948
	protected override bool ShouldUseRewardIcons
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003810 RID: 14352 RVA: 0x0013C74C File Offset: 0x0013A94C
	public void Setup(MerchantItem item, System.Action<MerchantItem> buyItem = null)
	{
		base.Setup(item);
		this.buyItem = buyItem;
	}

	// Token: 0x06003811 RID: 14353 RVA: 0x0013C75C File Offset: 0x0013A95C
	public void BuyItem()
	{
		if (this.buyItem != null)
		{
			this.buyItem(base.Item);
		}
	}

	// Token: 0x06003812 RID: 14354 RVA: 0x0013C77C File Offset: 0x0013A97C
	public void ShowCurrencyInfoForSelected()
	{
		GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/Merchant/UI_CurrencyInfo_Popup", UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center), false);
		gameObject.GetComponent<CurrencyInfoController>().Pricing = base.Item.Pricing;
	}

	// Token: 0x06003813 RID: 14355 RVA: 0x0013C7B8 File Offset: 0x0013A9B8
	protected override void RenderItemDetails()
	{
		this.requirementsLabel.LiteralText = base.Item.LocalizedRequirements;
		this.purchaseButton.isEnabled = (base.Item.MeetsRequirements || !base.Item.PreventPurchaseWithRequirements);
		this.descriptionLabel.LiteralText = base.Item.LocalizedDescription;
		this.itemName.LiteralText = base.Item.LocalizedTitle;
		if (this._rewardIcon != null)
		{
			UnityEngine.Object.Destroy(this._rewardIcon.gameObject);
		}
		if (base.Item.Item is AbilityModel || base.Item.UseBasicTexture)
		{
			this.itemIcon.gameObject.SetActive(true);
			this.itemIcon.SetTexture(base.Item.Image, string.Empty);
		}
		else
		{
			this.itemIcon.gameObject.SetActive(false);
			this._rewardIcon = RewardIcon.Create(this.iconLocator, base.Item.Redeemer, false, false);
		}
		this.currentAmountContainer.SetActive(!base.Item.OwnItem);
		this.infoButtonContainer.SetActive(!base.Item.OwnItem);
		GameStoreManager manager = Hub.Instance.GetManager<GameStoreManager>();
		GameStoreReceipt gameStoreReceipt;
		if (manager.GameStoreReceipts.TryGetValue(base.Item.StoreItem.Name, out gameStoreReceipt))
		{
			this.purchaseButton.gameObject.SetActive(!base.Item.OwnItem && gameStoreReceipt.IsItemPurchasable());
			this.timedPurchaseButton.gameObject.SetActive(!base.Item.OwnItem && !gameStoreReceipt.IsItemPurchasable() && !gameStoreReceipt.IsExhausted);
			if (this.itemRechargeCountdown != null && !gameStoreReceipt.IsExhausted)
			{
				this.itemRechargeCountdown.SetExpiration(string.Empty, gameStoreReceipt.NextGrowthTime, "ID_UI_AVAILABLE");
				UICountdown uicountdown = this.itemRechargeCountdown;
				uicountdown.onExpired = (System.Action)Delegate.Combine(uicountdown.onExpired, new System.Action(delegate()
				{
					this.purchaseButton.gameObject.SetActive(!base.Item.OwnItem);
					this.timedPurchaseButton.gameObject.SetActive(false);
				}));
			}
		}
		else
		{
			this.purchaseButton.gameObject.SetActive(!base.Item.OwnItem);
			this.timedPurchaseButton.gameObject.SetActive(false);
		}
		this.genericDetails.gameObject.SetActive(base.Item.IsGeneric);
		this.abilityDetails.gameObject.SetActive(!base.Item.IsGeneric);
		if (base.Item.IsGeneric)
		{
			this.genericDetails.Setup(base.Item);
		}
		else
		{
			this.abilityDetails.Setup(base.Item);
		}
		Coroutines.NextFrame(delegate
		{
			if (this == null)
			{
				return;
			}
			this.detailsTable.Reposition();
		});
	}

	// Token: 0x06003814 RID: 14356 RVA: 0x0013CAAC File Offset: 0x0013ACAC
	protected override void RenderPricing()
	{
		base.RenderPricing();
		if (this.singularCurrencyAmountContainer != null)
		{
			this.singularCurrencyAmountContainer.SetActive(!base.MultiPurchase);
		}
		if (this.dualCurrencyAmountContainer != null)
		{
			this.dualCurrencyAmountContainer.SetActive(base.MultiPurchase);
		}
		if (this.singlePurchaseGroup != null)
		{
			this.singlePurchaseGroup.SetActive(!base.MultiPurchase);
		}
		if (this.multiPurchaseGroup != null)
		{
			this.multiPurchaseGroup.SetActive(base.MultiPurchase);
		}
		if (base.MultiPurchase && this.dualCurrenciesAmount != null)
		{
			int num = 0;
			foreach (UICurrency uicurrency in this.dualCurrenciesAmount)
			{
				uicurrency.SetCurrentAmount(base.Item.GetPricing(num), true);
				num++;
			}
		}
		else if (!base.MultiPurchase && this.singularCurrencyAmount != null && this.singularCurrencyAmount != null)
		{
			this.singularCurrencyAmount.SetCurrentAmount(base.Item.GetPricing(0), false);
		}
	}

	// Token: 0x06003815 RID: 14357 RVA: 0x0013CC18 File Offset: 0x0013AE18
	private void OnDestroy()
	{
		this.buyItem = null;
	}

	// Token: 0x040040FE RID: 16638
	public FusionIcon itemIcon;

	// Token: 0x040040FF RID: 16639
	public GameObject iconLocator;

	// Token: 0x04004100 RID: 16640
	public UILabel itemName;

	// Token: 0x04004101 RID: 16641
	public UILabel descriptionLabel;

	// Token: 0x04004102 RID: 16642
	public UILabel requirementsLabel;

	// Token: 0x04004103 RID: 16643
	public GameObject currentAmountContainer;

	// Token: 0x04004104 RID: 16644
	public GameObject infoButtonContainer;

	// Token: 0x04004105 RID: 16645
	public UITable detailsTable;

	// Token: 0x04004106 RID: 16646
	public UICountdown itemRechargeCountdown;

	// Token: 0x04004107 RID: 16647
	public UILabel itemFactionName;

	// Token: 0x04004108 RID: 16648
	public UISprite itemFactionSprite;

	// Token: 0x04004109 RID: 16649
	public GameObject multiPurchaseGroup;

	// Token: 0x0400410A RID: 16650
	public GameObject singlePurchaseGroup;

	// Token: 0x0400410B RID: 16651
	public GenericItemDetails genericDetails;

	// Token: 0x0400410C RID: 16652
	public AbilityItemDetails abilityDetails;

	// Token: 0x0400410D RID: 16653
	public UICurrency singularCurrencyAmount;

	// Token: 0x0400410E RID: 16654
	public List<UICurrency> dualCurrenciesAmount;

	// Token: 0x0400410F RID: 16655
	public GameObject dualCurrencyAmountContainer;

	// Token: 0x04004110 RID: 16656
	public GameObject singularCurrencyAmountContainer;

	// Token: 0x04004111 RID: 16657
	public UIButton timedPurchaseButton;

	// Token: 0x04004112 RID: 16658
	private RewardIcon _rewardIcon;

	// Token: 0x04004113 RID: 16659
	private System.Action<MerchantItem> buyItem;
}
