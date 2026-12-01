using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A59 RID: 2649
public class RequirementsController : FusionScreenUI
{
	// Token: 0x17000D0B RID: 3339
	// (get) Token: 0x0600510B RID: 20747 RVA: 0x001A0B2C File Offset: 0x0019ED2C
	// (set) Token: 0x0600510C RID: 20748 RVA: 0x001A0B34 File Offset: 0x0019ED34
	public GameStorePricing Pricing
	{
		get
		{
			return this._pricing;
		}
		set
		{
			this._pricing = value;
			this.RenderPricing();
		}
	}

	// Token: 0x0600510D RID: 20749 RVA: 0x001A0B44 File Offset: 0x0019ED44
	public void ShowCurrencyInfoForSelected()
	{
		if (this._pricing == null)
		{
			DebugSystem.LogError("Pricing is null, can not show popup!");
			return;
		}
		GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/Merchant/UI_CurrencyInfo_Popup", UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center), false);
		gameObject.GetComponent<CurrencyInfoController>().Pricing = this._pricing;
		base.Close();
	}

	// Token: 0x0600510E RID: 20750 RVA: 0x001A0B98 File Offset: 0x0019ED98
	private void RenderPricing()
	{
		if (this._pricing == null || this._pricing.Buy.Count == 0 || this._pricing.Buy.Count > 2)
		{
			DebugSystem.LogError("Invalid pricing!");
			return;
		}
		bool flag = StoreHelper.CanBuyItems(this._pricing, eBuyLocation.InStore);
		this.storeButton.gameObject.SetActive(flag);
		this.continueButton.gameObject.SetActive(!flag);
		this.buyInStoreLabel.gameObject.SetActive(flag);
		bool flag2 = this._pricing.Buy.Count > 1;
		this.dualCurrencyContainer.SetActive(flag2);
		this.singularCurrencyContainer.SetActive(!flag2);
		if (flag2)
		{
			int num = 0;
			foreach (UICurrency uicurrency in this.dualCurrencies)
			{
				uicurrency.SetRedeemer(this._pricing.Buy[num], false);
				num++;
			}
		}
		else
		{
			this.singularCurrency.SetRedeemer(this._pricing.Buy[0], false);
		}
	}

	// Token: 0x040055A9 RID: 21929
	public UILabel buyInStoreLabel;

	// Token: 0x040055AA RID: 21930
	public UIButton storeButton;

	// Token: 0x040055AB RID: 21931
	public UIButton continueButton;

	// Token: 0x040055AC RID: 21932
	public UICurrency singularCurrency;

	// Token: 0x040055AD RID: 21933
	public List<UICurrency> dualCurrencies;

	// Token: 0x040055AE RID: 21934
	public GameObject singularCurrencyContainer;

	// Token: 0x040055AF RID: 21935
	public GameObject dualCurrencyContainer;

	// Token: 0x040055B0 RID: 21936
	private GameStorePricing _pricing;
}
