using System;
using UnityEngine;

// Token: 0x02000421 RID: 1057
[VisibleAtDesignLevel]
public class UIButtonAppearEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x060021F5 RID: 8693 RVA: 0x000D113C File Offset: 0x000CF33C
	public UIButtonAppearEvent(UIButtonAppearEvent.eButtonType buttonType)
	{
		this.ButtonType = buttonType;
	}

	// Token: 0x170004C3 RID: 1219
	// (get) Token: 0x060021F6 RID: 8694 RVA: 0x000D114C File Offset: 0x000CF34C
	// (set) Token: 0x060021F7 RID: 8695 RVA: 0x000D1154 File Offset: 0x000CF354
	public UIButtonAppearEvent.eButtonType ButtonType { get; private set; }

	// Token: 0x060021F8 RID: 8696 RVA: 0x000D1160 File Offset: 0x000CF360
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[0];
	}

	// Token: 0x060021F9 RID: 8697 RVA: 0x000D1168 File Offset: 0x000CF368
	public void UpdateFsmEventData()
	{
	}

	// Token: 0x02000422 RID: 1058
	public enum eButtonType
	{
		// Token: 0x040019A3 RID: 6563
		any,
		// Token: 0x040019A4 RID: 6564
		SpiritMission
	}
}
