using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000AE8 RID: 2792
public class UICurrency : MonoBehaviour, ITooltippable<CurrencyTooltipData>, ITooltippable
{
	// Token: 0x17000DA7 RID: 3495
	// (get) Token: 0x06005575 RID: 21877 RVA: 0x001B8298 File Offset: 0x001B6498
	CurrencyTooltipData ITooltippable<CurrencyTooltipData>.TooltipData
	{
		get
		{
			return this._data;
		}
	}

	// Token: 0x06005576 RID: 21878 RVA: 0x001B82A0 File Offset: 0x001B64A0
	public void SetRedeemer(RedeemerItem redeemer, bool useRewardIcon = false)
	{
		this._redeemer = redeemer;
		this._data = new CurrencyTooltipData();
		this._data.redeemer = this._redeemer;
		this.UpdateCurrencyState();
		if (useRewardIcon && redeemer.Type == "genericequipment")
		{
			if (this.iconTexture != null && this.iconSprite != null)
			{
				this.iconTexture.enabled = false;
				this.iconSprite.gameObject.SetActive(false);
			}
			if (this._rewardIcon != null)
			{
				UnityEngine.Object.Destroy(this._rewardIcon.gameObject);
			}
			this._rewardIcon = RewardIcon.Create(this.iconTexture.gameObject, this._redeemer, false, false);
		}
		else
		{
			bool flag = StoreHelper.ItemUsesTexture(redeemer);
			if (this.iconTexture != null && this.iconSprite != null)
			{
				this.iconTexture.enabled = true;
				this.iconTexture.gameObject.SetActive(flag);
				this.iconSprite.gameObject.SetActive(!flag);
				string text = StoreHelper.CurrencyToIcon(redeemer);
				if (flag)
				{
					this.iconTexture.LoadMainTexture(text);
				}
				else
				{
					this.iconSprite.spriteName = text;
				}
			}
		}
		if (this.displayName != null)
		{
			this.displayName.text = StoreHelper.CurrencyToName(redeemer);
		}
		if (this.description != null)
		{
			this.description.text = StoreHelper.CurrencyToDescription(redeemer);
		}
		if (this.ownedAmount != null)
		{
			this.ownedAmount.LiteralText = string.Empty + StoreHelper.CurrencyToQuantityOwned(redeemer);
		}
	}

	// Token: 0x06005577 RID: 21879 RVA: 0x001B8470 File Offset: 0x001B6670
	public void UpdateOwnedAmount()
	{
		if (this.ownedAmount != null)
		{
			this.ownedAmount.LiteralText = string.Empty + StoreHelper.CurrencyToQuantityOwned(this._redeemer);
		}
	}

	// Token: 0x06005578 RID: 21880 RVA: 0x001B84B4 File Offset: 0x001B66B4
	public void SetCurrentAmount(RedeemerItem redeemer, bool useRewardIcon = false)
	{
		this.SetRedeemer(redeemer, useRewardIcon);
		this._data = new CurrencyTooltipData();
		this._data.redeemer = (this._redeemer ?? redeemer);
		if (this.amount != null)
		{
			this.amount.color = this.validColor;
			this.amount.LiteralText = StoreHelper.CurrencyToQuantityOwned(redeemer) + string.Empty;
		}
	}

	// Token: 0x06005579 RID: 21881 RVA: 0x001B8530 File Offset: 0x001B6730
	public void SetRecurringOffer(RecurringOfferPanelUI.eRecurringOfferType type)
	{
		if (this.displayName != null)
		{
			this.displayName.text = StoreHelper.RecurringOfferToName(type);
		}
		if (this.description != null)
		{
			FusionGlobalSettingsData settings = Hub.Instance.GetManager<FusionGlobalSettingsManager>().Settings;
			this.description.LiteralText = string.Format(GlobalStringData.GetLocalizedString(StoreHelper.RecurringOfferToDescription(type), true), settings.SubscriptionDailyAmount, settings.SubscriptionDurationInDays);
		}
		if (this.iconTexture != null)
		{
			this.iconTexture.LoadMainTexture(StoreHelper.RecurringOfferToIcon(type));
		}
		if (this.iconSprite != null)
		{
			this.iconSprite.spriteName = string.Empty;
		}
		if (this.ownedAmount != null)
		{
			this.ownedAmount.transform.parent.gameObject.SetActive(false);
		}
	}

	// Token: 0x0600557A RID: 21882 RVA: 0x001B8624 File Offset: 0x001B6824
	public void OnTooltipped(ITooltipController tooltip)
	{
	}

	// Token: 0x0600557B RID: 21883 RVA: 0x001B8628 File Offset: 0x001B6828
	private void Start()
	{
		if (this.useUpdateLoop)
		{
			this._updateHandle = Coroutines.SetInterval(new EB.Action(this.Tick), 1000);
		}
	}

	// Token: 0x0600557C RID: 21884 RVA: 0x001B8654 File Offset: 0x001B6854
	private void Tick()
	{
		this.UpdateCurrencyState();
	}

	// Token: 0x0600557D RID: 21885 RVA: 0x001B865C File Offset: 0x001B685C
	private void OnDestroy()
	{
		if (this._updateHandle != null)
		{
			Coroutines.ClearInterval(this._updateHandle);
			this._updateHandle = null;
		}
	}

	// Token: 0x0600557E RID: 21886 RVA: 0x001B867C File Offset: 0x001B687C
	private void UpdateCurrencyState()
	{
		if (this._redeemer == null)
		{
			return;
		}
		if (this.amount != null)
		{
			bool flag = StoreHelper.CharacterHasCurrency(this._redeemer);
			this.amount.color = ((!flag) ? this.invalidColor : this.validColor);
			this.amount.LiteralText = this._redeemer.Quantity + string.Empty;
		}
	}

	// Token: 0x04005A54 RID: 23124
	private const int UPDATE_INTERVAL = 1000;

	// Token: 0x04005A55 RID: 23125
	public Color validColor = Color.grey;

	// Token: 0x04005A56 RID: 23126
	public Color invalidColor = Color.red;

	// Token: 0x04005A57 RID: 23127
	public UILabel ownedAmount;

	// Token: 0x04005A58 RID: 23128
	public UILabel displayName;

	// Token: 0x04005A59 RID: 23129
	public UILabel description;

	// Token: 0x04005A5A RID: 23130
	public UILabel amount;

	// Token: 0x04005A5B RID: 23131
	public UISprite iconSprite;

	// Token: 0x04005A5C RID: 23132
	public UITextureAsync iconTexture;

	// Token: 0x04005A5D RID: 23133
	private RewardIcon _rewardIcon;

	// Token: 0x04005A5E RID: 23134
	public bool useUpdateLoop;

	// Token: 0x04005A5F RID: 23135
	private RedeemerItem _redeemer;

	// Token: 0x04005A60 RID: 23136
	private object _updateHandle;

	// Token: 0x04005A61 RID: 23137
	private CurrencyTooltipData _data;
}
