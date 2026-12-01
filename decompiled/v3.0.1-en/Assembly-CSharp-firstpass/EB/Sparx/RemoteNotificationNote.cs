using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000569 RID: 1385
	public class RemoteNotificationNote : Dot.IDotListItem
	{
		// Token: 0x06002538 RID: 9528 RVA: 0x00098E54 File Offset: 0x00097054
		public RemoteNotificationNote(Hashtable data = null)
		{
			this.Message = string.Empty;
			this.Badge = 1;
			this.UserData = null;
			if (data != null)
			{
				this.Message = Dot.String("t", data, this.Message);
				this.Badge = Dot.Integer("b", data, this.Badge);
				this.UserData = Dot.Object("data", data, this.UserData);
			}
		}

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06002539 RID: 9529 RVA: 0x00098ECC File Offset: 0x000970CC
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Message);
			}
		}

		// Token: 0x04001718 RID: 5912
		public string Message;

		// Token: 0x04001719 RID: 5913
		public int Badge;

		// Token: 0x0400171A RID: 5914
		public Hashtable UserData;
	}
}
