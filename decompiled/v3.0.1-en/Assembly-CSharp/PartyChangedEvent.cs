using System;
using System.Collections.Generic;
using EB.Sparx;

// Token: 0x020003EF RID: 1007
public class PartyChangedEvent : GameEvent
{
	// Token: 0x06002155 RID: 8533 RVA: 0x000D08EC File Offset: 0x000CEAEC
	public PartyChangedEvent(Id leader, List<PartyMemberData> members, List<PartyInviteeData> invited)
	{
		this.leader = leader;
		this.members = members;
		this.invited = invited;
	}

	// Token: 0x0400194D RID: 6477
	public Id leader;

	// Token: 0x0400194E RID: 6478
	public List<PartyMemberData> members;

	// Token: 0x0400194F RID: 6479
	public List<PartyInviteeData> invited;
}
