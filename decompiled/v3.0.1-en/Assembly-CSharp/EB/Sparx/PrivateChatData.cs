using System;

namespace EB.Sparx
{
	// Token: 0x0200086C RID: 2156
	public class PrivateChatData : ChatData
	{
		// Token: 0x06003F13 RID: 16147 RVA: 0x001529B8 File Offset: 0x00150BB8
		public PrivateChatData(ChatItem chatItem) : base(chatItem)
		{
			this.ToUserId = new Id(Dot.String("r_u", chatItem.attributes, string.Empty));
		}

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x06003F14 RID: 16148 RVA: 0x001529E4 File Offset: 0x00150BE4
		// (set) Token: 0x06003F15 RID: 16149 RVA: 0x001529EC File Offset: 0x00150BEC
		public Id ToUserId { get; set; }
	}
}
