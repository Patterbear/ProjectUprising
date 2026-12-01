using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000869 RID: 2153
	public class PartyInviteeData
	{
		// Token: 0x06003F04 RID: 16132 RVA: 0x0015284C File Offset: 0x00150A4C
		public PartyInviteeData(Hashtable data)
		{
			this.InviteeUserId = new Id(Dot.Find("uid", data));
			Hashtable data2 = Dot.Object("inviter", data, new Hashtable());
			this.Inviter = new PartyMemberData(data2);
		}

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x06003F05 RID: 16133 RVA: 0x00152894 File Offset: 0x00150A94
		// (set) Token: 0x06003F06 RID: 16134 RVA: 0x0015289C File Offset: 0x00150A9C
		public Id InviteeUserId { get; private set; }

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x06003F07 RID: 16135 RVA: 0x001528A8 File Offset: 0x00150AA8
		// (set) Token: 0x06003F08 RID: 16136 RVA: 0x001528B0 File Offset: 0x00150AB0
		public PartyMemberData Inviter { get; private set; }

		// Token: 0x06003F09 RID: 16137 RVA: 0x001528BC File Offset: 0x00150ABC
		public override string ToString()
		{
			return this.InviteeUserId + ", invited by " + this.Inviter;
		}
	}
}
