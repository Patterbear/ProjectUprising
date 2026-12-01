using System;

// Token: 0x02000417 RID: 1047
[VisibleAtDesignLevel]
public class ScreenClosedEvent : GameEvent
{
	// Token: 0x060021D2 RID: 8658 RVA: 0x000D0FFC File Offset: 0x000CF1FC
	public ScreenClosedEvent(eScreens screen)
	{
		this.Screen = screen;
	}

	// Token: 0x170004BD RID: 1213
	// (get) Token: 0x060021D3 RID: 8659 RVA: 0x000D100C File Offset: 0x000CF20C
	// (set) Token: 0x060021D4 RID: 8660 RVA: 0x000D1014 File Offset: 0x000CF214
	public eScreens Screen { get; private set; }
}
