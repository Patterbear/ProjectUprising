using System;

namespace EB.Sparx
{
	// Token: 0x020005B6 RID: 1462
	public class AchievementObject
	{
		// Token: 0x0600285C RID: 10332 RVA: 0x000A46D0 File Offset: 0x000A28D0
		public AchievementObject(object data = null)
		{
			this.Id = Dot.String("aid", data, string.Empty);
			this.Name = Dot.Loc("loc_name", data, string.Empty);
			this.GameCenterAchievementId = Dot.String("apple", data, string.Empty);
			this.GooglePlayAchievementId = Dot.String("google", data, string.Empty);
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x0600285D RID: 10333 RVA: 0x000A473C File Offset: 0x000A293C
		// (set) Token: 0x0600285E RID: 10334 RVA: 0x000A4744 File Offset: 0x000A2944
		public string Id { get; private set; }

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x0600285F RID: 10335 RVA: 0x000A4750 File Offset: 0x000A2950
		// (set) Token: 0x06002860 RID: 10336 RVA: 0x000A4758 File Offset: 0x000A2958
		public string Name { get; private set; }

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06002861 RID: 10337 RVA: 0x000A4764 File Offset: 0x000A2964
		// (set) Token: 0x06002862 RID: 10338 RVA: 0x000A476C File Offset: 0x000A296C
		public string GameCenterAchievementId { get; private set; }

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06002863 RID: 10339 RVA: 0x000A4778 File Offset: 0x000A2978
		// (set) Token: 0x06002864 RID: 10340 RVA: 0x000A4780 File Offset: 0x000A2980
		public string GooglePlayAchievementId { get; private set; }
	}
}
