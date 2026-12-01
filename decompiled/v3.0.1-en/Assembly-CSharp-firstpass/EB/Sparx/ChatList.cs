using System;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000515 RID: 1301
	public class ChatList : List<ChatItem>
	{
		// Token: 0x060021D2 RID: 8658 RVA: 0x00089D44 File Offset: 0x00087F44
		public ChatList(int capacity) : base(capacity)
		{
		}

		// Token: 0x060021D3 RID: 8659 RVA: 0x00089D50 File Offset: 0x00087F50
		public ChatItem Find(string id)
		{
			return base.Find((ChatItem obj) => obj.id == id);
		}

		// Token: 0x060021D4 RID: 8660 RVA: 0x00089D7C File Offset: 0x00087F7C
		public new void Sort()
		{
			base.Sort((ChatItem x, ChatItem y) => string.Compare(x.id, y.id));
		}
	}
}
