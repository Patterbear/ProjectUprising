using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000967 RID: 2407
public class CurrencyInfoController : FusionScreenUI
{
	// Token: 0x17000BFB RID: 3067
	// (get) Token: 0x0600487A RID: 18554 RVA: 0x00175530 File Offset: 0x00173730
	// (set) Token: 0x0600487B RID: 18555 RVA: 0x00175538 File Offset: 0x00173738
	public GameStorePricing Pricing
	{
		get
		{
			return this._pricing;
		}
		set
		{
			this._pricing = value;
			this.RenderState();
		}
	}

	// Token: 0x0600487C RID: 18556 RVA: 0x00175548 File Offset: 0x00173748
	private void RenderState()
	{
		if (this._pricing == null)
		{
			DebugSystem.LogError("Pricing is null, could not render!");
			return;
		}
		bool flag = this._pricing.Buy.Count > 1;
		this.dualCurrencyContainer.SetActive(flag);
		this.singularCurrencyContainer.SetActive(!flag);
		if (flag)
		{
			int num = 0;
			foreach (UICurrency uicurrency in this.dualCurrencies)
			{
				uicurrency.SetRedeemer(this._pricing.Buy[num], true);
				num++;
			}
		}
		else
		{
			this.singularCurrency.SetRedeemer(this._pricing.Buy[0], true);
		}
	}

	// Token: 0x0600487D RID: 18557 RVA: 0x00175634 File Offset: 0x00173834
	public void HandleCurrencyClicked()
	{
		if (this._pricing != null && this._pricing.Buy.Count > 0)
		{
			this.currencyButton.OnButtonClick();
			if (this.currencyButton.Instance != null)
			{
				UICurrencyContainer component = this.currencyButton.Instance.GetComponent<UICurrencyContainer>();
				UICurrencyContainer.eCurrencyTab tab = UICurrencyContainer.eCurrencyTab.General;
				if (this._pricing.Buy[0].Type == "charactershards")
				{
					tab = UICurrencyContainer.eCurrencyTab.Faction;
					foreach (object obj in Enum.GetValues(typeof(eTrophyType)))
					{
						string shardString = ((eTrophyType)((int)obj)).GetShardString();
						if (shardString == this._pricing.Buy[0].Data)
						{
							tab = UICurrencyContainer.eCurrencyTab.Trophies;
							break;
						}
					}
				}
				component.SetTab(tab);
			}
		}
	}

	// Token: 0x04004DBF RID: 19903
	public GameObject singularCurrencyContainer;

	// Token: 0x04004DC0 RID: 19904
	public GameObject dualCurrencyContainer;

	// Token: 0x04004DC1 RID: 19905
	public UICurrency singularCurrency;

	// Token: 0x04004DC2 RID: 19906
	public List<UICurrency> dualCurrencies;

	// Token: 0x04004DC3 RID: 19907
	public FusionUIButtonController currencyButton;

	// Token: 0x04004DC4 RID: 19908
	private GameStorePricing _pricing;
}
