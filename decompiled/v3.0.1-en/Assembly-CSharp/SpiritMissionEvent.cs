using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020003FC RID: 1020
[VisibleAtDesignLevel]
public class SpiritMissionEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x06002179 RID: 8569 RVA: 0x000D0B3C File Offset: 0x000CED3C
	public SpiritMissionEvent(SpiritMissionEvent.eEventType eventType, FusionMission mission, bool wasSuccess = false)
	{
		this.Mission = mission;
		this._type = eventType;
		this.WasSuccess = wasSuccess;
	}

	// Token: 0x170004B5 RID: 1205
	// (get) Token: 0x0600217A RID: 8570 RVA: 0x000D0B5C File Offset: 0x000CED5C
	// (set) Token: 0x0600217B RID: 8571 RVA: 0x000D0B64 File Offset: 0x000CED64
	public FusionMission Mission { get; private set; }

	// Token: 0x170004B6 RID: 1206
	// (get) Token: 0x0600217C RID: 8572 RVA: 0x000D0B70 File Offset: 0x000CED70
	// (set) Token: 0x0600217D RID: 8573 RVA: 0x000D0B78 File Offset: 0x000CED78
	public bool WasSuccess { get; private set; }

	// Token: 0x0600217E RID: 8574 RVA: 0x000D0B84 File Offset: 0x000CED84
	public SpiritMissionEvent.eEventType GetEventType()
	{
		return this._type;
	}

	// Token: 0x0600217F RID: 8575 RVA: 0x000D0B8C File Offset: 0x000CED8C
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[0];
	}

	// Token: 0x06002180 RID: 8576 RVA: 0x000D0B94 File Offset: 0x000CED94
	public void UpdateFsmEventData()
	{
	}

	// Token: 0x04001965 RID: 6501
	private SpiritMissionEvent.eEventType _type;

	// Token: 0x020003FD RID: 1021
	public enum eEventType
	{
		// Token: 0x04001969 RID: 6505
		Claim,
		// Token: 0x0400196A RID: 6506
		Start
	}
}
