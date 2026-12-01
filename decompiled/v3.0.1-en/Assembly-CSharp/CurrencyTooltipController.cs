using System;

// Token: 0x02000957 RID: 2391
public class CurrencyTooltipController : TooltipController, ITooltipController<CurrencyTooltipData>, ITooltipController<RecurringOfferTooltipData>, ITooltipController
{
	// Token: 0x0600482F RID: 18479 RVA: 0x00173D1C File Offset: 0x00171F1C
	public void SetTooltipData(CurrencyTooltipData data)
	{
		UICurrency component = base.GetComponent<UICurrency>();
		component.SetCurrentAmount(data.redeemer, false);
	}

	// Token: 0x06004830 RID: 18480 RVA: 0x00173D40 File Offset: 0x00171F40
	public void SetTooltipData(RecurringOfferTooltipData data)
	{
		UICurrency component = base.GetComponent<UICurrency>();
		component.SetRecurringOffer(data.type);
	}
}
