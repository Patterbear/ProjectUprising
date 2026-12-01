using System;

namespace EB.Sparx
{
	// Token: 0x0200054E RID: 1358
	public class LevelRewardsType
	{
		// Token: 0x06002411 RID: 9233 RVA: 0x00094D60 File Offset: 0x00092F60
		public LevelRewardsType(string name, int levelNum, int nextThreshold, int prevThreshold)
		{
			this.Name = name;
			this.Level = levelNum;
			this.NextResourceThreshold = (long)nextThreshold;
			this.PreviousResourceThreshold = (long)prevThreshold;
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06002412 RID: 9234 RVA: 0x00094D94 File Offset: 0x00092F94
		// (set) Token: 0x06002413 RID: 9235 RVA: 0x00094D9C File Offset: 0x00092F9C
		public string Name { get; private set; }

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06002414 RID: 9236 RVA: 0x00094DA8 File Offset: 0x00092FA8
		// (set) Token: 0x06002415 RID: 9237 RVA: 0x00094DB0 File Offset: 0x00092FB0
		public int Level { get; private set; }

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x06002416 RID: 9238 RVA: 0x00094DBC File Offset: 0x00092FBC
		// (set) Token: 0x06002417 RID: 9239 RVA: 0x00094DC4 File Offset: 0x00092FC4
		public long NextResourceThreshold { get; private set; }

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06002418 RID: 9240 RVA: 0x00094DD0 File Offset: 0x00092FD0
		// (set) Token: 0x06002419 RID: 9241 RVA: 0x00094DD8 File Offset: 0x00092FD8
		public long PreviousResourceThreshold { get; private set; }
	}
}
