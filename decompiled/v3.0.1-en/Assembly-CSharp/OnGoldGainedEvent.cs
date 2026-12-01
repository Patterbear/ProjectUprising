using System;
using UnityEngine;

// Token: 0x020003E8 RID: 1000
public class OnGoldGainedEvent : ReplicatedEvent
{
	// Token: 0x06002148 RID: 8520 RVA: 0x000D0804 File Offset: 0x000CEA04
	public OnGoldGainedEvent() : base(null, null)
	{
	}

	// Token: 0x06002149 RID: 8521 RVA: 0x000D0810 File Offset: 0x000CEA10
	public OnGoldGainedEvent(GameObject target, int goldIncrease) : base(null, target)
	{
		this.goldIncrease = goldIncrease;
	}

	// Token: 0x0400193D RID: 6461
	public int goldIncrease;
}
