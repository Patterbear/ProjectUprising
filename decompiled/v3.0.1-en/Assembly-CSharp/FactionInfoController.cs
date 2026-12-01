using System;
using UnityEngine;

// Token: 0x0200095A RID: 2394
public class FactionInfoController : MonoBehaviour, ITooltippable<FactionTooltipData>, ITooltippable
{
	// Token: 0x17000BEE RID: 3054
	// (get) Token: 0x06004835 RID: 18485 RVA: 0x00173E4C File Offset: 0x0017204C
	FactionTooltipData ITooltippable<FactionTooltipData>.TooltipData
	{
		get
		{
			return this._data;
		}
	}

	// Token: 0x06004836 RID: 18486 RVA: 0x00173E54 File Offset: 0x00172054
	public void OnTooltipped(ITooltipController tooltip)
	{
	}

	// Token: 0x06004837 RID: 18487 RVA: 0x00173E58 File Offset: 0x00172058
	public void SetFactionTooltipData(eFaction faction)
	{
		this._data = new FactionTooltipData();
		this._data.faction = faction;
	}

	// Token: 0x04004D80 RID: 19840
	private FactionTooltipData _data;
}
