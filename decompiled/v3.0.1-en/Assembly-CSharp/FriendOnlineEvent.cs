using System;
using EB.Sparx;

// Token: 0x020003BF RID: 959
public class FriendOnlineEvent : GameEvent
{
	// Token: 0x060020B2 RID: 8370 RVA: 0x000CFCBC File Offset: 0x000CDEBC
	public FriendOnlineEvent(Id playerId)
	{
		this.playerId = playerId;
	}

	// Token: 0x040018ED RID: 6381
	public Id playerId;
}
