using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200095D RID: 2397
public class GeneralCurrencyPanelUI : MonoBehaviour, ITooltippable<CurrencyTooltipData>, ITooltippable
{
	// Token: 0x17000BEF RID: 3055
	// (get) Token: 0x0600483C RID: 18492 RVA: 0x00173EE0 File Offset: 0x001720E0
	CurrencyTooltipData ITooltippable<CurrencyTooltipData>.TooltipData
	{
		get
		{
			return this._data;
		}
	}

	// Token: 0x0600483D RID: 18493 RVA: 0x00173EE8 File Offset: 0x001720E8
	public void OnTooltipped(ITooltipController tooltip)
	{
	}

	// Token: 0x0600483E RID: 18494 RVA: 0x00173EEC File Offset: 0x001720EC
	public void SetCurrency(ProfileManager.eCurrencyType currencyType)
	{
		RedeemerItem redeemer = new RedeemerItem(null);
		switch (currencyType)
		{
		case ProfileManager.eCurrencyType.Hard:
			redeemer = new RedeemerItem("hc", string.Empty, 0, null);
			break;
		case ProfileManager.eCurrencyType.Gold:
			redeemer = new RedeemerItem("charactergold", string.Empty, 0, null);
			break;
		case ProfileManager.eCurrencyType.Social:
			redeemer = new RedeemerItem("sc", string.Empty, 0, null);
			break;
		}
		this.currency.SetCurrentAmount(redeemer, false);
		this._data = new CurrencyTooltipData();
		this._data.redeemer = redeemer;
	}

	// Token: 0x0600483F RID: 18495 RVA: 0x00173F84 File Offset: 0x00172184
	public void SetTrophyType(eTrophyType trophyType)
	{
		this.SetShard(trophyType.GetShardString());
	}

	// Token: 0x06004840 RID: 18496 RVA: 0x00173F94 File Offset: 0x00172194
	public void SetBattlePlans()
	{
		RedeemerItem redeemer = new RedeemerItem("characterbattleplans", string.Empty, 0, null);
		this.currency.SetCurrentAmount(redeemer, false);
		this._data = new CurrencyTooltipData();
		this._data.redeemer = redeemer;
	}

	// Token: 0x06004841 RID: 18497 RVA: 0x00173FD8 File Offset: 0x001721D8
	public void SetHoloDisc()
	{
		this.SetShard("Currency/Holodisc/1");
	}

	// Token: 0x06004842 RID: 18498 RVA: 0x00173FE8 File Offset: 0x001721E8
	public void SetShard(string shardType)
	{
		this._data = new CurrencyTooltipData();
		this._data.redeemer = new RedeemerItem("charactershards", shardType, 0, null);
		this.currency.SetCurrentAmount(this._data.redeemer, false);
	}

	// Token: 0x04004D85 RID: 19845
	public UICurrency currency;

	// Token: 0x04004D86 RID: 19846
	private CurrencyTooltipData _data;
}
