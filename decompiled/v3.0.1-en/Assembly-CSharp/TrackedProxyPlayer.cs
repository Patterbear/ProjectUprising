using System;

// Token: 0x0200049B RID: 1179
public class TrackedProxyPlayer
{
	// Token: 0x17000564 RID: 1380
	// (get) Token: 0x0600267B RID: 9851 RVA: 0x000E661C File Offset: 0x000E481C
	public BasicProxyPlayerInfo BasicInfo
	{
		get
		{
			return this._basicInfo;
		}
	}

	// Token: 0x17000565 RID: 1381
	// (get) Token: 0x0600267C RID: 9852 RVA: 0x000E6624 File Offset: 0x000E4824
	// (set) Token: 0x0600267D RID: 9853 RVA: 0x000E662C File Offset: 0x000E482C
	public OverworldPlayerInfo OverworldPlayerInfo { get; private set; }

	// Token: 0x0600267E RID: 9854 RVA: 0x000E6638 File Offset: 0x000E4838
	public bool IsInOverworld()
	{
		return null != this.OverworldPlayerInfo;
	}

	// Token: 0x0600267F RID: 9855 RVA: 0x000E6648 File Offset: 0x000E4848
	public void RemoveFromOverworld()
	{
		this.OverworldPlayerInfo = null;
	}

	// Token: 0x06002680 RID: 9856 RVA: 0x000E6654 File Offset: 0x000E4854
	public void AddToOverworld(OverworldPlayerInfo info)
	{
		this.OverworldPlayerInfo = info;
	}

	// Token: 0x04003107 RID: 12551
	private BasicProxyPlayerInfo _basicInfo = new BasicProxyPlayerInfo();
}
