using System;
using System.Collections;
using System.Collections.Generic;
using EB.IAP;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A94 RID: 2708
public class StoreUIController : FusionScreenUI
{
	// Token: 0x06005352 RID: 21330 RVA: 0x001ADDE4 File Offset: 0x001ABFE4
	public static StoreUIController ShowStore(eShopScreen screen)
	{
		GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlaceScreen("UIPrefabs/General/UI_Store_Container");
		if (gameObject != null)
		{
			StoreUIController component = gameObject.GetComponent<StoreUIController>();
			component.SetScreen(screen, false);
			return component;
		}
		return null;
	}

	// Token: 0x06005353 RID: 21331 RVA: 0x001ADE20 File Offset: 0x001AC020
	public static void ShowStoreOnItem(eShopScreen screen, int itemIndex)
	{
		StoreUIController storeUIController = StoreUIController.ShowStore(screen);
		storeUIController._carousel.CenterOnItem(itemIndex);
	}

	// Token: 0x06005354 RID: 21332 RVA: 0x001ADE40 File Offset: 0x001AC040
	public static void ShowStoreOnItem(eShopScreen screen, ShardModel shardModel)
	{
		StoreUIController storeUIController = StoreUIController.ShowStore(screen);
		List<GameStoreItem> itemsForCategory = Hub.Instance.GameStoreManager.GetItemsForCategory(screen.GetCategoryName());
		int num = 0;
		for (int i = 0; i < itemsForCategory.Count; i++)
		{
			if (itemsForCategory[i].Redeemers.Count > 0 && itemsForCategory[i].Pricings.Count > 0 && !itemsForCategory[i].Pricings[0].Bonus.ContainsInvalidItemsForCurrentCharacterClass())
			{
				RedeemerItem redeemerItem = itemsForCategory[i].Redeemers[0];
				ShardModel model = ShardCatalog.Instance.GetModel(redeemerItem.Data);
				if (model != null && model.id == shardModel.id)
				{
					break;
				}
				num++;
			}
		}
		storeUIController._carousel.CenterOnItem(num);
	}

	// Token: 0x06005355 RID: 21333 RVA: 0x001ADF30 File Offset: 0x001AC130
	public override IEnumerator OnClosed()
	{
		LightingUtils.RestoreLastLightingSetup();
		return base.OnClosed();
	}

	// Token: 0x06005356 RID: 21334 RVA: 0x001ADF40 File Offset: 0x001AC140
	public void OnBackButton()
	{
		this.SetScreen(this._currentScreen.GetPreviousScreen(), true);
	}

	// Token: 0x06005357 RID: 21335 RVA: 0x001ADF54 File Offset: 0x001AC154
	private void OnAboutToPurchase()
	{
		SparxAPI.ShowLoadingSpinner();
	}

	// Token: 0x06005358 RID: 21336 RVA: 0x001ADF5C File Offset: 0x001AC15C
	private void OnPurchaseCompleted(bool success)
	{
		SparxAPI.HideLoadingSpinner();
	}

	// Token: 0x06005359 RID: 21337 RVA: 0x001ADF64 File Offset: 0x001AC164
	private void Awake()
	{
		StoreUIController.instance = this;
		this._carousel = base.GetComponent<UICarousel>();
		this._carousel.onInteract = new Action<CarouselPanelModel>(this.OnInteract);
	}

	// Token: 0x0600535A RID: 21338 RVA: 0x001ADF90 File Offset: 0x001AC190
	private void Start()
	{
		if (this._currentScreen == eShopScreen.None)
		{
			this.SetScreen(eShopScreen.Moonstones, true);
		}
		LightingUtils.ToggleUILighting(true, null, null, false, null);
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		Hashtable hashtable = new Hashtable();
		if (currentCharacter != null)
		{
			hashtable["class"] = currentCharacter.GeneralRecord.CharacterRace;
			hashtable["level"] = currentCharacter.GeneralRecord.level;
			hashtable["stamina"] = currentCharacter.SparxCharacterData.Stamina;
			hashtable["max_stamina"] = currentCharacter.SparxCharacterData.MaxStamina;
			hashtable["gold"] = currentCharacter.SparxCharacterData.Gold;
		}
		else
		{
			if (this.goldIcon != null)
			{
				this.goldIcon.SetActive(false);
			}
			if (this.goldLabel != null)
			{
				this.goldLabel.SetActive(false);
			}
		}
		hashtable["gems"] = ProfileManager.Instance.HardCurrency;
		FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.PAYMENTS_PAGE_LANDING, 1, hashtable, false);
	}

	// Token: 0x0600535B RID: 21339 RVA: 0x001AE0BC File Offset: 0x001AC2BC
	private void OnInteract(CarouselPanelModel model)
	{
		if (model is ShopMenuCarouselPanelModel)
		{
			eShopScreen menuItem = (model as ShopMenuCarouselPanelModel).MenuItem;
			if (menuItem != eShopScreen.Gacha)
			{
				this.SetScreen((model as ShopMenuCarouselPanelModel).MenuItem, true);
			}
			else
			{
				if (GameConstants.GachaInItsOwnScene)
				{
					GameStateManager.Instance.SetGameState<GameStateGachaMachine>(null);
				}
				else
				{
					UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/GachaMachine/UI_RelicShop_Container", UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center), false);
				}
				base.Close();
			}
		}
	}

	// Token: 0x0600535C RID: 21340 RVA: 0x001AE144 File Offset: 0x001AC344
	private void AddPanel(CarouselPanelModel model, bool atBeginning = false)
	{
		CarouselPanel carouselPanel = (!atBeginning) ? this._carousel.AddPanel(model) : this._carousel.AddPanelAtBeginning(model);
		ShopItemController shopItemController = carouselPanel as ShopItemController;
		if (shopItemController != null)
		{
			shopItemController.onAboutToPurchase += this.OnAboutToPurchase;
			shopItemController.onPurchaseCompleted += this.OnPurchaseCompleted;
		}
	}

	// Token: 0x0600535D RID: 21341 RVA: 0x001AE1AC File Offset: 0x001AC3AC
	public void SetScreen(eShopScreen screen, bool recenter = true)
	{
		if (screen == eShopScreen.None)
		{
			base.Close();
			return;
		}
		this._carousel.ClearAllPanels();
		switch (screen)
		{
		case eShopScreen.Main:
			this._carousel.grid.maxPerLine = 3;
			foreach (eShopScreen eShopScreen in UIConstants.ShopStates)
			{
				if (eShopScreen != eShopScreen.Gacha || GameStateManager.Instance.State == eGameState.Overworld)
				{
					this.AddPanel(new ShopMenuCarouselPanelModel(eShopScreen, true), false);
				}
			}
			goto IL_341;
		case eShopScreen.Moonstones:
		{
			this._carousel.grid.maxPerLine = 0;
			Item[] payouts = Hub.Instance.PaymentsManager.Payouts;
			for (int j = 0; j < payouts.Length; j++)
			{
				if (!payouts[j].IsOffer() && !payouts[j].redeemers.ContainsInvalidItemsForCurrentCharacterClass())
				{
					ShopPurchaseCarouselPanelModel model = new ShopPurchaseCarouselPanelModel(payouts[j]);
					if (payouts[j].GetRecurringRedeemer() != null)
					{
						this.AddPanel(model, true);
					}
					else
					{
						this.AddPanel(model, false);
					}
				}
			}
			if (GameStateManager.Instance.State != eGameState.CharacterSelector)
			{
				List<GameStoreItem> allItems = Hub.Instance.GameStoreManager.GetAllItems();
				for (int k = 0; k < allItems.Count; k++)
				{
					if (allItems[k].GetRecurringRedeemer() != null)
					{
						this.AddPanel(new ShopExchangeCarouselPanelModel(allItems[k]), false);
					}
				}
			}
			goto IL_341;
		}
		case eShopScreen.Shards:
		{
			this._carousel.grid.maxPerLine = 0;
			List<GameStoreItem> itemsForCategory = Hub.Instance.GameStoreManager.GetItemsForCategory(screen.GetCategoryName());
			for (int l = 0; l < itemsForCategory.Count; l++)
			{
				if (itemsForCategory[l].Pricings.Count > 0 && !itemsForCategory[l].Pricings[0].Bonus.ContainsInvalidItemsForCurrentCharacterClass())
				{
					this.AddPanel(new ShopExchangeCarouselPanelModel(itemsForCategory[l]), false);
				}
			}
			goto IL_341;
		}
		}
		this._carousel.grid.maxPerLine = 0;
		if (screen == eShopScreen.Featured)
		{
			Item[] payouts2 = Hub.Instance.PaymentsManager.Payouts;
			for (int m = 0; m < payouts2.Length; m++)
			{
				if (payouts2[m].IsFeatured() && !payouts2[m].IsOffer() && !payouts2[m].redeemers.ContainsInvalidItemsForCurrentCharacterClass())
				{
					this.AddPanel(new ShopPurchaseCarouselPanelModel(payouts2[m]), false);
				}
			}
		}
		List<GameStoreItem> itemsForCategory2 = Hub.Instance.GameStoreManager.GetItemsForCategory(screen.GetCategoryName());
		for (int n = 0; n < itemsForCategory2.Count; n++)
		{
			if (itemsForCategory2[n].Pricings.Count > 0 && !itemsForCategory2[n].Pricings[0].Bonus.ContainsInvalidItemsForCurrentCharacterClass())
			{
				this.AddPanel(new ShopExchangeCarouselPanelModel(itemsForCategory2[n]), false);
			}
		}
		IL_341:
		if (recenter)
		{
			this._carousel.ResetPosition();
		}
		this.title.text = screen.GetNameID();
		if (this.fullTitle != null)
		{
			NGUITools.SetActive(this.fullTitle, screen == eShopScreen.Main);
		}
		if (this.partialTitle != null)
		{
			NGUITools.SetActive(this.partialTitle, screen != eShopScreen.Main);
		}
		NGUITools.SetActive(this.backButton, screen != eShopScreen.Main);
		this._currentScreen = screen;
	}

	// Token: 0x0600535E RID: 21342 RVA: 0x001AE578 File Offset: 0x001AC778
	public static void ShowSuccessfulPurchaseDialogue(List<RedeemerItem> redeemers, bool itemsInMail = false)
	{
		UIUtils.ShowSuccessfulPurchaseModal(redeemers);
		Debug.LogWarning("AppRatingManager not supported!");
		EventManager.instance.Raise(new PurchaseEvent());
	}

	// Token: 0x0600535F RID: 21343 RVA: 0x001AE59C File Offset: 0x001AC79C
	public static void ShowGoToStoreConfirmation(int cost, string bodyText = "ID_UI_NeedMoreCurrency", Action onBought = null)
	{
		RedeemerItem itemToBuy = new RedeemerItem("hc", string.Empty, cost, null);
		InlineBuyModalModel inlineBuyModalModel = new InlineBuyModalModel(itemToBuy, onBought, bodyText);
		inlineBuyModalModel.CreateAndShow();
	}

	// Token: 0x040057EC RID: 22508
	public GameObject goldIcon;

	// Token: 0x040057ED RID: 22509
	public GameObject goldLabel;

	// Token: 0x040057EE RID: 22510
	public static StoreUIController instance;

	// Token: 0x040057EF RID: 22511
	public GameObject backButton;

	// Token: 0x040057F0 RID: 22512
	public GameObject fullTitle;

	// Token: 0x040057F1 RID: 22513
	public GameObject partialTitle;

	// Token: 0x040057F2 RID: 22514
	public UILabel title;

	// Token: 0x040057F3 RID: 22515
	private UICarousel _carousel;

	// Token: 0x040057F4 RID: 22516
	private eShopScreen _currentScreen;
}
