using System;

namespace EB.Sparx
{
	// Token: 0x02000516 RID: 1302
	public class ChatRoom
	{
		// Token: 0x060021D6 RID: 8662 RVA: 0x00089DB8 File Offset: 0x00087FB8
		public ChatRoom(string name, string type, int capacity)
		{
			this.name = name;
			this.type = type;
			this.list = new ChatList(capacity);
			this.isReady = false;
		}

		// Token: 0x060021D7 RID: 8663 RVA: 0x00089DE4 File Offset: 0x00087FE4
		public void Update(object data)
		{
			this.welcome = Dot.String("welcome", data, string.Empty);
			this.title = Dot.String("title", data, string.Empty);
		}

		// Token: 0x060021D8 RID: 8664 RVA: 0x00089E20 File Offset: 0x00088020
		public void ClearRoom()
		{
			this.list.Clear();
		}

		// Token: 0x0400157B RID: 5499
		public string name;

		// Token: 0x0400157C RID: 5500
		public string type;

		// Token: 0x0400157D RID: 5501
		public string welcome;

		// Token: 0x0400157E RID: 5502
		public string title;

		// Token: 0x0400157F RID: 5503
		public bool isReady;

		// Token: 0x04001580 RID: 5504
		public ChatList list;
	}
}
