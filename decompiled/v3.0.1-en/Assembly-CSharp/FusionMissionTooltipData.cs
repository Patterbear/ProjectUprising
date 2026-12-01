using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000ABE RID: 2750
public class FusionMissionTooltipData : MonoBehaviour, ITooltippable<FusionMission>, ITooltippable
{
	// Token: 0x17000D71 RID: 3441
	// (get) Token: 0x06005465 RID: 21605 RVA: 0x001B3478 File Offset: 0x001B1678
	// (set) Token: 0x06005466 RID: 21606 RVA: 0x001B3480 File Offset: 0x001B1680
	public FusionMission TooltipData { get; set; }

	// Token: 0x06005467 RID: 21607 RVA: 0x001B348C File Offset: 0x001B168C
	public void OnTooltipped(ITooltipController tooltip)
	{
	}
}
