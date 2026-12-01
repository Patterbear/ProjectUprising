using System;
using UnityEngine;

// Token: 0x02000404 RID: 1028
public class SpawnEndedEvent : GameEvent
{
	// Token: 0x06002194 RID: 8596 RVA: 0x000D0DE0 File Offset: 0x000CEFE0
	public SpawnEndedEvent(GameObject instigator)
	{
		this.instigator = instigator;
	}

	// Token: 0x0400197B RID: 6523
	public GameObject instigator;
}
