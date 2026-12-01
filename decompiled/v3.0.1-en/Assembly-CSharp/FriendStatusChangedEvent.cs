using System;
using EB.Sparx;

// Token: 0x020003C0 RID: 960
public class FriendStatusChangedEvent : GameEvent
{
	// Token: 0x060020B3 RID: 8371 RVA: 0x000CFCCC File Offset: 0x000CDECC
	public FriendStatusChangedEvent(Id playerId, FriendStatusChangedEvent.eStatus status)
	{
		this.playerId = playerId;
		this.status = status;
	}

	// Token: 0x040018EE RID: 6382
	public Id playerId;

	// Token: 0x040018EF RID: 6383
	public FriendStatusChangedEvent.eStatus status;

	// Token: 0x020003C1 RID: 961
	public enum eStatus
	{
		// Token: 0x040018F1 RID: 6385
		Unknown,
		// Token: 0x040018F2 RID: 6386
		NotAFriend,
		// Token: 0x040018F3 RID: 6387
		RequestReceived,
		// Token: 0x040018F4 RID: 6388
		RequestSent,
		// Token: 0x040018F5 RID: 6389
		Friend
	}
}
