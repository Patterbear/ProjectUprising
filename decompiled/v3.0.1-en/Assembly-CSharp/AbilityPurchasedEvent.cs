using System;
using UnityEngine;

// Token: 0x02000409 RID: 1033
[VisibleAtDesignLevel]
public class AbilityPurchasedEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x060021A9 RID: 8617 RVA: 0x000D0EE4 File Offset: 0x000CF0E4
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[0];
	}

	// Token: 0x060021AA RID: 8618 RVA: 0x000D0EEC File Offset: 0x000CF0EC
	public void UpdateFsmEventData()
	{
	}
}
