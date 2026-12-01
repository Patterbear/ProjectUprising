using System;
using UnityEngine;

// Token: 0x02000AC8 RID: 2760
public class TooltipHandlerFixed : TooltipHandlerBase
{
	// Token: 0x0600548B RID: 21643 RVA: 0x001B3FA0 File Offset: 0x001B21A0
	protected override bool ShowTooltipInternal()
	{
		if (this.tooltip != null)
		{
			this.tooltip.SetActive(true);
			return true;
		}
		return false;
	}

	// Token: 0x0600548C RID: 21644 RVA: 0x001B3FD0 File Offset: 0x001B21D0
	protected override void HideTooltipInternal()
	{
		if (this.tooltip != null)
		{
			this.tooltip.SetActive(false);
		}
	}

	// Token: 0x04005930 RID: 22832
	public GameObject tooltip;
}
