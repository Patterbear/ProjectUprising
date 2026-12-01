using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.IAP;
using EB.Sparx;

// Token: 0x02000A92 RID: 2706
public class ShopPurchaseCarouselPanelModel : ShopItemCarouselPanelModel
{
	// Token: 0x0600533F RID: 21311 RVA: 0x001ADBC0 File Offset: 0x001ABDC0
	public ShopPurchaseCarouselPanelModel(Item item)
	{
		this._item = item;
		PaymentsListenerFusion paymentsListener = GameEngine.Instance.PaymentsListener;
		paymentsListener.OnOfferPurchase = (PaymentsListenerFusion.OfferPurchase)Delegate.Combine(paymentsListener.OnOfferPurchase, new PaymentsListenerFusion.OfferPurchase(this.OnOfferPurchase));
	}

	// Token: 0x17000D56 RID: 3414
	// (get) Token: 0x06005340 RID: 21312 RVA: 0x001ADC08 File Offset: 0x001ABE08
	public override string Title
	{
		get
		{
			return this._item.localizedTitle;
		}
	}

	// Token: 0x17000D57 RID: 3415
	// (get) Token: 0x06005341 RID: 21313 RVA: 0x001ADC18 File Offset: 0x001ABE18
	public override string Description
	{
		get
		{
			return this._item.localizedDesc;
		}
	}

	// Token: 0x17000D58 RID: 3416
	// (get) Token: 0x06005342 RID: 21314 RVA: 0x001ADC28 File Offset: 0x001ABE28
	public override RedeemerItem ItemAmount
	{
		get
		{
			return new RedeemerItem("hc", string.Empty, this._item.value, null);
		}
	}

	// Token: 0x17000D59 RID: 3417
	// (get) Token: 0x06005343 RID: 21315 RVA: 0x001ADC48 File Offset: 0x001ABE48
	public override RedeemerItem RecurringRedeemer
	{
		get
		{
			return this._item.GetRecurringRedeemer();
		}
	}

	// Token: 0x17000D5A RID: 3418
	// (get) Token: 0x06005344 RID: 21316 RVA: 0x001ADC58 File Offset: 0x001ABE58
	public override Hashtable Metadata
	{
		get
		{
			return this._item.metadata;
		}
	}

	// Token: 0x17000D5B RID: 3419
	// (get) Token: 0x06005345 RID: 21317 RVA: 0x001ADC68 File Offset: 0x001ABE68
	public override List<RedeemerItem> Items
	{
		get
		{
			List<RedeemerItem> list = this._item.redeemers.ProcessForUIDisplay(true);
			list.Add(new RedeemerItem("hc", string.Empty, this._item.value, null));
			return list;
		}
	}

	// Token: 0x17000D5C RID: 3420
	// (get) Token: 0x06005346 RID: 21318 RVA: 0x001ADCAC File Offset: 0x001ABEAC
	public override bool Expires
	{
		get
		{
			return this._item.Expires;
		}
	}

	// Token: 0x17000D5D RID: 3421
	// (get) Token: 0x06005347 RID: 21319 RVA: 0x001ADCBC File Offset: 0x001ABEBC
	public override TimeSpan TimeLeft
	{
		get
		{
			return (!this._item.Expires) ? TimeSpan.Zero : TimeSpan.FromSeconds((double)this._item.SecondsRemaining);
		}
	}

	// Token: 0x17000D5E RID: 3422
	// (get) Token: 0x06005348 RID: 21320 RVA: 0x001ADCEC File Offset: 0x001ABEEC
	public override bool OnSale
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000D5F RID: 3423
	// (get) Token: 0x06005349 RID: 21321 RVA: 0x001ADCF0 File Offset: 0x001ABEF0
	public override ProfileManager.eCurrencyType CostType
	{
		get
		{
			return ProfileManager.eCurrencyType.Real;
		}
	}

	// Token: 0x17000D60 RID: 3424
	// (get) Token: 0x0600534A RID: 21322 RVA: 0x001ADCF4 File Offset: 0x001ABEF4
	public override string CostAmount
	{
		get
		{
			return this._item.localizedCost;
		}
	}

	// Token: 0x17000D61 RID: 3425
	// (get) Token: 0x0600534B RID: 21323 RVA: 0x001ADD04 File Offset: 0x001ABF04
	public override UIAtlas Atlas
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17000D62 RID: 3426
	// (get) Token: 0x0600534C RID: 21324 RVA: 0x001ADD08 File Offset: 0x001ABF08
	public override string ArtPath
	{
		get
		{
			RedeemerItem recurringRedeemer = this._item.GetRecurringRedeemer();
			if (recurringRedeemer != null)
			{
				return recurringRedeemer.GetPrizeIcon();
			}
			int num = Dot.Integer("art", this._item.metadata, 1);
			if (num <= 7)
			{
				return string.Format("Shop_Chest_0{0}a", num);
			}
			if (num <= 10)
			{
				return string.Format("Shop_Chest_Beginner_0{0}", num - 7);
			}
			return string.Empty;
		}
	}

	// Token: 0x17000D63 RID: 3427
	// (get) Token: 0x0600534D RID: 21325 RVA: 0x001ADD84 File Offset: 0x001ABF84
	public override bool IsFeatured
	{
		get
		{
			return this._item.IsFeatured();
		}
	}

	// Token: 0x0600534E RID: 21326 RVA: 0x001ADD94 File Offset: 0x001ABF94
	public override void Purchase(System.Action<bool> onCompleted)
	{
		this._onCompleted = onCompleted;
		Hub.Instance.PaymentsManager.PurchaseOffer(this._item);
	}

	// Token: 0x0600534F RID: 21327 RVA: 0x001ADDB4 File Offset: 0x001ABFB4
	private void OnOfferPurchase(bool success)
	{
		if (this._onCompleted != null)
		{
			this._onCompleted(success);
			this._onCompleted = null;
		}
	}

	// Token: 0x040057E9 RID: 22505
	private Item _item;

	// Token: 0x040057EA RID: 22506
	private System.Action<bool> _onCompleted;
}
