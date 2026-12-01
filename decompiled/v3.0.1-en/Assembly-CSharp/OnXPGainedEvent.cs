using System;
using UnityEngine;

// Token: 0x020003EE RID: 1006
public class OnXPGainedEvent : ReplicatedEvent
{
	// Token: 0x06002153 RID: 8531 RVA: 0x000D08CC File Offset: 0x000CEACC
	public OnXPGainedEvent() : base(null, null)
	{
	}

	// Token: 0x06002154 RID: 8532 RVA: 0x000D08D8 File Offset: 0x000CEAD8
	public OnXPGainedEvent(GameObject target, int xpIncrease) : base(null, target)
	{
		this.xpIncrease = xpIncrease;
	}

	// Token: 0x0400194C RID: 6476
	public int xpIncrease;
}
