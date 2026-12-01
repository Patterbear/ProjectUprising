using System;

// Token: 0x020003B5 RID: 949
public class CinematicEvent : GameEvent
{
	// Token: 0x0600209D RID: 8349 RVA: 0x000CFAD0 File Offset: 0x000CDCD0
	public CinematicEvent(CinematicEvent.CinematicEventType setType, Cinematic.Switches switches)
	{
		this._type = setType;
		this._switches = switches;
	}

	// Token: 0x0600209E RID: 8350 RVA: 0x000CFAE8 File Offset: 0x000CDCE8
	public CinematicEvent.CinematicEventType GetCinematicEventType()
	{
		return this._type;
	}

	// Token: 0x0600209F RID: 8351 RVA: 0x000CFAF0 File Offset: 0x000CDCF0
	public Cinematic.Switches GetSwitches()
	{
		return this._switches;
	}

	// Token: 0x040018DB RID: 6363
	private CinematicEvent.CinematicEventType _type;

	// Token: 0x040018DC RID: 6364
	private Cinematic.Switches _switches;

	// Token: 0x020003B6 RID: 950
	public enum CinematicEventType
	{
		// Token: 0x040018DE RID: 6366
		starting,
		// Token: 0x040018DF RID: 6367
		ending
	}
}
