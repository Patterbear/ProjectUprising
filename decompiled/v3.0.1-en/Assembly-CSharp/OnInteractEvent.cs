using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020003E9 RID: 1001
[VisibleAtDesignLevel]
public class OnInteractEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x0600214A RID: 8522 RVA: 0x000D0824 File Offset: 0x000CEA24
	public OnInteractEvent(GameObject player, GameObject interactable)
	{
		this.player = player;
		this.interactable = interactable;
	}

	// Token: 0x0600214B RID: 8523 RVA: 0x000D083C File Offset: 0x000CEA3C
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[]
		{
			this.interactable
		};
	}

	// Token: 0x0600214C RID: 8524 RVA: 0x000D0850 File Offset: 0x000CEA50
	public void UpdateFsmEventData()
	{
		Fsm.EventData.GameObjectData = this.interactable;
	}

	// Token: 0x0400193E RID: 6462
	[SerializeField]
	public GameObject player;

	// Token: 0x0400193F RID: 6463
	[SerializeField]
	public GameObject interactable;

	// Token: 0x020003EA RID: 1002
	public enum eInteractEventPriority
	{
		// Token: 0x04001941 RID: 6465
		EXIT_INTERACT,
		// Token: 0x04001942 RID: 6466
		OPPORTUNITIES,
		// Token: 0x04001943 RID: 6467
		STORY_MANAGER,
		// Token: 0x04001944 RID: 6468
		QUEST_MANAGER,
		// Token: 0x04001945 RID: 6469
		CONDITIONAL_CONVERSATION_MANAGER,
		// Token: 0x04001946 RID: 6470
		TRAINER
	}
}
