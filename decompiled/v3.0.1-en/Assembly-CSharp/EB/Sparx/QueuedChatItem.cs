using System;

namespace EB.Sparx
{
	// Token: 0x020008A8 RID: 2216
	public class QueuedChatItem
	{
		// Token: 0x060041BF RID: 16831 RVA: 0x0015A87C File Offset: 0x00158A7C
		public QueuedChatItem(ChatItem item, eChatChannelType channelType)
		{
			this.item = item;
			this.channelType = channelType;
		}

		// Token: 0x040048D7 RID: 18647
		public ChatItem item;

		// Token: 0x040048D8 RID: 18648
		public eChatChannelType channelType;
	}
}
