using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A34 RID: 2612
public class SpecialOffersUI : FusionScreenUI
{
	// Token: 0x17000CE9 RID: 3305
	// (get) Token: 0x06004F85 RID: 20357 RVA: 0x00199018 File Offset: 0x00197218
	public override bool HasUIBlocker
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000CEA RID: 3306
	// (get) Token: 0x06004F86 RID: 20358 RVA: 0x0019901C File Offset: 0x0019721C
	public override bool RenderWorldWhileFullscreen
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000CEB RID: 3307
	// (get) Token: 0x06004F87 RID: 20359 RVA: 0x00199020 File Offset: 0x00197220
	public override bool AutoCloseWindow
	{
		get
		{
			return this._canAutoCloseWindow;
		}
	}

	// Token: 0x06004F88 RID: 20360 RVA: 0x00199028 File Offset: 0x00197228
	public static void CheckAndShowOffers(SpecialOffersUI.eOfferType offerType, System.Action onClose = null, bool showPreviousOffers = false)
	{
		string location = null;
		if (offerType != SpecialOffersUI.eOfferType.All)
		{
			location = SpecialOffersUI.OfferTypeToCategoryName(offerType);
		}
		OffersManager offersManager = Hub.Instance.OffersManager;
		List<Offer> list = (!showPreviousOffers) ? offersManager.GetImmediateOffers(location) : offersManager.GetOffers(location);
		list = SpecialOffersUI.FilterOffersWithValidPricing(list);
		if (list.Count > 3)
		{
			list = list.GetRange(0, 3);
		}
		if (list.Count > 0)
		{
			GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/SpecialOffers/UI_SpecialOffer_Container", UIHierarchyHelper.eUIType.None, null, false);
			if (gameObject != null)
			{
				SpecialOffersUI component = gameObject.GetComponent<SpecialOffersUI>();
				component.SetOffers(list);
				component._onClose = onClose;
				component.PostTelemetryEvent(FusionTelemetry.eTelemetryEvents.OFFER_PRESENTED, null);
				return;
			}
		}
		if (onClose != null)
		{
			onClose();
		}
	}

	// Token: 0x06004F89 RID: 20361 RVA: 0x001990E8 File Offset: 0x001972E8
	public static List<Offer> FilterOffersWithValidPricing(List<Offer> offers)
	{
		return offers.FindAll((Offer offer) => offer.IAPCost != null || (offer.GamestorePricing != null && offer.GamestorePricing.Count != 0));
	}

	// Token: 0x06004F8A RID: 20362 RVA: 0x00199110 File Offset: 0x00197310
	private static string OfferTypeToCategoryName(SpecialOffersUI.eOfferType offerType)
	{
		switch (offerType)
		{
		case SpecialOffersUI.eOfferType.Gacha:
			return "Gacha";
		case SpecialOffersUI.eOfferType.Dungeon:
			return "Dungeon";
		case SpecialOffersUI.eOfferType.Level:
			return "Level";
		case SpecialOffersUI.eOfferType.Login:
			return "LogIn";
		default:
			return string.Empty;
		}
	}

	// Token: 0x06004F8B RID: 20363 RVA: 0x0019915C File Offset: 0x0019735C
	public static SpecialOffersUI.eOfferType CategoryNameToOfferType(string categoryName)
	{
		switch (categoryName)
		{
		case "Gacha":
			return SpecialOffersUI.eOfferType.Gacha;
		case "Dungeon":
			return SpecialOffersUI.eOfferType.Dungeon;
		case "Level":
			return SpecialOffersUI.eOfferType.Level;
		case "LogIn":
			return SpecialOffersUI.eOfferType.Login;
		}
		return SpecialOffersUI.eOfferType.All;
	}

	// Token: 0x06004F8C RID: 20364 RVA: 0x001991F0 File Offset: 0x001973F0
	private void SetOffers(List<Offer> offers)
	{
		this._currentOfferNames.Clear();
		int num = -1;
		bool flag = true;
		if (offers.Count > 0 && offers[0] != null)
		{
			num = offers[0].OfferExpireTime;
			for (int i = 1; i < offers.Count; i++)
			{
				if (offers[i].OfferExpireTime != num)
				{
					flag = false;
					num = -1;
				}
			}
		}
		if (flag)
		{
			this._endTimestamp = num;
		}
		for (int j = 0; j < offers.Count; j++)
		{
			GameObject prefab;
			if (offers.Count == 1)
			{
				prefab = Assets.Load<GameObject>("UIPrefabs/SpecialOffers/ListedOfferBig_Container");
			}
			else
			{
				prefab = Assets.Load<GameObject>("UIPrefabs/SpecialOffers/ListedOfferSmall_Container");
			}
			SpecialOffersPanelUI component = NGUITools.AddChild(this.grid.gameObject, prefab).GetComponent<SpecialOffersPanelUI>();
			component.SetOffer(offers[j], !flag);
			SpecialOffersPanelUI specialOffersPanelUI = component;
			specialOffersPanelUI.onPurchaseAttempt = (System.Action<Offer>)Delegate.Combine(specialOffersPanelUI.onPurchaseAttempt, new System.Action<Offer>(this.OnPurchaseAttempt));
			SpecialOffersPanelUI specialOffersPanelUI2 = component;
			specialOffersPanelUI2.onPurchaseFailed = (System.Action)Delegate.Combine(specialOffersPanelUI2.onPurchaseFailed, new System.Action(this.OnPurchaseFailed));
			if (offers.Count == 1)
			{
				UIWidget component2 = component.GetComponent<UIWidget>();
				this.offerContainer.width = component2.width;
				this.offerContainer.height = component2.height;
			}
			NGUITools.SetActive(component.or, j > 0);
			this._currentOfferNames.Add(offers[j].OfferName);
		}
		if (offers.Count > 1)
		{
			this.offerContainer.width = Mathf.RoundToInt(this.grid.cellWidth) * offers.Count;
			this.offerContainer.height = Mathf.RoundToInt(this.grid.cellHeight);
		}
		this.shortpaw.SetActive(offers.Count < 3);
		this.grid.Reposition();
	}

	// Token: 0x06004F8D RID: 20365 RVA: 0x001993E8 File Offset: 0x001975E8
	public override IEnumerator OnClosed()
	{
		if (!this._hasAttemptedPurchase)
		{
			this.PostTelemetryEvent(FusionTelemetry.eTelemetryEvents.OFFER_REJECTED, null);
		}
		if (this._onClose != null)
		{
			this._destroyOnClose = false;
			yield return base.StartCoroutine(base.OnClosed());
			this._onClose();
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			yield return base.StartCoroutine(base.OnClosed());
		}
		yield break;
	}

	// Token: 0x06004F8E RID: 20366 RVA: 0x00199404 File Offset: 0x00197604
	private void Update()
	{
		if (this._endTimestamp >= 0)
		{
			this.timeRemainingLabel.LiteralText = UIUtils.GetLocalizedEndsInTextFromPosix(this._endTimestamp, false);
		}
	}

	// Token: 0x06004F8F RID: 20367 RVA: 0x0019942C File Offset: 0x0019762C
	private void OnPurchaseAttempt(Offer offer)
	{
		this._canAutoCloseWindow = false;
		UIButton[] componentsInChildren = base.GetComponentsInChildren<UIButton>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].isEnabled = false;
		}
		this._hasAttemptedPurchase = true;
		Hashtable hashtable = new Hashtable();
		if (offer != null)
		{
			hashtable["offer_selected"] = offer.OfferName;
		}
		this.PostTelemetryEvent(FusionTelemetry.eTelemetryEvents.OFFER_ACCEPTED, hashtable);
	}

	// Token: 0x06004F90 RID: 20368 RVA: 0x00199494 File Offset: 0x00197694
	private void OnPurchaseFailed()
	{
		this._canAutoCloseWindow = true;
		UIButton[] componentsInChildren = base.GetComponentsInChildren<UIButton>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].isEnabled = true;
		}
	}

	// Token: 0x06004F91 RID: 20369 RVA: 0x001994CC File Offset: 0x001976CC
	private void PostTelemetryEvent(FusionTelemetry.eTelemetryEvents eventType, Hashtable extraValues = null)
	{
		if (extraValues == null)
		{
			extraValues = new Hashtable();
		}
		extraValues["offer_ids"] = this._currentOfferNames;
		extraValues["hc"] = ProfileManager.Instance.HardCurrency;
		extraValues["user_id"] = Hub.Instance.LoginManager.LocalUserId.Value;
		FusionTelemetry.PostEvent(eventType, 1, extraValues, false);
	}

	// Token: 0x0400542E RID: 21550
	private const int MaxOffers = 3;

	// Token: 0x0400542F RID: 21551
	public static bool HasShownLoginOffersThisSession;

	// Token: 0x04005430 RID: 21552
	private bool _canAutoCloseWindow = true;

	// Token: 0x04005431 RID: 21553
	public UIGrid grid;

	// Token: 0x04005432 RID: 21554
	public UIWidget offerContainer;

	// Token: 0x04005433 RID: 21555
	public UILabel timeRemainingLabel;

	// Token: 0x04005434 RID: 21556
	public GameObject shortpaw;

	// Token: 0x04005435 RID: 21557
	private ArrayList _currentOfferNames = new ArrayList();

	// Token: 0x04005436 RID: 21558
	private bool _hasAttemptedPurchase;

	// Token: 0x04005437 RID: 21559
	private int _endTimestamp = -1;

	// Token: 0x04005438 RID: 21560
	private System.Action _onClose;

	// Token: 0x02000A35 RID: 2613
	public enum eOfferType
	{
		// Token: 0x0400543C RID: 21564
		All,
		// Token: 0x0400543D RID: 21565
		Gacha,
		// Token: 0x0400543E RID: 21566
		Dungeon,
		// Token: 0x0400543F RID: 21567
		Level,
		// Token: 0x04005440 RID: 21568
		Login,
		// Token: 0x04005441 RID: 21569
		IAP
	}
}
