using System;

namespace EB.Sparx
{
	// Token: 0x02000513 RID: 1299
	public class ChatConfig
	{
		// Token: 0x0400156B RID: 5483
		public ChatListener Listener = new DefaultChatListener();

		// Token: 0x0400156C RID: 5484
		public int ChatListRecent = 10;

		// Token: 0x0400156D RID: 5485
		public int ChatListPrune = 100;
	}
}
