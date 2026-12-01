using System;

// Token: 0x020007A4 RID: 1956
public class QuestTrackerTooltipHandler : TooltipHandler, ITooltippable<bool>, ITooltippable
{
	// Token: 0x17000799 RID: 1945
	// (get) Token: 0x060038E1 RID: 14561 RVA: 0x00140E74 File Offset: 0x0013F074
	public bool TooltipData
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060038E2 RID: 14562 RVA: 0x00140E78 File Offset: 0x0013F078
	public void Awake()
	{
		this._tooltipType = TooltipHandler.eTooltipType.QuestTracker;
	}

	// Token: 0x060038E3 RID: 14563 RVA: 0x00140E84 File Offset: 0x0013F084
	public void OnTooltipped(ITooltipController tooltip)
	{
	}
}
