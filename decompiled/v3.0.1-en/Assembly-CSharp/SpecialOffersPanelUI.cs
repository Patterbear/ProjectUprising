using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A33 RID: 2611
public class SpecialOffersPanelUI : MonoBehaviour
{
	// Token: 0x06004F7E RID: 20350 RVA: 0x00198BB8 File Offset: 0x00196DB8
	public void SetOffer(Offer offer, bool displayCountdown)
	{
		this._offer = offer;
		this._displayCountdown = displayCountdown;
		this.title.LiteralText = offer.OfferTitle;
		this.description.LiteralText = offer.OfferDesc;
		if (offer.OfferType.ToLower() == "iap")
		{
			this.cost.LiteralText = ((offer.IAPCost != null) ? offer.IAPCost.localizedCost : string.Empty);
			NGUITools.SetActive(this.currencyIcon.gameObject, false);
			Vector3 localPosition = this.cost.transform.localPosition;
			localPosition.x = 0f;
			this.cost.transform.localPosition = localPosition;
		}
		else
		{
			RedeemerItem mainCostRedeemer = offer.GamestorePricing[0].Buy.GetMainCostRedeemer();
			if (mainCostRedeemer == null)
			{
				this.cost.text = "ID_UI_SPIRITMISSIONS_CLAIM";
				this.currencyIcon.gameObject.SetActive(false);
			}
			else
			{
				this.cost.LiteralText = mainCostRedeemer.Quantity.ToString();
				this.currencyIcon.spriteName = mainCostRedeemer.GetCostType().GetSpriteName();
				this.currencyIcon.gameObject.SetActive(true);
			}
		}
		if (!string.IsNullOrEmpty(offer.BannerPath))
		{
			this.icon.SetTexture(offer.BannerPath, string.Empty);
		}
		else if (!string.IsNullOrEmpty(offer.SmallImgPath))
		{
			this.icon.SetTexture(offer.SmallImgPath, string.Empty);
		}
		this.offerEndLabel.LiteralText = ((!displayCountdown) ? string.Empty : UIUtils.GetLocalizedEndsInText(this._offer.OfferExpireTime - EB.Time.Now, false));
	}

	// Token: 0x06004F7F RID: 20351 RVA: 0x00198D8C File Offset: 0x00196F8C
	public void AcceptOffer()
	{
		if (this._offer.IAPCost == null && this._offer.GamestorePricing[0] != null)
		{
			RedeemerItem mainCostRedeemer = this._offer.GamestorePricing[0].Buy.GetMainCostRedeemer();
			if (mainCostRedeemer.GetCostType() == ProfileManager.eCurrencyType.Hard && mainCostRedeemer.Quantity > ProfileManager.Instance.HardCurrency)
			{
				StoreUIController.ShowGoToStoreConfirmation(mainCostRedeemer.Quantity, "ID_UI_NeedMoreCurrency_SpecialOffer", null);
				return;
			}
		}
		if (this.onPurchaseAttempt != null)
		{
			this.onPurchaseAttempt(this._offer);
		}
		if (this._offer.IAPCost != null)
		{
			PaymentsListenerFusion paymentsListenerFusion = (PaymentsListenerFusion)Hub.Instance.Config.PaymentsConfig.Listener;
			paymentsListenerFusion.OnOfferPurchase = (PaymentsListenerFusion.OfferPurchase)Delegate.Combine(paymentsListenerFusion.OnOfferPurchase, new PaymentsListenerFusion.OfferPurchase(this.OnOfferPurchase));
		}
		SparxAPI.ShowLoadingSpinner();
		Hub.Instance.OffersManager.AcceptOffer(this._offer.OfferName, delegate(string error, List<RedeemerItem> items)
		{
			SparxAPI.HideLoadingSpinner();
			if (this == null)
			{
				return;
			}
			if (!string.IsNullOrEmpty(error))
			{
				if (this.onPurchaseFailed != null)
				{
					this.onPurchaseFailed();
				}
				DebugSystem.Log(error, "OffersManager", LogType.Error);
				UIModalModel.ShowDialog("ID_UI_PurchaseFailedModal_Title", string.Format(GlobalStringData.GetLocalizedString("ID_UI_PurchaseFailedModal_Body", true), error), null, false, true, false);
			}
			else if (this._offer.IAPCost == null)
			{
				UIUtils.FindParentWindow(base.gameObject).Close();
				UIUtils.ShowSuccessfulPurchaseModal(items);
			}
		}, true);
	}

	// Token: 0x06004F80 RID: 20352 RVA: 0x00198EA0 File Offset: 0x001970A0
	private void OnOfferPurchase(bool success)
	{
		if (this == null)
		{
			return;
		}
		PaymentsListenerFusion paymentsListenerFusion = (PaymentsListenerFusion)Hub.Instance.Config.PaymentsConfig.Listener;
		paymentsListenerFusion.OnOfferPurchase = (PaymentsListenerFusion.OfferPurchase)Delegate.Remove(paymentsListenerFusion.OnOfferPurchase, new PaymentsListenerFusion.OfferPurchase(this.OnOfferPurchase));
		if (success)
		{
			UIUtils.FindParentWindow(base.gameObject).Close();
		}
		else if (this.onPurchaseFailed != null)
		{
			this.onPurchaseFailed();
		}
	}

	// Token: 0x06004F81 RID: 20353 RVA: 0x00198F28 File Offset: 0x00197128
	private void Update()
	{
		if (this._displayCountdown)
		{
			this.offerEndLabel.LiteralText = UIUtils.GetLocalizedEndsInText(this._offer.OfferExpireTime - EB.Time.Now, false);
		}
	}

	// Token: 0x04005423 RID: 21539
	public UILabel title;

	// Token: 0x04005424 RID: 21540
	public UILabel description;

	// Token: 0x04005425 RID: 21541
	public UILabel cost;

	// Token: 0x04005426 RID: 21542
	public FusionIcon icon;

	// Token: 0x04005427 RID: 21543
	public UISprite currencyIcon;

	// Token: 0x04005428 RID: 21544
	public GameObject or;

	// Token: 0x04005429 RID: 21545
	public UILabel offerEndLabel;

	// Token: 0x0400542A RID: 21546
	public System.Action<Offer> onPurchaseAttempt;

	// Token: 0x0400542B RID: 21547
	public System.Action onPurchaseFailed;

	// Token: 0x0400542C RID: 21548
	private Offer _offer;

	// Token: 0x0400542D RID: 21549
	private bool _displayCountdown = true;
}
