using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020003FE RID: 1022
[VisibleAtDesignLevel]
public class StoryQuestEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x06002181 RID: 8577 RVA: 0x000D0B98 File Offset: 0x000CED98
	public StoryQuestEvent(StoryQuestEvent.EventType eventType, QuestLine line)
	{
		this.Line = line;
		this._type = eventType;
	}

	// Token: 0x170004B7 RID: 1207
	// (get) Token: 0x06002182 RID: 8578 RVA: 0x000D0BB8 File Offset: 0x000CEDB8
	// (set) Token: 0x06002183 RID: 8579 RVA: 0x000D0BC0 File Offset: 0x000CEDC0
	public QuestLine Line { get; private set; }

	// Token: 0x06002184 RID: 8580 RVA: 0x000D0BCC File Offset: 0x000CEDCC
	public StoryQuestEvent.EventType GetEventType()
	{
		return this._type;
	}

	// Token: 0x06002185 RID: 8581 RVA: 0x000D0BD4 File Offset: 0x000CEDD4
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[0];
	}

	// Token: 0x06002186 RID: 8582 RVA: 0x000D0BDC File Offset: 0x000CEDDC
	public void UpdateFsmEventData()
	{
	}

	// Token: 0x0400196B RID: 6507
	private StoryQuestEvent.EventType _type = StoryQuestEvent.EventType.completeQuestLine;

	// Token: 0x020003FF RID: 1023
	public enum EventType
	{
		// Token: 0x0400196E RID: 6510
		startQuestLine,
		// Token: 0x0400196F RID: 6511
		completeQuestLine,
		// Token: 0x04001970 RID: 6512
		viewQuestLine
	}
}
