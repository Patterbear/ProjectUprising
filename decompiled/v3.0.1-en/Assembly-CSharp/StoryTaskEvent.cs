using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000400 RID: 1024
[VisibleAtDesignLevel]
public class StoryTaskEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x06002187 RID: 8583 RVA: 0x000D0BE0 File Offset: 0x000CEDE0
	public StoryTaskEvent(StoryTaskEvent.EventType eventType, TaskBase task)
	{
		this.Task = task;
	}

	// Token: 0x170004B8 RID: 1208
	// (get) Token: 0x06002188 RID: 8584 RVA: 0x000D0BF0 File Offset: 0x000CEDF0
	// (set) Token: 0x06002189 RID: 8585 RVA: 0x000D0BF8 File Offset: 0x000CEDF8
	public TaskBase Task { get; private set; }

	// Token: 0x0600218A RID: 8586 RVA: 0x000D0C04 File Offset: 0x000CEE04
	public StoryTaskEvent.EventType GetEventType()
	{
		return this._type;
	}

	// Token: 0x0600218B RID: 8587 RVA: 0x000D0C0C File Offset: 0x000CEE0C
	public GameObject[] GetRelevantGameObjects()
	{
		return null;
	}

	// Token: 0x0600218C RID: 8588 RVA: 0x000D0C10 File Offset: 0x000CEE10
	public void UpdateFsmEventData()
	{
	}

	// Token: 0x04001971 RID: 6513
	private StoryTaskEvent.EventType _type;

	// Token: 0x02000401 RID: 1025
	public enum EventType
	{
		// Token: 0x04001974 RID: 6516
		startTaskBase,
		// Token: 0x04001975 RID: 6517
		completeTaskBaseObjectives,
		// Token: 0x04001976 RID: 6518
		completeTaskBase
	}
}
