using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020003F7 RID: 1015
[ConditionEvent("Dungeon End")]
[VisibleAtDesignLevel]
public class ExitStoneAppearedEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x06002164 RID: 8548 RVA: 0x000D09D4 File Offset: 0x000CEBD4
	public ExitStoneAppearedEvent()
	{
	}

	// Token: 0x06002165 RID: 8549 RVA: 0x000D09DC File Offset: 0x000CEBDC
	public ExitStoneAppearedEvent(eExitObjectType objectType)
	{
		this.exitObjectType = objectType;
	}

	// Token: 0x06002166 RID: 8550 RVA: 0x000D09EC File Offset: 0x000CEBEC
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[0];
	}

	// Token: 0x06002167 RID: 8551 RVA: 0x000D09F4 File Offset: 0x000CEBF4
	public void UpdateFsmEventData()
	{
	}

	// Token: 0x0400195A RID: 6490
	public eExitObjectType exitObjectType;
}
