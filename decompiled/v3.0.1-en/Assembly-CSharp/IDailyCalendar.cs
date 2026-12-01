using System;
using UnityEngine;

// Token: 0x02000AE5 RID: 2789
public interface IDailyCalendar
{
	// Token: 0x17000DA3 RID: 3491
	// (get) Token: 0x0600555B RID: 21851
	// (set) Token: 0x0600555C RID: 21852
	UICalendarContainer CalendarParent { get; set; }

	// Token: 0x17000DA4 RID: 3492
	// (get) Token: 0x0600555D RID: 21853
	GameObject GetGameObject { get; }
}
