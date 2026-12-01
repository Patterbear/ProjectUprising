using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000868 RID: 2152
	public class PartyInvitationRejectData
	{
		// Token: 0x06003EFF RID: 16127 RVA: 0x001527E4 File Offset: 0x001509E4
		public PartyInvitationRejectData(Hashtable data)
		{
			this.PlayerId = new Id(Dot.Find("uid", data));
			this.Reason = Dot.String("reason", data, string.Empty);
		}

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x06003F00 RID: 16128 RVA: 0x00152824 File Offset: 0x00150A24
		// (set) Token: 0x06003F01 RID: 16129 RVA: 0x0015282C File Offset: 0x00150A2C
		public Id PlayerId { get; private set; }

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x06003F02 RID: 16130 RVA: 0x00152838 File Offset: 0x00150A38
		// (set) Token: 0x06003F03 RID: 16131 RVA: 0x00152840 File Offset: 0x00150A40
		public string Reason { get; private set; }
	}
}
