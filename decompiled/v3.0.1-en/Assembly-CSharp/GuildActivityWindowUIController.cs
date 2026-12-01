using System;

// Token: 0x0200099E RID: 2462
public class GuildActivityWindowUIController : FusionScreenUI
{
	// Token: 0x17000C49 RID: 3145
	// (get) Token: 0x06004A89 RID: 19081 RVA: 0x00180184 File Offset: 0x0017E384
	public override bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000C4A RID: 3146
	// (get) Token: 0x06004A8A RID: 19082 RVA: 0x00180188 File Offset: 0x0017E388
	public override bool HasUIBlocker
	{
		get
		{
			return true;
		}
	}
}
