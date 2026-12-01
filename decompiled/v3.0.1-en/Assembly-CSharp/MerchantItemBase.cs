using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200077A RID: 1914
public abstract class MerchantItemBase : MonoBehaviour
{
	// Token: 0x17000782 RID: 1922
	// (get) Token: 0x060037FD RID: 14333 RVA: 0x0013C2F0 File Offset: 0x0013A4F0
	protected virtual bool ShouldUseRewardIcons
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000783 RID: 1923
	// (get) Token: 0x060037FE RID: 14334 RVA: 0x0013C2F4 File Offset: 0x0013A4F4
	// (set) Token: 0x060037FF RID: 14335 RVA: 0x0013C2FC File Offset: 0x0013A4FC
	public MerchantItem Item { get; private set; }

	// Token: 0x17000784 RID: 1924
	// (get) Token: 0x06003800 RID: 14336 RVA: 0x0013C308 File Offset: 0x0013A508
	protected bool MultiPurchase
	{
		get
		{
			return this.Item.TotalPricings > 1;
		}
	}

	// Token: 0x06003801 RID: 14337 RVA: 0x0013C318 File Offset: 0x0013A518
	protected void Setup(MerchantItem item)
	{
		this.Item = item;
		this.Refresh();
	}

	// Token: 0x06003802 RID: 14338
	protected abstract void RenderItemDetails();

	// Token: 0x06003803 RID: 14339 RVA: 0x0013C328 File Offset: 0x0013A528
	protected virtual void Refresh()
	{
		this.RenderItemDetails();
		this.RenderPricing();
	}

	// Token: 0x06003804 RID: 14340 RVA: 0x0013C338 File Offset: 0x0013A538
	protected virtual void RenderPricing()
	{
		this.ownedContainer.SetActive(this.Item.OwnItem);
		this.costContainer.SetActive(!this.Item.OwnItem);
		this.singularCurrencyContainer.SetActive(!this.MultiPurchase);
		this.dualCurrencyContainer.SetActive(this.MultiPurchase);
		if (this.MultiPurchase)
		{
			int num = 0;
			foreach (UICurrency uicurrency in this.dualCurrencies)
			{
				uicurrency.SetRedeemer(this.Item.GetPricing(num), this.ShouldUseRewardIcons);
				num++;
			}
		}
		else
		{
			this.singularCurrency.SetRedeemer(this.Item.GetPricing(0), this.ShouldUseRewardIcons);
		}
	}

	// Token: 0x040040EB RID: 16619
	public GameObject costContainer;

	// Token: 0x040040EC RID: 16620
	public GameObject ownedContainer;

	// Token: 0x040040ED RID: 16621
	public GameObject dualCurrencyContainer;

	// Token: 0x040040EE RID: 16622
	public GameObject singularCurrencyContainer;

	// Token: 0x040040EF RID: 16623
	public List<UICurrency> dualCurrencies;

	// Token: 0x040040F0 RID: 16624
	public UICurrency singularCurrency;

	// Token: 0x040040F1 RID: 16625
	[Tutorial("Purchase Button", "ValidateAbilityPurchase", "EditAbility", true, -1, null)]
	public UIButton purchaseButton;
}
