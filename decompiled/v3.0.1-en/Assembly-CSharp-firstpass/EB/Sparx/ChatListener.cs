using System;

namespace EB.Sparx
{
	// Token: 0x020004E8 RID: 1256
	public interface ChatListener
	{
		// Token: 0x06002027 RID: 8231
		void OnChatEnabled(bool enable);

		// Token: 0x06002028 RID: 8232
		void OnConnected();

		// Token: 0x06002029 RID: 8233
		void OnDisconnected(string error);

		// Token: 0x0600202A RID: 8234
		void OnUpdated(string channel);

		// Token: 0x0600202B RID: 8235
		void OnJoin(string channel);

		// Token: 0x0600202C RID: 8236
		void OnLeave(string channel);
	}
}
