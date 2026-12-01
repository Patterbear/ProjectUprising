using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000961 RID: 2401
public class RecurringOfferPanelUI : MonoBehaviour, ITooltippable<RecurringOfferTooltipData>, ITooltippable
{
	// Token: 0x17000BFA RID: 3066
	// (get) Token: 0x06004857 RID: 18519 RVA: 0x001744C8 File Offset: 0x001726C8
	public RecurringOfferTooltipData TooltipData
	{
		get
		{
			return new RecurringOfferTooltipData
			{
				type = this._type
			};
		}
	}

	// Token: 0x06004858 RID: 18520 RVA: 0x001744EC File Offset: 0x001726EC
	public void SetRecurringOffer(RecurringOfferPanelUI.eRecurringOfferType type)
	{
		if (type != RecurringOfferPanelUI.eRecurringOfferType.None)
		{
			this.titleLabel.text = StoreHelper.RecurringOfferToName(type);
			this.image.LoadMainTexture(StoreHelper.RecurringOfferToIcon(type));
			this.sprite.gameObject.SetActive(false);
			TooltipHandler component = base.GetComponent<TooltipHandler>();
			component._tooltipType = TooltipHandler.eTooltipType.RecurringOffer;
			component.onShortClick = (component.onShortClick ?? new List<EventDelegate>());
			component.onShortClick.Add(new EventDelegate(new EventDelegate.Callback(this.GoToStore)));
		}
		this._type = type;
		this.amountLabel.text = "ID_UI_AVAILABLE";
		this.Update();
	}

	// Token: 0x06004859 RID: 18521 RVA: 0x00174594 File Offset: 0x00172794
	private int GetEndTime()
	{
		RecurringOfferPanelUI.eRecurringOfferType type = this._type;
		if (type == RecurringOfferPanelUI.eRecurringOfferType.CreditExchange)
		{
			return ProfileManager.Instance.CreditExchangeCooldownEnd;
		}
		if (type != RecurringOfferPanelUI.eRecurringOfferType.Subscription)
		{
			return -1;
		}
		return ProfileManager.Instance.SubscriptionCooldownEnd;
	}

	// Token: 0x0600485A RID: 18522 RVA: 0x001745D4 File Offset: 0x001727D4
	private void GoToStore()
	{
		if (this._type == RecurringOfferPanelUI.eRecurringOfferType.CreditExchange)
		{
			StoreUIController.ShowStoreOnItem(eShopScreen.Moonstones, -1);
		}
		else if (this._type == RecurringOfferPanelUI.eRecurringOfferType.Subscription)
		{
			StoreUIController.ShowStoreOnItem(eShopScreen.Moonstones, 0);
		}
	}

	// Token: 0x0600485B RID: 18523 RVA: 0x00174604 File Offset: 0x00172804
	private void Update()
	{
		if (this._type != RecurringOfferPanelUI.eRecurringOfferType.None)
		{
			int endTime = this.GetEndTime();
			if (endTime < EB.Time.Now && !this._isAvailable)
			{
				this.prefixLabel.LiteralText = string.Empty;
				this.amountLabel.text = "ID_UI_AVAILABLE";
				this._isAvailable = true;
			}
			else if (endTime >= EB.Time.Now)
			{
				this._isAvailable = false;
				TimeSpan timeLeft = EB.Time.FromPosixTime(endTime).Subtract(DateTime.UtcNow);
				if (timeLeft.TotalDays >= 1.0 && (!this._isDays || string.IsNullOrEmpty(this.prefixLabel.text)))
				{
					this.prefixLabel.text = "ID_UI_REMAINING";
					this._isDays = true;
				}
				else if (timeLeft.TotalDays < 1.0 && (this._isDays || string.IsNullOrEmpty(this.prefixLabel.text)))
				{
					this.prefixLabel.text = "ID_UI_AVAILABLEIN";
					this._isDays = false;
				}
				this.amountLabel.LiteralText = UIUtils.GetLocalizedEndsInText(timeLeft, this._type == RecurringOfferPanelUI.eRecurringOfferType.Subscription);
			}
		}
	}

	// Token: 0x0600485C RID: 18524 RVA: 0x00174744 File Offset: 0x00172944
	public void OnTooltipped(ITooltipController tooltip)
	{
	}

	// Token: 0x04004D94 RID: 19860
	public UILabel titleLabel;

	// Token: 0x04004D95 RID: 19861
	public UILabel prefixLabel;

	// Token: 0x04004D96 RID: 19862
	public UILabel amountLabel;

	// Token: 0x04004D97 RID: 19863
	public UITextureAsync image;

	// Token: 0x04004D98 RID: 19864
	public UISprite sprite;

	// Token: 0x04004D99 RID: 19865
	private RecurringOfferPanelUI.eRecurringOfferType _type;

	// Token: 0x04004D9A RID: 19866
	private bool _isDays;

	// Token: 0x04004D9B RID: 19867
	private bool _isAvailable = true;

	// Token: 0x02000962 RID: 2402
	public enum eRecurringOfferType
	{
		// Token: 0x04004D9D RID: 19869
		None,
		// Token: 0x04004D9E RID: 19870
		CreditExchange,
		// Token: 0x04004D9F RID: 19871
		Subscription
	}
}
