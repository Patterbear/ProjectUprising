using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200071E RID: 1822
public static class Achievements
{
	// Token: 0x060035AC RID: 13740 RVA: 0x0012ED94 File Offset: 0x0012CF94
	public static void LevelUp(int newLevel)
	{
		string achievementIdForLevel = Achievements.GetAchievementIdForLevel(newLevel);
		if (achievementIdForLevel != null)
		{
			DebugSystem.Log("Reporting achievement " + achievementIdForLevel, "Achievements", LogType.Log);
			if (Hub.Instance.GooglePlayGamesManager != null)
			{
				Hub.Instance.GooglePlayGamesManager.ReportProgress(achievementIdForLevel, 100f);
			}
		}
	}

	// Token: 0x060035AD RID: 13741 RVA: 0x0012EDE8 File Offset: 0x0012CFE8
	private static string GetAchievementIdForLevel(int level)
	{
		if (level == 10)
		{
			return "CgkI2dmK8pkNEAIQEg";
		}
		if (level == 20)
		{
			return "CgkI2dmK8pkNEAIQEw";
		}
		if (level == 30)
		{
			return "CgkI2dmK8pkNEAIQFA";
		}
		if (level == 40)
		{
			return "CgkI2dmK8pkNEAIQFQ";
		}
		if (level != 50)
		{
			return null;
		}
		return "CgkI2dmK8pkNEAIQFg";
	}
}
