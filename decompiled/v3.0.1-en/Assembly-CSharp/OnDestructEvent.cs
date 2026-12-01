using System;
using UnityEngine;

// Token: 0x020003E7 RID: 999
[VisibleAtDesignLevel]
public class OnDestructEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x06002144 RID: 8516 RVA: 0x000D07CC File Offset: 0x000CE9CC
	public OnDestructEvent(GameObject instigatorParam, GameObject targetParam)
	{
		this.instigator = instigatorParam;
		this.target = targetParam;
	}

	// Token: 0x06002145 RID: 8517 RVA: 0x000D07E4 File Offset: 0x000CE9E4
	public OnDestructEvent()
	{
	}

	// Token: 0x06002146 RID: 8518 RVA: 0x000D07EC File Offset: 0x000CE9EC
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[]
		{
			this.target
		};
	}

	// Token: 0x06002147 RID: 8519 RVA: 0x000D0800 File Offset: 0x000CEA00
	public void UpdateFsmEventData()
	{
	}

	// Token: 0x0400193B RID: 6459
	public GameObject instigator;

	// Token: 0x0400193C RID: 6460
	public GameObject target;
}
