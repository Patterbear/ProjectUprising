using System;
using UnityEngine;

// Token: 0x020003AB RID: 939
[VisibleAtDesignLevel]
public class SlotLayerChangedEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x06002081 RID: 8321 RVA: 0x000CF900 File Offset: 0x000CDB00
	public SlotLayerChangedEvent(GameObject character, bool isAttackSlot)
	{
		this.character = character;
		this.isAttackSlot = isAttackSlot;
	}

	// Token: 0x06002082 RID: 8322 RVA: 0x000CF918 File Offset: 0x000CDB18
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[]
		{
			this.character
		};
	}

	// Token: 0x06002083 RID: 8323 RVA: 0x000CF92C File Offset: 0x000CDB2C
	public void UpdateFsmEventData()
	{
	}

	// Token: 0x040018CA RID: 6346
	public GameObject character;

	// Token: 0x040018CB RID: 6347
	public bool isAttackSlot;
}
