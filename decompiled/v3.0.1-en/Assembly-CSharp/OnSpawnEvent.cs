using System;
using UnityEngine;

// Token: 0x020003EC RID: 1004
[VisibleAtDesignLevel]
public class OnSpawnEvent : ReplicatedEvent, IPlayMakerEvent
{
	// Token: 0x0600214E RID: 8526 RVA: 0x000D087C File Offset: 0x000CEA7C
	public OnSpawnEvent() : base(null, null)
	{
	}

	// Token: 0x0600214F RID: 8527 RVA: 0x000D0888 File Offset: 0x000CEA88
	public OnSpawnEvent(GameObject target) : base(null, target)
	{
	}

	// Token: 0x06002150 RID: 8528 RVA: 0x000D0894 File Offset: 0x000CEA94
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[]
		{
			this.target
		};
	}

	// Token: 0x06002151 RID: 8529 RVA: 0x000D08A8 File Offset: 0x000CEAA8
	public void UpdateFsmEventData()
	{
	}
}
