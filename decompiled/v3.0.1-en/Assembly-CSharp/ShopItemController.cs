using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A8C RID: 2700
public class ShopItemController : CarouselPanel
{
	// Token: 0x140000E5 RID: 229
	// (add) Token: 0x06005323 RID: 21283 RVA: 0x001ACCA8 File Offset: 0x001AAEA8
	// (remove) Token: 0x06005324 RID: 21284 RVA: 0x001ACCC4 File Offset: 0x001AAEC4
	public event System.Action onAboutToPurchase;

	// Token: 0x140000E6 RID: 230
	// (add) Token: 0x06005325 RID: 21285 RVA: 0x001ACCE0 File Offset: 0x001AAEE0
	// (remove) Token: 0x06005326 RID: 21286 RVA: 0x001ACCFC File Offset: 0x001AAEFC
	public event System.Action<bool> onPurchaseCompleted;

	// Token: 0x06005327 RID: 21287 RVA: 0x001ACD18 File Offset: 0x001AAF18
	public override void SetData()
	{
		this._model = (base.Model as ShopItemCarouselPanelModel);
		if (this._model == null)
		{
			UnityEngine.Debug.LogError("Null item in list of payouts");
			return;
		}
		this._recurringRedeemer = this._model.RecurringRedeemer;
		bool isInCooldown = this._recurringRedeemer != null && this._recurringRedeemer.GetPrizeType().GetCurrentEndTime() > EB.Time.Now;
		this.itemName.LiteralText = this._model.Title;
		NGUITools.SetActive(this.amountContainer, this._model.ItemAmount != null);
		if (this._model.ItemAmount != null && this._model.ItemAmount.GetPrizeType() != PrizeData.PrizeType.HardCurrency)
		{
			NGUITools.SetActive(this.amountIcon.gameObject, false);
			this.itemAmountLabel.transform.localPosition.Set(0f, this.itemAmountLabel.transform.localPosition.y, this.itemAmountLabel.transform.localPosition.z);
		}
		this.itemAmountLabel.LiteralText = ((!(this._model.ItemAmount == null)) ? this._model.ItemAmount.Quantity.ToString() : string.Empty);
		this.SetupPriceLabel(isInCooldown);
		bool flag = !string.IsNullOrEmpty(this._model.Description) || (this._model.Items.Count > 1 && this._recurringRedeemer == null);
		NGUITools.SetActive(this.infoIcon, flag);
		if (flag)
		{
			this.itemDescription.LiteralText = this._model.Description;
		}
		else
		{
			Vector3 localPosition = this.priceButton.transform.localPosition;
			localPosition.x = 0f;
			this.priceButton.transform.localPosition = localPosition;
		}
		if (this._recurringRedeemer != null)
		{
			if (this._recurringRedeemer.GetPrizeType() == PrizeData.PrizeType.Subscription)
			{
				FusionGlobalSettingsData settings = Hub.Instance.GetManager<FusionGlobalSettingsManager>().Settings;
				this.specialDescription.LiteralText = string.Format(GlobalStringData.GetLocalizedString("ID_UI_SUBSCRIPTION_DESC", true), settings.SubscriptionDailyAmount, settings.SubscriptionDurationInDays);
				this.amountContainer.SetActive(false);
			}
			else if (this._recurringRedeemer.GetPrizeType() == PrizeData.PrizeType.Cooldown)
			{
				this.specialDescription.text = "ID_UI_CREDITEXCHANGE_DESC";
				this.amountContainer.SetActive(false);
			}
		}
		NGUITools.SetActive(this.featuredFrame, this._model.IsFeatured);
		UIAtlas atlas = this._model.Atlas;
		if (this.itemIcon.defaultGearSprite != null && atlas != null)
		{
			this.itemIcon.SetSprite(this._model.ArtPath, atlas);
		}
		else if (this._model.ArtPath.StartsWith("http") || this._model.ArtPath.Contains("Bundles/"))
		{
			this.itemIcon.SetTexture(this._model.ArtPath, string.Empty);
		}
		else
		{
			this.itemIcon.SetTexture(string.Format("Bundles/UI/UI_ShopItems/{0}.png", this._model.ArtPath), string.Empty);
		}
		Hashtable metadata = this._model.Metadata;
		if (metadata != null)
		{
			int num = Dot.Integer("art", metadata, 1);
			int num2 = Mathf.Clamp(num - 1, 0, this._vfxPrefab.Length - 1);
			ResourcesReference resourcesReference = this._vfxPrefab[num2];
			UIUtils.Insert(this.itemIcon.gearTexture, resourcesReference.PathWithoutExtension);
			ShopItemController.eBannerOption eBannerOption = (ShopItemController.eBannerOption)Dot.Integer("top_banner", metadata, 0);
			string text = ShopItemController.StringForBanner(eBannerOption);
			this.upperBanner.SetActive(eBannerOption != ShopItemController.eBannerOption.None);
			this.upperBannerLabel.text = text;
			if (this.upperBanner.activeSelf)
			{
				this.amountContainer.SetActive(false);
			}
			ShopItemController.eBannerOption eBannerOption2 = (ShopItemController.eBannerOption)Dot.Integer("bottom_banner", metadata, 0);
			string text2 = ShopItemController.StringForBanner(eBannerOption2);
			this.lowerBanner.SetActive(eBannerOption2 != ShopItemController.eBannerOption.None);
			this.lowerBannerLabel.text = text2;
			bool flag2 = 1 == Dot.Integer("background", metadata, 0);
			this.itemBackground.spriteName = ((!flag2) ? "BG_Panel_DarkGray" : "BG_Panel_BlueHighlighted");
			float num3 = Dot.Single("percent_discount", metadata, 0f);
			float num4 = Dot.Single("percent_bonus_moonstones", metadata, 0f);
			if (num3 > 0f || num4 > 0f)
			{
				this.lowerBanner.SetActive(true);
				if (num3 > 0f)
				{
					this.lowerBannerLabel.LiteralText = string.Format(GlobalStringData.GetLocalizedString("ID_UI_PERCENT_OFF", true), num3);
				}
				else if (num4 > 0f)
				{
					this.lowerBannerLabel.LiteralText = string.Format(GlobalStringData.GetLocalizedString("ID_UI_MORE_MOONSTONES", true), num4);
				}
			}
		}
		else
		{
			this.upperBanner.SetActive(false);
			this.lowerBanner.SetActive(this._model.OnSale);
			NGUITools.SetActive(this.descriptionLabel.gameObject, this._model.Expires);
		}
	}

	// Token: 0x06005328 RID: 21288 RVA: 0x001AD2B4 File Offset: 0x001AB4B4
	public void OnPriceButton()
	{
		if (this.HasEnoughCurrencyForItem())
		{
			if (this._model.CostType == ProfileManager.eCurrencyType.Real)
			{
				this.FireOnAboutToPurchaseEvent();
				this._model.Purchase(new System.Action<bool>(this.FireOnPurchaseCompletedEvent));
			}
			else
			{
				UIModalModel.ShowDialog(string.Format(GlobalStringData.GetLocalizedString("ID_UI_SHOP_BuyItemModal_Title", true), this._model.Title), string.Format(GlobalStringData.GetLocalizedString("ID_UI_SHOP_BuyItemModal_Body", true), this.GetCostDescription(), this._model.Title), delegate(eModalButtons button)
				{
					if (button == eModalButtons.Accept)
					{
						this.FireOnAboutToPurchaseEvent();
						this._model.Purchase(new System.Action<bool>(this.FireOnPurchaseCompletedEvent));
					}
				}, false, false, false);
			}
		}
		else
		{
			UIModalModel uimodalModel = new UIModalModel();
			uimodalModel.textTitle = string.Format(GlobalStringData.GetLocalizedString("ID_UI_SHOP_NotEnoughCurrencyModal_Title", true), this._model.CostType.GetLocalizedCurrencyName());
			uimodalModel.hasTextTitleBeenPreLocalized = true;
			uimodalModel.textBody = string.Format(GlobalStringData.GetLocalizedString("ID_UI_SHOP_NotEnoughCurrencyModal_Body", true), this._model.CostType.GetLocalizedCurrencyName(), this._model.CostType.GetCurrentAmount());
			uimodalModel.hasTextBodyBeenPreLocalized = true;
			uimodalModel.buttons[eModalButtons.Accept].isEnabled = (this._model.CostType == ProfileManager.eCurrencyType.Hard);
			uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_SHOP_BuyNow";
			uimodalModel.buttons[eModalButtons.Decline].isEnabled = false;
			uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
			uimodalModel.action = delegate(eModalButtons button)
			{
				if (button == eModalButtons.Accept)
				{
					StoreUIController.instance.SetScreen(eShopScreen.Moonstones, true);
				}
			};
			uimodalModel.closeWindowOnAnswer = true;
			uimodalModel.CreateAndShow();
		}
	}

	// Token: 0x06005329 RID: 21289 RVA: 0x001AD448 File Offset: 0x001AB648
	public void OnInfoButton()
	{
		if (this._model.Items.Count > 1 && this._recurringRedeemer == null)
		{
			new UIModalShopPackageModel
			{
				textTitle = this._model.Title,
				hasTextTitleBeenPreLocalized = true,
				textBody = this._model.Description,
				hasTextBodyBeenPreLocalized = true,
				redeemers = this._model.Items
			}.CreateAndShow();
		}
		else
		{
			if (this._ts != null)
			{
				return;
			}
			this._ts = TweenScale.Begin(this.itemIcon.transform.parent.gameObject, 0.2f, new Vector3(0f, 1f, 1f));
			this._ts.tweenGroup = 1;
			EventDelegate.Add(this._ts.onFinished, new EventDelegate.Callback(this.OnShrinkEnded));
			this.infoSprite.spriteName = ((!(this.infoSprite.spriteName == "SWK_Icon_Info")) ? "SWK_Icon_Info" : "SWK_Icon_ArrowBack");
		}
	}

	// Token: 0x0600532A RID: 21290 RVA: 0x001AD578 File Offset: 0x001AB778
	private void FireOnAboutToPurchaseEvent()
	{
		if (this.onAboutToPurchase != null)
		{
			this.onAboutToPurchase();
		}
	}

	// Token: 0x0600532B RID: 21291 RVA: 0x001AD590 File Offset: 0x001AB790
	private void FireOnPurchaseCompletedEvent(bool completionResult)
	{
		if (this.onPurchaseCompleted != null)
		{
			this.onPurchaseCompleted(completionResult);
		}
	}

	// Token: 0x0600532C RID: 21292 RVA: 0x001AD5AC File Offset: 0x001AB7AC
	private void Update()
	{
		if (this._model.Expires && !this._hasExpired)
		{
			TimeSpan timeLeft = this._model.TimeLeft;
			this.descriptionLabel.LiteralText = UIUtils.GetLocalizedEndsInText(timeLeft, false);
			this._hasExpired = (timeLeft.TotalSeconds <= 0.0);
		}
		if (this._recurringRedeemer != null)
		{
			int currentEndTime = this._recurringRedeemer.GetPrizeType().GetCurrentEndTime();
			if (currentEndTime >= EB.Time.Now)
			{
				this._recurringOfferAvailable = false;
				PrizeData.PrizeType prizeType = this._recurringRedeemer.GetPrizeType();
				if (prizeType == PrizeData.PrizeType.Subscription)
				{
					this.unavailableLabel.LiteralText = UIUtils.GetLocalizedCountdown(currentEndTime, "ID_UI_RENEWABLE_IN");
				}
				else if (prizeType == PrizeData.PrizeType.Cooldown)
				{
					this.unavailableLabel.LiteralText = UIUtils.GetLocalizedAvailableInText(currentEndTime);
				}
				this.priceButton.SetActive(false);
			}
			else if (!this._recurringOfferAvailable)
			{
				this._recurringOfferAvailable = true;
				this.unavailableLabel.LiteralText = string.Empty;
				this.priceButton.SetActive(true);
				this.SetupPriceLabel(false);
			}
		}
	}

	// Token: 0x0600532D RID: 21293 RVA: 0x001AD6D0 File Offset: 0x001AB8D0
	private void OnShrinkEnded()
	{
		UnityEngine.Object.Destroy(this._ts);
		this._ts = null;
		this._isShowingArt = !this._isShowingArt;
		NGUITools.SetActive(this.itemIcon.gameObject, this._isShowingArt);
		NGUITools.SetActive(this.vfxTarget, this._isShowingArt);
		NGUITools.SetActive(this.itemDescription.gameObject, !this._isShowingArt);
		TweenScale.Begin(this.itemIcon.transform.parent.gameObject, 0.2f, Vector3.one);
	}

	// Token: 0x0600532E RID: 21294 RVA: 0x001AD764 File Offset: 0x001AB964
	private void SetupPriceLabel(bool isInCooldown)
	{
		ProfileManager.eCurrencyType costType = this._model.CostType;
		NGUITools.SetActive(this.itemPriceIcon.gameObject, costType != ProfileManager.eCurrencyType.Real && costType != ProfileManager.eCurrencyType.None && !isInCooldown);
		this.itemPriceIcon.spriteName = costType.GetSpriteName();
		if (costType == ProfileManager.eCurrencyType.Real || costType == ProfileManager.eCurrencyType.None)
		{
			Vector3 localPosition = this.itemPriceLabel.transform.localPosition;
			localPosition.x = 0f;
			this.itemPriceLabel.transform.localPosition = localPosition;
		}
		this.itemPriceLabel.LiteralText = ((!isInCooldown) ? this._model.CostAmount : UIUtils.GetLocalizedEndsInTextFromPosix(this._recurringRedeemer.GetPrizeType().GetCurrentEndTime(), false));
		if (!this.HasEnoughCurrencyForItem() && !isInCooldown)
		{
			this.itemPriceLabel.color = Color.red;
		}
	}

	// Token: 0x0600532F RID: 21295 RVA: 0x001AD848 File Offset: 0x001ABA48
	private static string StringForBanner(ShopItemController.eBannerOption banner)
	{
		switch (banner)
		{
		case ShopItemController.eBannerOption.BestValue:
			return "ID_UI_SHOP_BESTVALUE";
		case ShopItemController.eBannerOption.LimitedTimeOffer:
			return "ID_UI_SHOP_LIMITEDTIMEOFFER";
		case ShopItemController.eBannerOption.BeginnersPack:
			return "ID_UI_SHOP_BEGINNERSPACK";
		case ShopItemController.eBannerOption.SpecialOffer:
			return "ID_UI_SHOP_SPECIALOFFER";
		case ShopItemController.eBannerOption.BonusItems:
			return "ID_UI_SHOP_BONUSITEMS";
		case ShopItemController.eBannerOption.BonusMoonstones:
			return "ID_UI_SHOP_BONUSMOONSTONES";
		case ShopItemController.eBannerOption.SpecialGift:
			return "ID_UI_SHOP_SPECIALGIFT";
		case ShopItemController.eBannerOption.Sale:
			return "ID_UI_SHOP_SALE";
		case ShopItemController.eBannerOption.GuildGift:
			return "ID_UI_GUILDGIFT";
		default:
			return string.Empty;
		}
	}

	// Token: 0x06005330 RID: 21296 RVA: 0x001AD8C4 File Offset: 0x001ABAC4
	private bool HasEnoughCurrencyForItem()
	{
		return this._model.CostType == ProfileManager.eCurrencyType.Real || this._model.CostType.HasEnoughCurrency(int.Parse(this._model.CostAmount));
	}

	// Token: 0x06005331 RID: 21297 RVA: 0x001AD908 File Offset: 0x001ABB08
	private string GetCostDescription()
	{
		return (this._model.CostType != ProfileManager.eCurrencyType.Real) ? this._model.CostType.GetLocalizedCurrencyAmount(int.Parse(this._model.CostAmount)) : this._model.CostAmount;
	}

	// Token: 0x040057B5 RID: 22453
	public UILabel itemPriceLabel;

	// Token: 0x040057B6 RID: 22454
	public UISprite itemPriceIcon;

	// Token: 0x040057B7 RID: 22455
	public UILabel itemName;

	// Token: 0x040057B8 RID: 22456
	public UILabel itemDescription;

	// Token: 0x040057B9 RID: 22457
	public UILabel specialDescription;

	// Token: 0x040057BA RID: 22458
	public FusionIcon itemIcon;

	// Token: 0x040057BB RID: 22459
	public GameObject vfxTarget;

	// Token: 0x040057BC RID: 22460
	public GameObject priceButton;

	// Token: 0x040057BD RID: 22461
	public UILabel unavailableLabel;

	// Token: 0x040057BE RID: 22462
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference[] _vfxPrefab;

	// Token: 0x040057BF RID: 22463
	public GameObject amountContainer;

	// Token: 0x040057C0 RID: 22464
	public UISprite amountIcon;

	// Token: 0x040057C1 RID: 22465
	public UILabel itemAmountLabel;

	// Token: 0x040057C2 RID: 22466
	public GameObject infoIcon;

	// Token: 0x040057C3 RID: 22467
	public UISprite infoSprite;

	// Token: 0x040057C4 RID: 22468
	public GameObject upperBanner;

	// Token: 0x040057C5 RID: 22469
	public UILabel upperBannerLabel;

	// Token: 0x040057C6 RID: 22470
	public GameObject lowerBanner;

	// Token: 0x040057C7 RID: 22471
	public UILabel lowerBannerLabel;

	// Token: 0x040057C8 RID: 22472
	public UISprite itemBackground;

	// Token: 0x040057C9 RID: 22473
	public GameObject featuredFrame;

	// Token: 0x040057CA RID: 22474
	public UILabel descriptionLabel;

	// Token: 0x040057CB RID: 22475
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference _confirmPrefab;

	// Token: 0x040057CC RID: 22476
	private ShopItemCarouselPanelModel _model;

	// Token: 0x040057CD RID: 22477
	private bool _isShowingArt = true;

	// Token: 0x040057CE RID: 22478
	private bool _hasExpired;

	// Token: 0x040057CF RID: 22479
	private TweenScale _ts;

	// Token: 0x040057D0 RID: 22480
	private RedeemerItem _recurringRedeemer;

	// Token: 0x040057D1 RID: 22481
	private bool _recurringOfferAvailable = true;

	// Token: 0x02000A8D RID: 2701
	public enum eBannerOption
	{
		// Token: 0x040057D6 RID: 22486
		None,
		// Token: 0x040057D7 RID: 22487
		BestValue,
		// Token: 0x040057D8 RID: 22488
		LimitedTimeOffer,
		// Token: 0x040057D9 RID: 22489
		BeginnersPack,
		// Token: 0x040057DA RID: 22490
		SpecialOffer,
		// Token: 0x040057DB RID: 22491
		BonusItems,
		// Token: 0x040057DC RID: 22492
		BonusMoonstones,
		// Token: 0x040057DD RID: 22493
		SpecialGift,
		// Token: 0x040057DE RID: 22494
		Sale,
		// Token: 0x040057DF RID: 22495
		GuildGift
	}
}
