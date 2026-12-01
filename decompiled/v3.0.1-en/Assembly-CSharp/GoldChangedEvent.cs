using System;

// Token: 0x020003C6 RID: 966
public class GoldChangedEvent : GameEvent
{
	// Token: 0x060020BE RID: 8382 RVA: 0x000CFD4C File Offset: 0x000CDF4C
	public GoldChangedEvent(long newGold)
	{
		this._newGold = newGold;
	}

	// Token: 0x040018F9 RID: 6393
	public long _newGold;
}
