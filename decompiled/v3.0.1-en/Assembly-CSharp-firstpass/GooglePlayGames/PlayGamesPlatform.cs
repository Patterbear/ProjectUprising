using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.OurUtils;
using UnityEngine;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
	// Token: 0x020006A5 RID: 1701
	public class PlayGamesPlatform : ISocialPlatform
	{
		// Token: 0x06002EEB RID: 12011 RVA: 0x000C5CB4 File Offset: 0x000C3EB4
		private PlayGamesPlatform()
		{
			this.mLocalUser = new PlayGamesLocalUser(this);
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06002EED RID: 12013 RVA: 0x000C5CD8 File Offset: 0x000C3ED8
		public IPlayGamesClient Client
		{
			get
			{
				return this.mClient;
			}
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06002EEE RID: 12014 RVA: 0x000C5CE0 File Offset: 0x000C3EE0
		public static PlayGamesPlatform Instance
		{
			get
			{
				if (PlayGamesPlatform.sInstance == null)
				{
					PlayGamesPlatform.sInstance = new PlayGamesPlatform();
				}
				return PlayGamesPlatform.sInstance;
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06002EEF RID: 12015 RVA: 0x000C5CFC File Offset: 0x000C3EFC
		// (set) Token: 0x06002EF0 RID: 12016 RVA: 0x000C5D04 File Offset: 0x000C3F04
		public static bool DebugLogEnabled
		{
			get
			{
				return GooglePlayGames.OurUtils.Logger.DebugLogEnabled;
			}
			set
			{
				GooglePlayGames.OurUtils.Logger.DebugLogEnabled = value;
			}
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06002EF1 RID: 12017 RVA: 0x000C5D0C File Offset: 0x000C3F0C
		public IRealTimeMultiplayerClient RealTime
		{
			get
			{
				return this.mClient.GetRtmpClient();
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06002EF2 RID: 12018 RVA: 0x000C5D1C File Offset: 0x000C3F1C
		public ITurnBasedMultiplayerClient TurnBased
		{
			get
			{
				return this.mClient.GetTbmpClient();
			}
		}

		// Token: 0x06002EF3 RID: 12019 RVA: 0x000C5D2C File Offset: 0x000C3F2C
		public static PlayGamesPlatform Activate()
		{
			GooglePlayGames.OurUtils.Logger.d("Activating PlayGamesPlatform.");
			Social.Active = PlayGamesPlatform.Instance;
			GooglePlayGames.OurUtils.Logger.d("PlayGamesPlatform activated: " + Social.Active);
			return PlayGamesPlatform.Instance;
		}

		// Token: 0x06002EF4 RID: 12020 RVA: 0x000C5D5C File Offset: 0x000C3F5C
		public void AddIdMapping(string fromId, string toId)
		{
			this.mIdMap[fromId] = toId;
		}

		// Token: 0x06002EF5 RID: 12021 RVA: 0x000C5D6C File Offset: 0x000C3F6C
		public void Authenticate(Action<bool> callback)
		{
			this.Authenticate(callback, false);
		}

		// Token: 0x06002EF6 RID: 12022 RVA: 0x000C5D78 File Offset: 0x000C3F78
		public void Authenticate(Action<bool> callback, bool silent)
		{
			if (this.mClient == null)
			{
				GooglePlayGames.OurUtils.Logger.d("Creating platform-specific Play Games client.");
				this.mClient = PlayGamesClientFactory.GetPlatformPlayGamesClient();
			}
			this.mClient.Authenticate(callback, silent);
		}

		// Token: 0x06002EF7 RID: 12023 RVA: 0x000C5DA8 File Offset: 0x000C3FA8
		public void Authenticate(ILocalUser unused, Action<bool> callback)
		{
			this.Authenticate(callback, false);
		}

		// Token: 0x06002EF8 RID: 12024 RVA: 0x000C5DB4 File Offset: 0x000C3FB4
		public bool IsAuthenticated()
		{
			return this.mClient != null && this.mClient.IsAuthenticated();
		}

		// Token: 0x06002EF9 RID: 12025 RVA: 0x000C5DD0 File Offset: 0x000C3FD0
		public void SignOut()
		{
			if (this.mClient != null)
			{
				this.mClient.SignOut();
			}
		}

		// Token: 0x06002EFA RID: 12026 RVA: 0x000C5DE8 File Offset: 0x000C3FE8
		public void LoadUsers(string[] userIDs, Action<IUserProfile[]> callback)
		{
			GooglePlayGames.OurUtils.Logger.w("PlayGamesPlatform.LoadUsers is not implemented.");
			if (callback != null)
			{
				callback(new IUserProfile[0]);
			}
		}

		// Token: 0x06002EFB RID: 12027 RVA: 0x000C5E08 File Offset: 0x000C4008
		public string GetUserId()
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("GetUserId() can only be called after authentication.");
				return "0";
			}
			return this.mClient.GetUserId();
		}

		// Token: 0x06002EFC RID: 12028 RVA: 0x000C5E3C File Offset: 0x000C403C
		public string GetUserDisplayName()
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("GetUserDisplayName can only be called after authentication.");
				return string.Empty;
			}
			return this.mClient.GetUserDisplayName();
		}

		// Token: 0x06002EFD RID: 12029 RVA: 0x000C5E70 File Offset: 0x000C4070
		public void ReportProgress(string achievementID, double progress, Action<bool> callback)
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("ReportProgress can only be called after authentication.");
				if (callback != null)
				{
					callback(false);
				}
				return;
			}
			GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
			{
				"ReportProgress, ",
				achievementID,
				", ",
				progress
			}));
			achievementID = this.MapId(achievementID);
			if (progress < 1E-06)
			{
				GooglePlayGames.OurUtils.Logger.d("Progress 0.00 interpreted as request to reveal.");
				this.mClient.RevealAchievement(achievementID, callback);
				return;
			}
			int num = 0;
			int num2 = 0;
			Achievement achievement = this.mClient.GetAchievement(achievementID);
			bool flag;
			if (achievement == null)
			{
				GooglePlayGames.OurUtils.Logger.w("Unable to locate achievement " + achievementID);
				GooglePlayGames.OurUtils.Logger.w("As a quick fix, assuming it's standard.");
				flag = false;
			}
			else
			{
				flag = achievement.IsIncremental;
				num = achievement.CurrentSteps;
				num2 = achievement.TotalSteps;
				GooglePlayGames.OurUtils.Logger.d("Achievement is " + ((!flag) ? "STANDARD" : "INCREMENTAL"));
				if (flag)
				{
					GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
					{
						"Current steps: ",
						num,
						"/",
						num2
					}));
				}
			}
			if (flag)
			{
				GooglePlayGames.OurUtils.Logger.d("Progress " + progress + " interpreted as incremental target (approximate).");
				int num3 = Mathf.RoundToInt((float)(progress / 100.0 * (double)num2));
				GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
				{
					"Target steps: ",
					num3,
					", cur steps:",
					num
				}));
				if (num3 > 0)
				{
					this.mClient.SetStepsAchievement(achievementID, num3, callback);
				}
				else if (callback != null)
				{
					callback(true);
				}
			}
			else if (progress >= 99.999)
			{
				GooglePlayGames.OurUtils.Logger.d("Progress " + progress + " interpreted as UNLOCK.");
				this.mClient.UnlockAchievement(achievementID, callback);
			}
			else if (callback != null)
			{
				callback(true);
			}
		}

		// Token: 0x06002EFE RID: 12030 RVA: 0x000C6088 File Offset: 0x000C4288
		public void IncrementAchievement(string achievementID, int steps, Action<bool> callback)
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("IncrementAchievement can only be called after authentication.");
				if (callback != null)
				{
					callback(false);
				}
				return;
			}
			GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
			{
				"IncrementAchievement: ",
				achievementID,
				", steps ",
				steps
			}));
			achievementID = this.MapId(achievementID);
			this.mClient.IncrementAchievement(achievementID, steps, callback);
		}

		// Token: 0x06002EFF RID: 12031 RVA: 0x000C60FC File Offset: 0x000C42FC
		public void LoadAchievementDescriptions(Action<IAchievementDescription[]> callback)
		{
			GooglePlayGames.OurUtils.Logger.w("PlayGamesPlatform.LoadAchievementDescriptions is not implemented.");
			if (callback != null)
			{
				callback(new IAchievementDescription[0]);
			}
		}

		// Token: 0x06002F00 RID: 12032 RVA: 0x000C611C File Offset: 0x000C431C
		public void LoadAchievements(Action<IAchievement[]> callback)
		{
			GooglePlayGames.OurUtils.Logger.w("PlayGamesPlatform.LoadAchievements is not implemented.");
			if (callback != null)
			{
				callback(new IAchievement[0]);
			}
		}

		// Token: 0x06002F01 RID: 12033 RVA: 0x000C613C File Offset: 0x000C433C
		public IAchievement CreateAchievement()
		{
			return new PlayGamesAchievement();
		}

		// Token: 0x06002F02 RID: 12034 RVA: 0x000C6144 File Offset: 0x000C4344
		public void ReportScore(long score, string board, Action<bool> callback)
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("ReportScore can only be called after authentication.");
				if (callback != null)
				{
					callback(false);
				}
				return;
			}
			GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
			{
				"ReportScore: score=",
				score,
				", board=",
				board
			}));
			string lbId = this.MapId(board);
			this.mClient.SubmitScore(lbId, score, callback);
		}

		// Token: 0x06002F03 RID: 12035 RVA: 0x000C61B8 File Offset: 0x000C43B8
		public void LoadScores(string leaderboardID, Action<IScore[]> callback)
		{
			GooglePlayGames.OurUtils.Logger.w("PlayGamesPlatform.LoadScores not implemented.");
			if (callback != null)
			{
				callback(new IScore[0]);
			}
		}

		// Token: 0x06002F04 RID: 12036 RVA: 0x000C61D8 File Offset: 0x000C43D8
		public ILeaderboard CreateLeaderboard()
		{
			GooglePlayGames.OurUtils.Logger.w("PlayGamesPlatform.CreateLeaderboard not implemented. Returning null.");
			return null;
		}

		// Token: 0x06002F05 RID: 12037 RVA: 0x000C61E8 File Offset: 0x000C43E8
		public void ShowAchievementsUI()
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("ShowAchievementsUI can only be called after authentication.");
				return;
			}
			GooglePlayGames.OurUtils.Logger.d("ShowAchievementsUI");
			this.mClient.ShowAchievementsUI();
		}

		// Token: 0x06002F06 RID: 12038 RVA: 0x000C6218 File Offset: 0x000C4418
		public void ShowLeaderboardUI()
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("ShowLeaderboardUI can only be called after authentication.");
				return;
			}
			GooglePlayGames.OurUtils.Logger.d("ShowLeaderboardUI");
			this.mClient.ShowLeaderboardUI(this.MapId(this.mDefaultLbUi));
		}

		// Token: 0x06002F07 RID: 12039 RVA: 0x000C625C File Offset: 0x000C445C
		public void ShowLeaderboardUI(string lbId)
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("ShowLeaderboardUI can only be called after authentication.");
				return;
			}
			GooglePlayGames.OurUtils.Logger.d("ShowLeaderboardUI, lbId=" + lbId);
			if (lbId != null)
			{
				lbId = this.MapId(lbId);
			}
			this.mClient.ShowLeaderboardUI(lbId);
		}

		// Token: 0x06002F08 RID: 12040 RVA: 0x000C62AC File Offset: 0x000C44AC
		public void SetDefaultLeaderboardForUI(string lbid)
		{
			GooglePlayGames.OurUtils.Logger.d("SetDefaultLeaderboardForUI: " + lbid);
			if (lbid != null)
			{
				lbid = this.MapId(lbid);
			}
			this.mDefaultLbUi = lbid;
		}

		// Token: 0x06002F09 RID: 12041 RVA: 0x000C62E0 File Offset: 0x000C44E0
		public void LoadFriends(ILocalUser user, Action<bool> callback)
		{
			GooglePlayGames.OurUtils.Logger.w("PlayGamesPlatform.LoadFriends not implemented.");
			if (callback != null)
			{
				callback(false);
			}
		}

		// Token: 0x06002F0A RID: 12042 RVA: 0x000C62FC File Offset: 0x000C44FC
		public void LoadScores(ILeaderboard board, Action<bool> callback)
		{
			GooglePlayGames.OurUtils.Logger.w("PlayGamesPlatform.LoadScores not implemented.");
			if (callback != null)
			{
				callback(false);
			}
		}

		// Token: 0x06002F0B RID: 12043 RVA: 0x000C6318 File Offset: 0x000C4518
		public bool GetLoading(ILeaderboard board)
		{
			return false;
		}

		// Token: 0x06002F0C RID: 12044 RVA: 0x000C631C File Offset: 0x000C451C
		public void SetCloudCacheEncrypter(BufferEncrypter encrypter)
		{
			this.mClient.SetCloudCacheEncrypter(encrypter);
		}

		// Token: 0x06002F0D RID: 12045 RVA: 0x000C632C File Offset: 0x000C452C
		public void LoadState(int slot, OnStateLoadedListener listener)
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("LoadState can only be called after authentication.");
				if (listener != null)
				{
					listener.OnStateLoaded(false, slot, null);
				}
				return;
			}
			this.mClient.LoadState(slot, listener);
		}

		// Token: 0x06002F0E RID: 12046 RVA: 0x000C636C File Offset: 0x000C456C
		public void UpdateState(int slot, byte[] data, OnStateLoadedListener listener)
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("UpdateState can only be called after authentication.");
				if (listener != null)
				{
					listener.OnStateSaved(false, slot);
				}
				return;
			}
			this.mClient.UpdateState(slot, data, listener);
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06002F0F RID: 12047 RVA: 0x000C63AC File Offset: 0x000C45AC
		public ILocalUser localUser
		{
			get
			{
				return this.mLocalUser;
			}
		}

		// Token: 0x06002F10 RID: 12048 RVA: 0x000C63B4 File Offset: 0x000C45B4
		public void RegisterInvitationDelegate(InvitationReceivedDelegate deleg)
		{
			this.mClient.RegisterInvitationDelegate(deleg);
		}

		// Token: 0x06002F11 RID: 12049 RVA: 0x000C63C4 File Offset: 0x000C45C4
		private string MapId(string id)
		{
			if (id == null)
			{
				return null;
			}
			if (this.mIdMap.ContainsKey(id))
			{
				string text = this.mIdMap[id];
				GooglePlayGames.OurUtils.Logger.d("Mapping alias " + id + " to ID " + text);
				return text;
			}
			return id;
		}

		// Token: 0x04001E04 RID: 7684
		private static PlayGamesPlatform sInstance;

		// Token: 0x04001E05 RID: 7685
		private PlayGamesLocalUser mLocalUser;

		// Token: 0x04001E06 RID: 7686
		private IPlayGamesClient mClient;

		// Token: 0x04001E07 RID: 7687
		private string mDefaultLbUi;

		// Token: 0x04001E08 RID: 7688
		private Dictionary<string, string> mIdMap = new Dictionary<string, string>();
	}
}
