using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004AF RID: 1199
	public class MessageDeleteFailure : Dot.IDotListItem
	{
		// Token: 0x06001DF8 RID: 7672 RVA: 0x0007E5E8 File Offset: 0x0007C7E8
		public MessageDeleteFailure(Hashtable data = null)
		{
			this.MessageID = string.Empty;
			this.Reason = string.Empty;
			if (data != null)
			{
				this.MessageID = Dot.String("mid", data, this.MessageID);
				this.Reason = Dot.String("r", data, this.Reason);
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06001DF9 RID: 7673 RVA: 0x0007E648 File Offset: 0x0007C848
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.MessageID) && !string.IsNullOrEmpty(this.Reason);
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06001DFA RID: 7674 RVA: 0x0007E678 File Offset: 0x0007C878
		// (set) Token: 0x06001DFB RID: 7675 RVA: 0x0007E680 File Offset: 0x0007C880
		public string MessageID { get; private set; }

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06001DFC RID: 7676 RVA: 0x0007E68C File Offset: 0x0007C88C
		// (set) Token: 0x06001DFD RID: 7677 RVA: 0x0007E694 File Offset: 0x0007C894
		public string Reason { get; private set; }
	}
}
