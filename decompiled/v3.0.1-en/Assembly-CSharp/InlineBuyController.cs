using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200095E RID: 2398
public class InlineBuyController : UIModalWindow
{
	// Token: 0x17000BF0 RID: 3056
	// (get) Token: 0x06004844 RID: 18500 RVA: 0x00174038 File Offset: 0x00172238
	public static GameStoreManager storeManager
	{
		get
		{
			return Hub.Instance.GetManager<GameStoreManager>();
		}
	}

	// Token: 0x17000BF1 RID: 3057
	// (get) Token: 0x06004845 RID: 18501 RVA: 0x00174044 File Offset: 0x00172244
	// (set) Token: 0x06004846 RID: 18502 RVA: 0x0017404C File Offset: 0x0017224C
	public RedeemerItem itemToBuy { get; private set; }

	// Token: 0x17000BF2 RID: 3058
	// (get) Token: 0x06004847 RID: 18503 RVA: 0x00174058 File Offset: 0x00172258
	public eBuyLocation buyLocation
	{
		get
		{
			if (this.itemToBuy == null)
			{
				return eBuyLocation.None;
			}
			return StoreHelper.GetBuyLocation(this.itemToBuy);
		}
	}

	// Token: 0x17000BF3 RID: 3059
	// (get) Token: 0x06004848 RID: 18504 RVA: 0x00174078 File Offset: 0x00172278
	public long totalOwned
	{
		get
		{
			if (this.itemToBuy == null)
			{
				return 0L;
			}
			return StoreHelper.CurrencyToQuantityOwned(this.itemToBuy);
		}
	}

	// Token: 0x17000BF4 RID: 3060
	// (get) Token: 0x06004849 RID: 18505 RVA: 0x0017409C File Offset: 0x0017229C
	public int totalNeeded
	{
		get
		{
			if (this.itemToBuy == null)
			{
				return 0;
			}
			return this.itemToBuy.Quantity;
		}
	}

	// Token: 0x17000BF5 RID: 3061
	// (get) Token: 0x0600484A RID: 18506 RVA: 0x001740C8 File Offset: 0x001722C8
	public long requiredAmount
	{
		get
		{
			return (long)this.totalNeeded - this.totalOwned;
		}
	}

	// Token: 0x17000BF6 RID: 3062
	// (get) Token: 0x0600484B RID: 18507 RVA: 0x001740D8 File Offset: 0x001722D8
	public int numItemsToBuy
	{
		get
		{
			RedeemerItem redeemerItem = this.directPurchase.Redeemers[0];
			return (int)Mathf.Ceil((float)this.requiredAmount / (float)redeemerItem.Quantity);
		}
	}

	// Token: 0x17000BF7 RID: 3063
	// (get) Token: 0x0600484C RID: 18508 RVA: 0x0017410C File Offset: 0x0017230C
	public RedeemerItem itemToSpend
	{
		get
		{
			RedeemerItem redeemerItem = this.purchasePricing.Buy[0];
			return new RedeemerItem(redeemerItem.Type, redeemerItem.Data, redeemerItem.Quantity * this.numItemsToBuy, null);
		}
	}

	// Token: 0x17000BF8 RID: 3064
	// (get) Token: 0x0600484D RID: 18509 RVA: 0x0017414C File Offset: 0x0017234C
	public GameStoreItem directPurchase
	{
		get
		{
			if (this.buyLocation == eBuyLocation.DirectPurchase)
			{
				string text = StoreHelper.DirectPurchaseStoreItem(this.itemToBuy);
				if (text != string.Empty)
				{
					return InlineBuyController.storeManager.GetItem(text);
				}
			}
			return null;
		}
	}

	// Token: 0x17000BF9 RID: 3065
	// (get) Token: 0x0600484E RID: 18510 RVA: 0x00174190 File Offset: 0x00172390
	public GameStorePricing purchasePricing
	{
		get
		{
			if (this.directPurchase != null && this.directPurchase.Pricings.Count > 0)
			{
				return this.directPurchase.Pricings[0];
			}
			return null;
		}
	}

	// Token: 0x0600484F RID: 18511 RVA: 0x001741D4 File Offset: 0x001723D4
	public override void SetModel(UIModalModel model)
	{
		base.SetModel(model);
		InlineBuyModalModel inlineBuyModalModel = (InlineBuyModalModel)model;
		this.itemToBuy = inlineBuyModalModel.itemToBuy;
		this.onBought = inlineBuyModalModel.onBought;
		this.storeButtonContainer.SetActive(this.buyLocation == eBuyLocation.InStore);
		this.buyButtonContainer.SetActive(this.buyLocation == eBuyLocation.DirectPurchase);
		if (this.buyLocation == eBuyLocation.DirectPurchase)
		{
			this.purchaseIcon.SetRedeemer(this.itemToSpend);
			this.purchaseCost.LiteralText = this.itemToSpend.Quantity.ToString();
		}
		this.currencyCost.SetRedeemer(this.itemToBuy, false);
		string text = StoreHelper.CurrencyToName(this.itemToBuy);
		if (string.IsNullOrEmpty(text))
		{
			this.itemToBuy.GetPrizeType().GetLocalizedPrizeNameNoQuantity();
		}
		else
		{
			text = GlobalStringData.GetLocalizedString(text, true);
		}
		this.title.SetFormattedText("ID_UI_SHOP_NotEnoughCurrencyModal_Title", new object[]
		{
			text
		});
		this.body.SetFormattedText(model.textBody, new object[]
		{
			this.requiredAmount.ToString(),
			text
		});
	}

	// Token: 0x06004850 RID: 18512 RVA: 0x001742F8 File Offset: 0x001724F8
	public void DirectPurchase()
	{
		this.ToggleButtons(false);
		SparxAPI.ShowLoadingSpinner();
		InlineBuyController.storeManager.BuyAndUseItem(new GameStoreBuyOrder(this.purchasePricing, this.numItemsToBuy, null), delegate(string err, List<RedeemerItem> prizes)
		{
			SparxAPI.HideLoadingSpinner();
			eResponseCode response = SparxAPI.CheckError(err);
			bool flag = err == "nsf" || err == "ID_UI_NSF_COMMON";
			if ((flag && this.ShowInsufficientCurrency(PrizeData.TypeFromString(this.itemToSpend.Type, this.itemToSpend.Data))) || !response.CheckAndShowModal(null))
			{
				this.ToggleButtons(true);
			}
			else
			{
				if (this.onBought != null)
				{
					this.onBought();
				}
				base.Close();
			}
		}, true);
	}

	// Token: 0x06004851 RID: 18513 RVA: 0x0017433C File Offset: 0x0017253C
	private void ToggleButtons(bool enable)
	{
		UIButton uibutton = this.buyButton;
		this.exitButton.isEnabled = enable;
		uibutton.isEnabled = enable;
	}

	// Token: 0x06004852 RID: 18514 RVA: 0x00174364 File Offset: 0x00172564
	private bool ShowInsufficientCurrency(PrizeData.PrizeType type)
	{
		if (type == PrizeData.PrizeType.HardCurrency)
		{
			eResponseCode.InsufficientHardCurrency.CheckAndShowModal(null);
			return true;
		}
		return false;
	}

	// Token: 0x04004D87 RID: 19847
	public UICurrency currencyCost;

	// Token: 0x04004D88 RID: 19848
	public UICurrencyIcon purchaseIcon;

	// Token: 0x04004D89 RID: 19849
	public UILabel purchaseCost;

	// Token: 0x04004D8A RID: 19850
	public GameObject storeButtonContainer;

	// Token: 0x04004D8B RID: 19851
	public GameObject buyButtonContainer;

	// Token: 0x04004D8C RID: 19852
	public UIButton buyButton;

	// Token: 0x04004D8D RID: 19853
	public UIButton exitButton;

	// Token: 0x04004D8E RID: 19854
	private Action onBought;
}
