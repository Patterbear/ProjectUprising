using System;
using EB.IAP;
using EB.Sparx;

// Token: 0x0200060A RID: 1546
public class WalletListener : EB.Sparx.WalletListener
{
	// Token: 0x060031BF RID: 12735 RVA: 0x0011C7B0 File Offset: 0x0011A9B0
	public void OnBalanceUpdated(int balance)
	{
	}

	// Token: 0x060031C0 RID: 12736 RVA: 0x0011C7B4 File Offset: 0x0011A9B4
	public void OnCreditSuceeded(int id)
	{
	}

	// Token: 0x060031C1 RID: 12737 RVA: 0x0011C7B8 File Offset: 0x0011A9B8
	public void OnDebitFailed(int id)
	{
	}

	// Token: 0x060031C2 RID: 12738 RVA: 0x0011C7BC File Offset: 0x0011A9BC
	public void OnDebitSuceeded(int id)
	{
	}

	// Token: 0x060031C3 RID: 12739 RVA: 0x0011C7C0 File Offset: 0x0011A9C0
	public void OnOffersFetched()
	{
	}

	// Token: 0x060031C4 RID: 12740 RVA: 0x0011C7C4 File Offset: 0x0011A9C4
	public void OnOfferPurchaseFailed(string error)
	{
	}

	// Token: 0x060031C5 RID: 12741 RVA: 0x0011C7C8 File Offset: 0x0011A9C8
	public void OnOfferPurchaseSuceeded(Item item)
	{
	}

	// Token: 0x060031C6 RID: 12742 RVA: 0x0011C7CC File Offset: 0x0011A9CC
	public void OnOfferPurchaseCanceled()
	{
	}
}
