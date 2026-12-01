using System;

// Token: 0x02000418 RID: 1048
[VisibleAtDesignLevel]
public class ScreenOpenedEvent : GameEvent
{
	// Token: 0x060021D5 RID: 8661 RVA: 0x000D1020 File Offset: 0x000CF220
	public ScreenOpenedEvent(eScreens screen)
	{
		this.Screen = screen;
	}

	// Token: 0x170004BE RID: 1214
	// (get) Token: 0x060021D6 RID: 8662 RVA: 0x000D1030 File Offset: 0x000CF230
	// (set) Token: 0x060021D7 RID: 8663 RVA: 0x000D1038 File Offset: 0x000CF238
	public eScreens Screen { get; private set; }
}
