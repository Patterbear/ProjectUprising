using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020003AC RID: 940
[VisibleAtDesignLevel]
public class TargetChangedEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x06002084 RID: 8324 RVA: 0x000CF930 File Offset: 0x000CDB30
	public TargetChangedEvent(GameObject owner, GameObject newTarget)
	{
		this.owner = owner;
		this.newTarget = newTarget;
	}

	// Token: 0x06002085 RID: 8325 RVA: 0x000CF948 File Offset: 0x000CDB48
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[]
		{
			this.owner
		};
	}

	// Token: 0x06002086 RID: 8326 RVA: 0x000CF95C File Offset: 0x000CDB5C
	public void UpdateFsmEventData()
	{
		Fsm.EventData.GameObjectData = this.newTarget;
	}

	// Token: 0x040018CC RID: 6348
	public GameObject owner;

	// Token: 0x040018CD RID: 6349
	public GameObject newTarget;
}
