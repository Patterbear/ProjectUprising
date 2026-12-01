using System;

namespace EB.Sparx
{
	// Token: 0x020004E1 RID: 1249
	public class DefaultChatListener : ChatListener
	{
		// Token: 0x06001FED RID: 8173 RVA: 0x00083A2C File Offset: 0x00081C2C
		public void OnConnected()
		{
		}

		// Token: 0x06001FEE RID: 8174 RVA: 0x00083A30 File Offset: 0x00081C30
		public void OnChatEnabled(bool enabled)
		{
		}

		// Token: 0x06001FEF RID: 8175 RVA: 0x00083A34 File Offset: 0x00081C34
		public void OnDisconnected(string error)
		{
		}

		// Token: 0x06001FF0 RID: 8176 RVA: 0x00083A38 File Offset: 0x00081C38
		public void OnUpdated(string channel)
		{
			Debug.Log("Chat List updated: " + channel, new object[0]);
		}

		// Token: 0x06001FF1 RID: 8177 RVA: 0x00083A50 File Offset: 0x00081C50
		public void OnJoin(string channel)
		{
			Debug.Log("Chat List joined: " + channel, new object[0]);
		}

		// Token: 0x06001FF2 RID: 8178 RVA: 0x00083A68 File Offset: 0x00081C68
		public void OnLeave(string channel)
		{
			Debug.Log("Chat List left: " + channel, new object[0]);
		}
	}
}
