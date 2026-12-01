using System;
using UnityEngine;

// Token: 0x020003E6 RID: 998
[VisibleAtDesignLevel]
public class OnDeathEvent : ReplicatedEvent, IPlayMakerEvent
{
	// Token: 0x06002140 RID: 8512 RVA: 0x000D07AC File Offset: 0x000CE9AC
	public OnDeathEvent(GameObject instigator, GameObject target) : base(instigator, target)
	{
	}

	// Token: 0x06002141 RID: 8513 RVA: 0x000D07B8 File Offset: 0x000CE9B8
	public OnDeathEvent() : base(null, null)
	{
	}

	// Token: 0x06002142 RID: 8514 RVA: 0x000D07C4 File Offset: 0x000CE9C4
	public GameObject[] GetRelevantGameObjects()
	{
		return null;
	}

	// Token: 0x06002143 RID: 8515 RVA: 0x000D07C8 File Offset: 0x000CE9C8
	public void UpdateFsmEventData()
	{
	}
}
