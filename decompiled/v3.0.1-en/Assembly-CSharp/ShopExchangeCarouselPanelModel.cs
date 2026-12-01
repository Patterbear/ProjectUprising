using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;

// Token: 0x02000A8A RID: 2698
public class ShopExchangeCarouselPanelModel : ShopItemCarouselPanelModel
{
	// Token: 0x06005302 RID: 21250 RVA: 0x001AC900 File Offset: 0x001AAB00
	public ShopExchangeCarouselPanelModel(GameStoreItem item)
	{
		this._item = item;
		this._processedList = item.Pricings[0].Bonus.ProcessForUIDisplay(true);
		if (item.Pricings[0].Sale != null && item.Pricings[0].Sale.Count > 0)
		{
			this._onSale = true;
			this._mainCost = item.Pricings[0].Sale.GetMainCostRedeemer();
		}
		else
		{
			this._onSale = false;
			this._mainCost = item.Pricings[0].Buy.GetMainCostRedeemer();
		}
		if (this.Expires)
		{
			this._expirationDate = Time.FromPosixTime(this._item.Pricings[0].ExpiryTime);
		}
	}

	// Token: 0x17000D39 RID: 3385
	// (get) Token: 0x06005303 RID: 21251 RVA: 0x001AC9E0 File Offset: 0x001AABE0
	public override string Title
	{
		get
		{
			return this._item.Title;
		}
	}

	// Token: 0x17000D3A RID: 3386
	// (get) Token: 0x06005304 RID: 21252 RVA: 0x001AC9F0 File Offset: 0x001AABF0
	public override string Description
	{
		get
		{
			return this._item.Description;
		}
	}

	// Token: 0x17000D3B RID: 3387
	// (get) Token: 0x06005305 RID: 21253 RVA: 0x001ACA00 File Offset: 0x001AAC00
	public override RedeemerItem ItemAmount
	{
		get
		{
			RedeemerItem result = null;
			if (this._processedList.Count > 0)
			{
				if (this._processedList.Count == 1 && this._processedList[0].Quantity > 1)
				{
					result = this._processedList[0];
				}
				else
				{
					for (int i = 0; i < this._processedList.Count; i++)
					{
						if (this._processedList[i].GetPrizeType() == PrizeData.PrizeType.HardCurrency)
						{
							result = this._processedList[i];
						}
					}
				}
			}
			return result;
		}
	}

	// Token: 0x17000D3C RID: 3388
	// (get) Token: 0x06005306 RID: 21254 RVA: 0x001ACA9C File Offset: 0x001AAC9C
	public override RedeemerItem RecurringRedeemer
	{
		get
		{
			return this._item.GetRecurringRedeemer();
		}
	}

	// Token: 0x17000D3D RID: 3389
	// (get) Token: 0x06005307 RID: 21255 RVA: 0x001ACAAC File Offset: 0x001AACAC
	public override Hashtable Metadata
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17000D3E RID: 3390
	// (get) Token: 0x06005308 RID: 21256 RVA: 0x001ACAB0 File Offset: 0x001AACB0
	public override List<RedeemerItem> Items
	{
		get
		{
			return this._processedList;
		}
	}

	// Token: 0x17000D3F RID: 3391
	// (get) Token: 0x06005309 RID: 21257 RVA: 0x001ACAB8 File Offset: 0x001AACB8
	public override bool Expires
	{
		get
		{
			return this._item.Pricings[0].ExpiryTime > 0;
		}
	}

	// Token: 0x17000D40 RID: 3392
	// (get) Token: 0x0600530A RID: 21258 RVA: 0x001ACAE0 File Offset: 0x001AACE0
	public override TimeSpan TimeLeft
	{
		get
		{
			if (!this.Expires)
			{
				return TimeSpan.Zero;
			}
			return this._expirationDate.Subtract(DateTime.UtcNow);
		}
	}

	// Token: 0x17000D41 RID: 3393
	// (get) Token: 0x0600530B RID: 21259 RVA: 0x001ACB04 File Offset: 0x001AAD04
	public override bool OnSale
	{
		get
		{
			return this._onSale;
		}
	}

	// Token: 0x17000D42 RID: 3394
	// (get) Token: 0x0600530C RID: 21260 RVA: 0x001ACB0C File Offset: 0x001AAD0C
	public override ProfileManager.eCurrencyType CostType
	{
		get
		{
			return (!(this._mainCost != null)) ? ProfileManager.eCurrencyType.None : this._mainCost.GetCostType();
		}
	}

	// Token: 0x17000D43 RID: 3395
	// (get) Token: 0x0600530D RID: 21261 RVA: 0x001ACB3C File Offset: 0x001AAD3C
	public override string CostAmount
	{
		get
		{
			if (this.CostType == ProfileManager.eCurrencyType.None)
			{
				return "0";
			}
			return this._mainCost.Quantity.ToString();
		}
	}

	// Token: 0x17000D44 RID: 3396
	// (get) Token: 0x0600530E RID: 21262 RVA: 0x001ACB70 File Offset: 0x001AAD70
	public override UIAtlas Atlas
	{
		get
		{
			if (string.IsNullOrEmpty(this._item.Image))
			{
				RedeemerItem redeemerItem = this._processedList.FindMostImportantRedeemer();
				if (redeemerItem != null)
				{
					return redeemerItem.GetPrizeIconAtlas();
				}
			}
			return null;
		}
	}

	// Token: 0x17000D45 RID: 3397
	// (get) Token: 0x0600530F RID: 21263 RVA: 0x001ACBB4 File Offset: 0x001AADB4
	public override string ArtPath
	{
		get
		{
			if (!string.IsNullOrEmpty(this._item.Image))
			{
				return this._item.Image;
			}
			RedeemerItem redeemerItem = this._item.GetRecurringRedeemer() ?? this._processedList.FindMostImportantRedeemer();
			if (redeemerItem != null)
			{
				return redeemerItem.GetPrizeIcon();
			}
			return string.Empty;
		}
	}

	// Token: 0x06005310 RID: 21264 RVA: 0x001ACC20 File Offset: 0x001AAE20
	public override void Purchase(System.Action<bool> onCompleted)
	{
		Hub.Instance.GameStoreManager.BuyItem(new GameStoreBuyOrder(this._item.Pricings[0], 1, null), delegate(string error, List<RedeemerItem> items)
		{
			bool flag = string.IsNullOrEmpty(error);
			if (flag)
			{
				StoreUIController.ShowSuccessfulPurchaseDialogue(items.ProcessForUIDisplay(true), false);
			}
			else
			{
				DebugSystem.LogError(error);
			}
			if (onCompleted != null)
			{
				onCompleted(flag);
			}
		}, true, false);
	}

	// Token: 0x040057B0 RID: 22448
	private GameStoreItem _item;

	// Token: 0x040057B1 RID: 22449
	private List<RedeemerItem> _processedList;

	// Token: 0x040057B2 RID: 22450
	private RedeemerItem _mainCost;

	// Token: 0x040057B3 RID: 22451
	private bool _onSale;

	// Token: 0x040057B4 RID: 22452
	private DateTime _expirationDate;
}
