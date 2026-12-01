using System;
using UnityEngine;

// Token: 0x0200041D RID: 1053
[VisibleAtDesignLevel]
public class SpiritToggledForMissionEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x060021E8 RID: 8680 RVA: 0x000D10CC File Offset: 0x000CF2CC
	public SpiritToggledForMissionEvent(bool added)
	{
		this.IsAdded = added;
	}

	// Token: 0x060021E9 RID: 8681 RVA: 0x000D10DC File Offset: 0x000CF2DC
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[0];
	}

	// Token: 0x170004C1 RID: 1217
	// (get) Token: 0x060021EA RID: 8682 RVA: 0x000D10E4 File Offset: 0x000CF2E4
	// (set) Token: 0x060021EB RID: 8683 RVA: 0x000D10EC File Offset: 0x000CF2EC
	public bool IsAdded { get; private set; }

	// Token: 0x060021EC RID: 8684 RVA: 0x000D10F8 File Offset: 0x000CF2F8
	public void UpdateFsmEventData()
	{
	}
}
