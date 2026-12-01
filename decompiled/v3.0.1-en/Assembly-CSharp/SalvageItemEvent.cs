using System;
using UnityEngine;

// Token: 0x02000416 RID: 1046
[VisibleAtDesignLevel]
public class SalvageItemEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x060021D0 RID: 8656 RVA: 0x000D0FF0 File Offset: 0x000CF1F0
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[0];
	}

	// Token: 0x060021D1 RID: 8657 RVA: 0x000D0FF8 File Offset: 0x000CF1F8
	public void UpdateFsmEventData()
	{
	}
}
