using System;
using EB.Sparx;

// Token: 0x02000A89 RID: 2697
public class InlineBuyModalModel : UIModalModel
{
	// Token: 0x06005300 RID: 21248 RVA: 0x001AC7E4 File Offset: 0x001AA9E4
	public InlineBuyModalModel(RedeemerItem itemToBuy, Action onBought = null, string textBody = "ID_UI_NeedMoreCurrency")
	{
		this.visualStyle = eModalVisualStyle.InlineBuy;
		this.itemToBuy = itemToBuy;
		this.onBought = onBought;
		this.textBody = textBody;
	}

	// Token: 0x06005301 RID: 21249 RVA: 0x001AC80C File Offset: 0x001AAA0C
	public override UIModalWindow CreateAndShow()
	{
		if (this.itemToBuy == null)
		{
			DebugSystem.LogError("Can not set up a inline buy with a null redeemer.");
			return null;
		}
		if (StoreHelper.GetBuyLocation(this.itemToBuy) == eBuyLocation.DirectPurchase)
		{
			string text = StoreHelper.DirectPurchaseStoreItem(this.itemToBuy);
			GameStoreItem gameStoreItem = (!(text == string.Empty)) ? Hub.Instance.GetManager<GameStoreManager>().GetItem(text) : null;
			if (gameStoreItem == null || gameStoreItem.Pricings.Count == 0)
			{
				DebugSystem.LogError("There is no inline purchase available for: " + this.itemToBuy.Type);
				return null;
			}
			GameStorePricing gameStorePricing = gameStoreItem.Pricings[0];
			if (gameStorePricing == null)
			{
				DebugSystem.LogError("Could not find pricing for inline buy.");
				return null;
			}
			if (gameStorePricing.Buy.Count > 1 || gameStoreItem.Redeemers.Count > 1)
			{
				DebugSystem.LogError("Inline buy modal does not support multi-cost store items.");
				return null;
			}
		}
		return base.CreateAndShow();
	}

	// Token: 0x040057AE RID: 22446
	public RedeemerItem itemToBuy;

	// Token: 0x040057AF RID: 22447
	public Action onBought;
}
