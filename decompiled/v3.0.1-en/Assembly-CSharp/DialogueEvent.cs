using System;
using UnityEngine;

// Token: 0x020003F4 RID: 1012
[VisibleAtDesignLevel]
public class DialogueEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x0600215C RID: 8540 RVA: 0x000D0934 File Offset: 0x000CEB34
	public DialogueEvent(DialogueEvent.EventType eventType, ConversationModel conversation)
	{
		this._type = eventType;
		this.conversationId = conversation.GetId();
	}

	// Token: 0x0600215D RID: 8541 RVA: 0x000D0968 File Offset: 0x000CEB68
	public DialogueEvent(string actionEventID, ConversationModel conversation)
	{
		this._type = DialogueEvent.EventType.actionEvent;
		this._actionEventID = actionEventID;
		this.conversationId = conversation.GetId();
	}

	// Token: 0x0600215E RID: 8542 RVA: 0x000D0998 File Offset: 0x000CEB98
	public DialogueEvent.EventType GetEventType()
	{
		return this._type;
	}

	// Token: 0x0600215F RID: 8543 RVA: 0x000D09A0 File Offset: 0x000CEBA0
	public string GetActionEventID()
	{
		return this._actionEventID;
	}

	// Token: 0x06002160 RID: 8544 RVA: 0x000D09A8 File Offset: 0x000CEBA8
	public int GetConversationID()
	{
		return this.conversationId;
	}

	// Token: 0x06002161 RID: 8545 RVA: 0x000D09B0 File Offset: 0x000CEBB0
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[0];
	}

	// Token: 0x06002162 RID: 8546 RVA: 0x000D09B8 File Offset: 0x000CEBB8
	public void UpdateFsmEventData()
	{
	}

	// Token: 0x04001951 RID: 6481
	private DialogueEvent.EventType _type;

	// Token: 0x04001952 RID: 6482
	private string _actionEventID = string.Empty;

	// Token: 0x04001953 RID: 6483
	private int conversationId;

	// Token: 0x020003F5 RID: 1013
	public enum EventType
	{
		// Token: 0x04001955 RID: 6485
		start,
		// Token: 0x04001956 RID: 6486
		stop,
		// Token: 0x04001957 RID: 6487
		actionEvent
	}
}
