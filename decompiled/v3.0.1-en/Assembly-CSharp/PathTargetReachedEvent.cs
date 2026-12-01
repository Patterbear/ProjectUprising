using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020003AA RID: 938
[VisibleAtDesignLevel]
public class PathTargetReachedEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x0600207E RID: 8318 RVA: 0x000CF8C0 File Offset: 0x000CDAC0
	public PathTargetReachedEvent(GameObject pather, Vector3 destination)
	{
		this.pather = pather;
		this.destination = destination;
	}

	// Token: 0x0600207F RID: 8319 RVA: 0x000CF8D8 File Offset: 0x000CDAD8
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[]
		{
			this.pather
		};
	}

	// Token: 0x06002080 RID: 8320 RVA: 0x000CF8EC File Offset: 0x000CDAEC
	public void UpdateFsmEventData()
	{
		Fsm.EventData.Vector3Data = this.destination;
	}

	// Token: 0x040018C8 RID: 6344
	public Vector3 destination;

	// Token: 0x040018C9 RID: 6345
	public GameObject pather;
}
