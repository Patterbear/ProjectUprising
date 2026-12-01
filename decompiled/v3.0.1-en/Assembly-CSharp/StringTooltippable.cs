using System;
using UnityEngine;

// Token: 0x02000AC3 RID: 2755
public class StringTooltippable : MonoBehaviour, ITooltippable<string>, ITooltippable
{
	// Token: 0x17000D73 RID: 3443
	// (get) Token: 0x0600546D RID: 21613 RVA: 0x001B3498 File Offset: 0x001B1698
	string ITooltippable<string>.TooltipData
	{
		get
		{
			if (this.useLiteralText)
			{
				return this.tooltipString;
			}
			return GlobalStringData.GetLocalizedString(this.tooltipString, true);
		}
	}

	// Token: 0x0600546E RID: 21614 RVA: 0x001B34B8 File Offset: 0x001B16B8
	public void OnTooltipped(ITooltipController tooltip)
	{
	}

	// Token: 0x040058FD RID: 22781
	public string tooltipString;

	// Token: 0x040058FE RID: 22782
	public bool useLiteralText;
}
