using System;
using System.Collections.Generic;
using EB.IAP;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000610 RID: 1552
public class PaymentsListenerFusion : EventedPaymentsListener
{
	// Token: 0x0600322A RID: 12842 RVA: 0x0011D1D4 File Offset: 0x0011B3D4
	public override void OnOffersFetched()
	{
	}

	// Token: 0x0600322B RID: 12843 RVA: 0x0011D1D8 File Offset: 0x0011B3D8
	public override void OnOfferPurchaseFailed(string error)
	{
		bool flag = GameStateManager.Instance.State == eGameState.CharacterSelector || GameStateManager.Instance.State == eGameState.Dungeon || GameStateManager.Instance.State == eGameState.Overworld || GameStateManager.Instance.State == eGameState.GachaMachine;
		if (UIWindowingSystem.Instance == null || UIWindowingSystem.Instance.IsLocked || !flag || !GameStateManager.Instance.StateIsReady)
		{
			return;
		}
		UIModalModel.ShowDialog("ID_UI_PurchaseFailedModal_Title", string.Format(GlobalStringData.GetLocalizedString("ID_UI_PurchaseFailedModal_Body", true), error), null, false, true, false);
		if (this.OnOfferPurchase != null)
		{
			this.OnOfferPurchase(false);
		}
	}

	// Token: 0x0600322C RID: 12844 RVA: 0x0011D294 File Offset: 0x0011B494
	public override void OnOfferPurchaseSuceeded(Item item, List<RedeemerItem> redeemers)
	{
		StoreUIController.ShowSuccessfulPurchaseDialogue(item.redeemers, false);
		if (this.OnOfferPurchase != null)
		{
			this.OnOfferPurchase(true);
		}
	}

	// Token: 0x0600322D RID: 12845 RVA: 0x0011D2BC File Offset: 0x0011B4BC
	private string ShowPurchaseConfirm(Item item)
	{
		string str = string.Empty;
		if (item.value >= 1)
		{
			str += GlobalStringData.GetLocalizedQuantity("ID_UI_SHOPPACKAGE_HARDCURRENCY", item.value);
			str += "\n";
		}
		string text = string.Empty;
		string text2 = string.Empty;
		for (int i = 0; i < item.redeemers.Count; i++)
		{
			PrizeData.PrizeType prizeType = PrizeData.TypeFromString(item.redeemers[i].Type, item.redeemers[i].Data);
			PrizeData.PrizeType prizeType2 = prizeType;
			switch (prizeType2)
			{
			case PrizeData.PrizeType.PaymentPrizeEquipment:
				text2 += GlobalStringData.GetLocalizedQuantity("ID_UI_SHOPPACKAGE_EQUIPMENT", item.redeemers[i].Quantity);
				text2 += "\n";
				break;
			case PrizeData.PrizeType.PaymentPrizeGold:
				text2 += GlobalStringData.GetLocalizedQuantity("ID_UI_SHOPPACKAGE_GOLD", item.redeemers[i].Quantity);
				text2 += "\n";
				break;
			case PrizeData.PrizeType.PaymentPrizeInventorySlots:
				text2 += GlobalStringData.GetLocalizedQuantity("ID_UI_NUM_INVENTORY_SLOTS", item.redeemers[i].Quantity);
				text2 += "\n";
				break;
			default:
				if (prizeType2 == PrizeData.PrizeType.SocialCurrency)
				{
					text += GlobalStringData.GetLocalizedQuantity("ID_UI_SOCIAL_CURRENCY_COST", item.redeemers[i].Quantity);
					text += "\n";
				}
				break;
			}
		}
		text += GlobalStringData.GetLocalizedString("ID_UI_ADDED_TO_INVENTORY_PLURAL", true);
		text += "\n\n";
		text2 += GlobalStringData.GetLocalizedString("ID_UI_CHECK_INBOX_TO_REDEEM", true);
		return str + text + text2;
	}

	// Token: 0x0600322E RID: 12846 RVA: 0x0011D47C File Offset: 0x0011B67C
	public override void OnOfferPurchaseCanceled()
	{
		DebugSystem.Log("Purchase canceled", LogType.Log);
		if (this.OnOfferPurchase != null)
		{
			this.OnOfferPurchase(false);
		}
	}

	// Token: 0x040039D4 RID: 14804
	public PaymentsListenerFusion.OfferPurchase OnOfferPurchase;

	// Token: 0x02000B9D RID: 2973
	// (Invoke) Token: 0x060059B0 RID: 22960
	public delegate void OfferPurchase(bool success);
}
