using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200054F RID: 1359
	public class LevelRewardsStatus
	{
		// Token: 0x0600241A RID: 9242 RVA: 0x00094DE4 File Offset: 0x00092FE4
		public LevelRewardsStatus(Hashtable data = null)
		{
			this.IsEnabled = false;
			LevelRewardsStatus.DefaultCategory = "xp";
			if (data != null)
			{
				this.Types = new List<LevelRewardsType>();
				Hashtable obj = Dot.Object(LevelRewardsStatus.DefaultCategory, data, null);
				this.IsEnabled = true;
				this.Level = Dot.Integer("last_awarded_level", obj, 0);
				foreach (object obj2 in data)
				{
					string name = ((DictionaryEntry)obj2).Key.ToString();
					obj = Dot.Object(name, data, null);
					int levelNum = Dot.Integer("last_awarded_level", obj, 0);
					int nextThreshold = Dot.Integer("nextLevelXp", obj, 0);
					int prevThreshold = Dot.Integer("prevLevelXp", obj, 0);
					this.Types.Add(new LevelRewardsType(name, levelNum, nextThreshold, prevThreshold));
				}
			}
		}

		// Token: 0x0600241B RID: 9243 RVA: 0x00094EF0 File Offset: 0x000930F0
		public int GetLevel(string typeName)
		{
			if (this.Types != null)
			{
				foreach (LevelRewardsType levelRewardsType in this.Types)
				{
					if (levelRewardsType.Name == typeName)
					{
						return levelRewardsType.Level;
					}
				}
				return 0;
			}
			return 0;
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x0600241C RID: 9244 RVA: 0x00094F7C File Offset: 0x0009317C
		// (set) Token: 0x0600241D RID: 9245 RVA: 0x00094F84 File Offset: 0x00093184
		public int Level { get; private set; }

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x0600241E RID: 9246 RVA: 0x00094F90 File Offset: 0x00093190
		// (set) Token: 0x0600241F RID: 9247 RVA: 0x00094F98 File Offset: 0x00093198
		public bool IsEnabled { get; private set; }

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06002420 RID: 9248 RVA: 0x00094FA4 File Offset: 0x000931A4
		// (set) Token: 0x06002421 RID: 9249 RVA: 0x00094FAC File Offset: 0x000931AC
		public static string DefaultCategory { get; private set; }

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06002422 RID: 9250 RVA: 0x00094FB4 File Offset: 0x000931B4
		// (set) Token: 0x06002423 RID: 9251 RVA: 0x00094FBC File Offset: 0x000931BC
		public List<LevelRewardsType> Types { get; private set; }
	}
}
