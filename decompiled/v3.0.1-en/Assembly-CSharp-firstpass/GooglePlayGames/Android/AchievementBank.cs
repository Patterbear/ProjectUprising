using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Android
{
	// Token: 0x020006AB RID: 1707
	internal class AchievementBank
	{
		// Token: 0x06002F39 RID: 12089 RVA: 0x000C6904 File Offset: 0x000C4B04
		internal AchievementBank()
		{
		}

		// Token: 0x06002F3A RID: 12090 RVA: 0x000C6918 File Offset: 0x000C4B18
		internal void ProcessBuffer(AndroidJavaObject achBuffer)
		{
			GooglePlayGames.OurUtils.Logger.d("AchievementBank: processing achievement buffer given as Java object.");
			if (achBuffer == null)
			{
				GooglePlayGames.OurUtils.Logger.w("AchievementBank: given buffer was null. Ignoring.");
				return;
			}
			int num = achBuffer.Call<int>("getCount", new object[0]);
			GooglePlayGames.OurUtils.Logger.d("AchievementBank: buffer contains " + num + " achievements.");
			for (int i = 0; i < num; i++)
			{
				GooglePlayGames.OurUtils.Logger.d("AchievementBank: processing achievement #" + i);
				Achievement achievement = new Achievement();
				AndroidJavaObject androidJavaObject = achBuffer.Call<AndroidJavaObject>("get", new object[]
				{
					i
				});
				if (androidJavaObject == null)
				{
					GooglePlayGames.OurUtils.Logger.w("Achievement #" + i + " was null. Ignoring.");
				}
				else
				{
					achievement.Id = androidJavaObject.Call<string>("getAchievementId", new object[0]);
					achievement.IsIncremental = (androidJavaObject.Call<int>("getType", new object[0]) == 1);
					int num2 = androidJavaObject.Call<int>("getState", new object[0]);
					achievement.IsRevealed = (num2 != 2);
					achievement.IsUnlocked = (num2 == 0);
					achievement.Name = androidJavaObject.Call<string>("getName", new object[0]);
					achievement.Description = androidJavaObject.Call<string>("getDescription", new object[0]);
					if (achievement.IsIncremental)
					{
						achievement.CurrentSteps = androidJavaObject.Call<int>("getCurrentSteps", new object[0]);
						achievement.TotalSteps = androidJavaObject.Call<int>("getTotalSteps", new object[0]);
					}
					GooglePlayGames.OurUtils.Logger.d("AchievementBank: processed: " + achievement.ToString());
					if (achievement.Id != null && achievement.Id.Length > 0)
					{
						this.mAchievements[achievement.Id] = achievement;
					}
					else
					{
						GooglePlayGames.OurUtils.Logger.w("Achievement w/ missing ID received. Ignoring.");
					}
				}
			}
			GooglePlayGames.OurUtils.Logger.d("AchievementBank: bank now contains " + this.mAchievements.Count + " entries.");
		}

		// Token: 0x06002F3B RID: 12091 RVA: 0x000C6B14 File Offset: 0x000C4D14
		internal Achievement GetAchievement(string id)
		{
			if (this.mAchievements.ContainsKey(id))
			{
				return this.mAchievements[id];
			}
			GooglePlayGames.OurUtils.Logger.w("Achievement ID not found in bank: id " + id);
			return null;
		}

		// Token: 0x06002F3C RID: 12092 RVA: 0x000C6B48 File Offset: 0x000C4D48
		internal List<Achievement> GetAchievements()
		{
			List<Achievement> list = new List<Achievement>();
			foreach (Achievement item in this.mAchievements.Values)
			{
				list.Add(item);
			}
			return list;
		}

		// Token: 0x04001E13 RID: 7699
		private Dictionary<string, Achievement> mAchievements = new Dictionary<string, Achievement>();
	}
}
