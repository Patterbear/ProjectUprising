using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000866 RID: 2150
	public class PartyInfoData
	{
		// Token: 0x06003EE6 RID: 16102 RVA: 0x001523CC File Offset: 0x001505CC
		public PartyInfoData(Hashtable data)
		{
			this.PartyId = Dot.String("_id", data, string.Empty);
			this.LeaderUserId = new Id(Dot.Find("leader", data));
			ArrayList arrayList = Dot.Array("member", data, new ArrayList());
			this.Members = new List<PartyMemberData>(arrayList.Count);
			foreach (object obj in arrayList)
			{
				Hashtable data2 = (Hashtable)obj;
				this.Members.Add(new PartyMemberData(data2));
			}
			ArrayList arrayList2 = Dot.Array("invitation", data, new ArrayList());
			this.Invitations = new List<PartyInviteeData>(arrayList2.Count);
			foreach (object obj2 in arrayList2)
			{
				Hashtable data3 = (Hashtable)obj2;
				this.Invitations.Add(new PartyInviteeData(data3));
			}
			Hashtable hashtable = Dot.Object("extra_", data, null);
			if (hashtable == null)
			{
				return;
			}
			Hashtable hashtable2 = Dot.Object("invitationRejected", hashtable, null);
			if (hashtable2 != null)
			{
				this.InvitationRejectData = new PartyInvitationRejectData(hashtable2);
			}
		}

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x06003EE7 RID: 16103 RVA: 0x00152560 File Offset: 0x00150760
		// (set) Token: 0x06003EE8 RID: 16104 RVA: 0x00152568 File Offset: 0x00150768
		public string PartyId { get; private set; }

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x06003EE9 RID: 16105 RVA: 0x00152574 File Offset: 0x00150774
		// (set) Token: 0x06003EEA RID: 16106 RVA: 0x0015257C File Offset: 0x0015077C
		public Id LeaderUserId { get; private set; }

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x06003EEB RID: 16107 RVA: 0x00152588 File Offset: 0x00150788
		// (set) Token: 0x06003EEC RID: 16108 RVA: 0x00152590 File Offset: 0x00150790
		public List<PartyMemberData> Members { get; private set; }

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x06003EED RID: 16109 RVA: 0x0015259C File Offset: 0x0015079C
		public int MemberCount
		{
			get
			{
				return this.Members.Count;
			}
		}

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x06003EEE RID: 16110 RVA: 0x001525AC File Offset: 0x001507AC
		// (set) Token: 0x06003EEF RID: 16111 RVA: 0x001525B4 File Offset: 0x001507B4
		public List<PartyInviteeData> Invitations { get; private set; }

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x06003EF0 RID: 16112 RVA: 0x001525C0 File Offset: 0x001507C0
		// (set) Token: 0x06003EF1 RID: 16113 RVA: 0x001525C8 File Offset: 0x001507C8
		public PartyInvitationRejectData InvitationRejectData { get; private set; }
	}
}
