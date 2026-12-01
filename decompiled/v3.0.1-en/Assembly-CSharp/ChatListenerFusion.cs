using System;
using EB.Sparx;

// Token: 0x0200060B RID: 1547
public class ChatListenerFusion : ChatListener
{
	// Token: 0x14000090 RID: 144
	// (add) Token: 0x060031C8 RID: 12744 RVA: 0x0011C7D8 File Offset: 0x0011A9D8
	// (remove) Token: 0x060031C9 RID: 12745 RVA: 0x0011C7F4 File Offset: 0x0011A9F4
	public event Action<string> OnNewChatItem;

	// Token: 0x14000091 RID: 145
	// (add) Token: 0x060031CA RID: 12746 RVA: 0x0011C810 File Offset: 0x0011AA10
	// (remove) Token: 0x060031CB RID: 12747 RVA: 0x0011C82C File Offset: 0x0011AA2C
	public event Action OnSocketConnected;

	// Token: 0x14000092 RID: 146
	// (add) Token: 0x060031CC RID: 12748 RVA: 0x0011C848 File Offset: 0x0011AA48
	// (remove) Token: 0x060031CD RID: 12749 RVA: 0x0011C864 File Offset: 0x0011AA64
	public event Action OnSocketDisconnected;

	// Token: 0x060031CE RID: 12750 RVA: 0x0011C880 File Offset: 0x0011AA80
	public void OnConnected()
	{
		if (this.OnSocketConnected != null)
		{
			this.OnSocketConnected();
		}
	}

	// Token: 0x060031CF RID: 12751 RVA: 0x0011C898 File Offset: 0x0011AA98
	public void OnChatEnabled(bool enabled)
	{
	}

	// Token: 0x060031D0 RID: 12752 RVA: 0x0011C89C File Offset: 0x0011AA9C
	public void OnDisconnected(string error)
	{
		if (this.OnSocketDisconnected != null)
		{
			this.OnSocketDisconnected();
		}
	}

	// Token: 0x060031D1 RID: 12753 RVA: 0x0011C8B4 File Offset: 0x0011AAB4
	public void OnUpdated(string channelName)
	{
		if (this.OnNewChatItem != null)
		{
			this.OnNewChatItem(channelName);
		}
	}

	// Token: 0x060031D2 RID: 12754 RVA: 0x0011C8D0 File Offset: 0x0011AAD0
	public void OnJoin(string channel)
	{
	}

	// Token: 0x060031D3 RID: 12755 RVA: 0x0011C8D4 File Offset: 0x0011AAD4
	public void OnLeave(string channel)
	{
	}
}
