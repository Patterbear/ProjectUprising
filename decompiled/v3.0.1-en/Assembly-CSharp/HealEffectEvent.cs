using System;
using UnityEngine;

// Token: 0x020003A9 RID: 937
public class HealEffectEvent : GameEvent
{
	// Token: 0x0600207D RID: 8317 RVA: 0x000CF8A0 File Offset: 0x000CDAA0
	public HealEffectEvent(GameObject healer, GameObject target, float amount)
	{
		this.healer = healer;
		this.target = target;
		this.amount = amount;
	}

	// Token: 0x040018C5 RID: 6341
	public GameObject healer;

	// Token: 0x040018C6 RID: 6342
	public GameObject target;

	// Token: 0x040018C7 RID: 6343
	public float amount;
}
