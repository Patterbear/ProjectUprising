using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004AD RID: 1197
	public class MessageReadUpdate : Dot.IDotListItem
	{
		// Token: 0x06001DEC RID: 7660 RVA: 0x0007E4D0 File Offset: 0x0007C6D0
		public MessageReadUpdate(Hashtable data = null)
		{
			this.MessageID = string.Empty;
			this.ReadTime = 0;
			if (data != null)
			{
				this.MessageID = Dot.String("mid", data, string.Empty);
				this.ReadTime = Dot.Integer("r", data, 0);
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06001DED RID: 7661 RVA: 0x0007E524 File Offset: 0x0007C724
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.MessageID);
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06001DEE RID: 7662 RVA: 0x0007E534 File Offset: 0x0007C734
		// (set) Token: 0x06001DEF RID: 7663 RVA: 0x0007E53C File Offset: 0x0007C73C
		public string MessageID { get; private set; }

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06001DF0 RID: 7664 RVA: 0x0007E548 File Offset: 0x0007C748
		// (set) Token: 0x06001DF1 RID: 7665 RVA: 0x0007E550 File Offset: 0x0007C750
		public int ReadTime { get; private set; }
	}
}
