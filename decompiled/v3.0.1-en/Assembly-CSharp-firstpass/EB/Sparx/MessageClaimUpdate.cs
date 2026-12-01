using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004AE RID: 1198
	public class MessageClaimUpdate : Dot.IDotListItem
	{
		// Token: 0x06001DF2 RID: 7666 RVA: 0x0007E55C File Offset: 0x0007C75C
		public MessageClaimUpdate(Hashtable data = null)
		{
			this.MessageID = string.Empty;
			this.Claimed = true;
			if (data != null)
			{
				this.MessageID = Dot.String("mid", data, string.Empty);
				this.Claimed = Dot.Bool("c", data, true);
			}
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06001DF3 RID: 7667 RVA: 0x0007E5B0 File Offset: 0x0007C7B0
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.MessageID);
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06001DF4 RID: 7668 RVA: 0x0007E5C0 File Offset: 0x0007C7C0
		// (set) Token: 0x06001DF5 RID: 7669 RVA: 0x0007E5C8 File Offset: 0x0007C7C8
		public string MessageID { get; private set; }

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06001DF6 RID: 7670 RVA: 0x0007E5D4 File Offset: 0x0007C7D4
		// (set) Token: 0x06001DF7 RID: 7671 RVA: 0x0007E5DC File Offset: 0x0007C7DC
		public bool Claimed { get; private set; }
	}
}
