using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020005BD RID: 1469
	public class StatsManager : SubSystem
	{
		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x0600286C RID: 10348 RVA: 0x000A4814 File Offset: 0x000A2A14
		public StatObjectDict StatObjectDict
		{
			get
			{
				return this._statObjectDict;
			}
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x0600286D RID: 10349 RVA: 0x000A481C File Offset: 0x000A2A1C
		public int LastStatUpdateTS
		{
			get
			{
				return this._lastStatUpdateTS;
			}
		}

		// Token: 0x0600286E RID: 10350 RVA: 0x000A4824 File Offset: 0x000A2A24
		private bool checkStatReset(string key, int now)
		{
			if (this._lastStatUpdateTS == 0)
			{
				return false;
			}
			StatObject statObject = this.GetStatObject(key);
			if (statObject == null || statObject.ResetInterval <= 0 || statObject.ResetStartDate <= 0)
			{
				return false;
			}
			int resetStartDate = statObject.ResetStartDate;
			int num = (now <= resetStartDate) ? 0 : (now - resetStartDate);
			int num2 = Mathf.FloorToInt((float)(num / statObject.ResetInterval));
			int num3 = resetStartDate + statObject.ResetInterval * num2;
			return num3 > this._lastStatUpdateTS;
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x0600286F RID: 10351 RVA: 0x000A48AC File Offset: 0x000A2AAC
		public StatUserDict UserStats
		{
			get
			{
				int now = Time.Now;
				List<string> list = new List<string>(this._userIntStats.Keys);
				foreach (string key in list)
				{
					if (this.checkStatReset(key, now))
					{
						this._userIntStats[key] = 0;
					}
				}
				return this._userIntStats;
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06002870 RID: 10352 RVA: 0x000A4940 File Offset: 0x000A2B40
		public StatUserDict UserIntStats
		{
			get
			{
				int now = Time.Now;
				List<string> list = new List<string>(this._userIntStats.Keys);
				foreach (string key in list)
				{
					if (this.checkStatReset(key, now))
					{
						this._userIntStats[key] = 0;
					}
				}
				return this._userIntStats;
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06002871 RID: 10353 RVA: 0x000A49D4 File Offset: 0x000A2BD4
		public FloatStatUserDict UserFloatStats
		{
			get
			{
				int now = Time.Now;
				List<string> list = new List<string>(this._userFloatStats.Keys);
				foreach (string key in list)
				{
					if (this.checkStatReset(key, now))
					{
						this._userFloatStats[key] = 0f;
					}
				}
				return this._userFloatStats;
			}
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06002872 RID: 10354 RVA: 0x000A4A6C File Offset: 0x000A2C6C
		public StringStatUserDict UserStringStats
		{
			get
			{
				return this._userStringStats;
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06002873 RID: 10355 RVA: 0x000A4A74 File Offset: 0x000A2C74
		public JSONStatUserDict UserJSONStats
		{
			get
			{
				return this._userJSONStats;
			}
		}

		// Token: 0x06002874 RID: 10356 RVA: 0x000A4A7C File Offset: 0x000A2C7C
		public StatObject GetStatObject(string id)
		{
			StatObject result = null;
			if (this._statObjectDict.TryGetValue(id, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x06002875 RID: 10357 RVA: 0x000A4AA4 File Offset: 0x000A2CA4
		public AchievementObject GetAchievementObject(string id)
		{
			AchievementObject result = null;
			this._achievementObjectDic.TryGetValue(id, out result);
			return result;
		}

		// Token: 0x06002876 RID: 10358 RVA: 0x000A4AC4 File Offset: 0x000A2CC4
		public T GetDefaultValue<T>(string id)
		{
			StatObject statObject = this.GetStatObject(id);
			if (statObject == null)
			{
				Debug.LogWarning("Stat not found: {0}", new object[]
				{
					id
				});
				return default(T);
			}
			return statObject.GetDefaultValue<T>();
		}

		// Token: 0x06002877 RID: 10359 RVA: 0x000A4B04 File Offset: 0x000A2D04
		public override void Initialize(Config config)
		{
			this._api = new StatsAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x06002878 RID: 10360 RVA: 0x000A4B1C File Offset: 0x000A2D1C
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("gamestats", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				base.State = SubSystemState.Connected;
				this.OnStatsData(hashtable);
			}
			else
			{
				this.Fetch(delegate(bool updated)
				{
					if (updated)
					{
						base.State = SubSystemState.Connected;
					}
				});
			}
		}

		// Token: 0x06002879 RID: 10361 RVA: 0x000A4B70 File Offset: 0x000A2D70
		public int GetValue(string id)
		{
			return this.GetIntValue(id);
		}

		// Token: 0x0600287A RID: 10362 RVA: 0x000A4B7C File Offset: 0x000A2D7C
		public int GetIntValue(string id)
		{
			int result = 0;
			int now = Time.Now;
			if (this.checkStatReset(id, now))
			{
				return result;
			}
			this._userIntStats.TryGetValue(id, out result);
			return result;
		}

		// Token: 0x0600287B RID: 10363 RVA: 0x000A4BB0 File Offset: 0x000A2DB0
		public float GetFloatValue(string id)
		{
			float result = 0f;
			int now = Time.Now;
			if (this.checkStatReset(id, now))
			{
				return result;
			}
			this._userFloatStats.TryGetValue(id, out result);
			return result;
		}

		// Token: 0x0600287C RID: 10364 RVA: 0x000A4BE8 File Offset: 0x000A2DE8
		public string GetStringValue(string id)
		{
			string empty = string.Empty;
			this._userStringStats.TryGetValue(id, out empty);
			return empty;
		}

		// Token: 0x0600287D RID: 10365 RVA: 0x000A4C0C File Offset: 0x000A2E0C
		public Hashtable GetJSONValue(string id)
		{
			Hashtable result = null;
			this._userJSONStats.TryGetValue(id, out result);
			return result;
		}

		// Token: 0x0600287E RID: 10366 RVA: 0x000A4C2C File Offset: 0x000A2E2C
		public override void Disconnect(bool isLogout)
		{
			if (isLogout)
			{
				this.ClearLocalUserData();
			}
		}

		// Token: 0x0600287F RID: 10367 RVA: 0x000A4C3C File Offset: 0x000A2E3C
		public void Fetch(Action<bool> cb)
		{
			this._api.GetLoginData(delegate(string err, Hashtable statsData)
			{
				if (!string.IsNullOrEmpty(err))
				{
					Debug.LogWarning("StatsManager.Fetch: Failed", new object[0]);
					this.FatalError(err);
					cb(false);
					return;
				}
				this.OnStatsData(statsData);
				cb(true);
			});
		}

		// Token: 0x06002880 RID: 10368 RVA: 0x000A4C74 File Offset: 0x000A2E74
		public void OnStatsData(Hashtable statsData)
		{
			Hashtable defaultValue = new Hashtable();
			Hashtable hashtable = Dot.Object("setData", statsData, defaultValue);
			this._statObjectDict.Clear();
			foreach (object obj in hashtable)
			{
				StatObject statObject = new StatObject(((DictionaryEntry)obj).Value);
				this._statObjectDict[statObject.Id] = statObject;
			}
			Hashtable hashtable2 = Dot.Object("achievementData", statsData, defaultValue);
			this._achievementObjectDic.Clear();
			foreach (object obj2 in hashtable2)
			{
				AchievementObject achievementObject = new AchievementObject(((DictionaryEntry)obj2).Value);
				this._achievementObjectDic[achievementObject.Id] = achievementObject;
			}
			Hashtable userStats = Dot.Object("userstats", statsData, defaultValue);
			this.ClearLocalUserData();
			this.HandleUserStatsUpdate(userStats, null);
			this._api.CheckLoginAchievements(delegate(string err)
			{
			});
		}

		// Token: 0x06002881 RID: 10369 RVA: 0x000A4DF8 File Offset: 0x000A2FF8
		public override void Async(string channel, string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (StatsManager.<>f__switch$map29 == null)
				{
					StatsManager.<>f__switch$map29 = new Dictionary<string, int>(2)
					{
						{
							"stats-updated",
							0
						},
						{
							"achievements-updated",
							1
						}
					};
				}
				int num;
				if (StatsManager.<>f__switch$map29.TryGetValue(text, out num))
				{
					if (num != 0)
					{
						if (num == 1)
						{
							Hashtable hashtable = Dot.Object("result", payload, null);
							if (hashtable != null)
							{
								this.HandleUserAchievementUpdate(hashtable);
							}
						}
					}
					else
					{
						Hashtable hashtable2 = Dot.Object("result", payload, null);
						if (hashtable2 != null)
						{
							this.HandleUserStatsUpdate(hashtable2, new Id(channel));
						}
					}
				}
			}
		}

		// Token: 0x06002882 RID: 10370 RVA: 0x000A4EB0 File Offset: 0x000A30B0
		private void HandleUserStatsUpdate(Hashtable userStats, Id uid = null)
		{
			foreach (object obj in userStats)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string text = dictionaryEntry.Key as string;
				if (text == null || object.ReferenceEquals(text, null))
				{
					Debug.LogWarning("Unknown stat key is null: {0}", new object[]
					{
						JSON.Stringify(dictionaryEntry)
					});
				}
				else if (text == "gamestats_ts")
				{
					this._lastStatUpdateTS = Dot.Integer(text, userStats, 0);
				}
				else
				{
					StatObject statObject = this.GetStatObject(text);
					string text2 = string.Empty;
					if (statObject == null || object.ReferenceEquals(statObject, null))
					{
						Debug.LogWarning("Unknown stat obj is null: {0}", new object[]
						{
							text
						});
					}
					else
					{
						text2 = statObject.DataType;
						int num = 0;
						string text3 = string.Empty;
						Hashtable hashtable = null;
						if (uid == null || uid.Equals(Hub.Instance.LoginManager.LocalUserId))
						{
							string text4 = text2;
							switch (text4)
							{
							case "float":
							{
								float value = Dot.Single(text, userStats, 0f);
								this._userFloatStats[text] = value;
								goto IL_1E9;
							}
							case "string":
								text3 = Dot.String(text, userStats, text3);
								this._userStringStats[text] = text3;
								goto IL_1E9;
							case "json":
								hashtable = Dot.Object(text, userStats, hashtable);
								this._userJSONStats[text] = hashtable;
								goto IL_1E9;
							}
							num = Dot.Integer(text, userStats, 0);
							this._userIntStats[text] = num;
						}
						IL_1E9:
						if (statObject != null)
						{
							if (!string.IsNullOrEmpty(statObject.GameCenterLeaderboardId) & base.Hub.GameCenterManager != null)
							{
								base.Hub.GameCenterManager.ReportScore(statObject.GameCenterLeaderboardId, num);
							}
							if (!string.IsNullOrEmpty(statObject.GooglePlayLeaderboardId) & base.Hub.GooglePlayGamesManager != null)
							{
								base.Hub.GooglePlayGamesManager.ReportScore(statObject.GooglePlayLeaderboardId, num);
							}
						}
						else
						{
							Debug.LogWarning("StatsManager: Update not for current user or alliance - " + uid, new object[0]);
						}
					}
				}
			}
		}

		// Token: 0x06002883 RID: 10371 RVA: 0x000A5184 File Offset: 0x000A3384
		private void HandleUserAchievementUpdate(Hashtable userAchievements)
		{
			foreach (object obj in userAchievements)
			{
				string text = ((DictionaryEntry)obj).Key.ToString();
				float num = Dot.Single(text, userAchievements, 0f);
				AchievementObject achievementObject = this.GetAchievementObject(text);
				if (achievementObject != null)
				{
					Debug.Log("Achievement update {0} , {1}%", new object[]
					{
						text,
						num
					});
					if (!string.IsNullOrEmpty(achievementObject.GameCenterAchievementId) && base.Hub.GameCenterManager != null)
					{
						base.Hub.GameCenterManager.ReportProgress(achievementObject.GameCenterAchievementId, num);
					}
					if (!string.IsNullOrEmpty(achievementObject.GooglePlayAchievementId) && base.Hub.GooglePlayGamesManager != null)
					{
						base.Hub.GooglePlayGamesManager.ReportProgress(achievementObject.GooglePlayAchievementId, num);
					}
				}
				else
				{
					Debug.LogWarning("Unknown achievement {0}", new object[]
					{
						text
					});
				}
			}
		}

		// Token: 0x06002884 RID: 10372 RVA: 0x000A52BC File Offset: 0x000A34BC
		private void ClearLocalUserData()
		{
			this._userIntStats.Clear();
			this._userFloatStats.Clear();
			this._userStringStats.Clear();
			this._userJSONStats.Clear();
		}

		// Token: 0x040018DB RID: 6363
		private StatsAPI _api;

		// Token: 0x040018DC RID: 6364
		private StatUserDict _userIntStats = new StatUserDict();

		// Token: 0x040018DD RID: 6365
		private FloatStatUserDict _userFloatStats = new FloatStatUserDict();

		// Token: 0x040018DE RID: 6366
		private StringStatUserDict _userStringStats = new StringStatUserDict();

		// Token: 0x040018DF RID: 6367
		private JSONStatUserDict _userJSONStats = new JSONStatUserDict();

		// Token: 0x040018E0 RID: 6368
		private StatObjectDict _statObjectDict = new StatObjectDict();

		// Token: 0x040018E1 RID: 6369
		private AchievementObjectDict _achievementObjectDic = new AchievementObjectDict();

		// Token: 0x040018E2 RID: 6370
		private int _lastStatUpdateTS;
	}
}
