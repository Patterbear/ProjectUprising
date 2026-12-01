using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000528 RID: 1320
	public class GameCenterManager : PlatformManagerAbstract
	{
		// Token: 0x060022C7 RID: 8903 RVA: 0x0008ECD4 File Offset: 0x0008CED4
		public GameCenterManager()
		{
			GameObject gameObject = new GameObject("gc_callbacks", new Type[]
			{
				typeof(SparxGameCenterManager)
			});
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			this._callbacks = gameObject.GetComponent<SparxGameCenterManager>();
			if (this._callbacks == null)
			{
				Debug.LogError("Callbacks is null !!!", new object[0]);
			}
			this._callbacks.emitter.On<object>("leaderboardTitle", new Action<object>(this.OnLeaderboardTitle));
			this._callbacks.emitter.On<string>("progress", new Action<string>(this.OnReportProgress));
			this._callbacks.emitter.On<string>("score", new Action<string>(this.OnReportScore));
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x060022C8 RID: 8904 RVA: 0x0008EDA0 File Offset: 0x0008CFA0
		public override bool IsLoggedIn
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060022C9 RID: 8905 RVA: 0x0008EDA4 File Offset: 0x0008CFA4
		public override void Initialize(Config config)
		{
		}

		// Token: 0x060022CA RID: 8906 RVA: 0x0008EDA8 File Offset: 0x0008CFA8
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
		}

		// Token: 0x060022CB RID: 8907 RVA: 0x0008EDB4 File Offset: 0x0008CFB4
		public override void ResetAchievements()
		{
			base.ResetAchievements();
		}

		// Token: 0x060022CC RID: 8908 RVA: 0x0008EDBC File Offset: 0x0008CFBC
		private void OnReportScore(string error)
		{
			Debug.Log("OnReportScore {0}", new object[]
			{
				error
			});
			base.UpdatesDone();
		}

		// Token: 0x060022CD RID: 8909 RVA: 0x0008EDD8 File Offset: 0x0008CFD8
		private void OnReportProgress(string error)
		{
			Debug.Log("OnReportProgress {0}", new object[]
			{
				error
			});
			base.UpdatesDone();
		}

		// Token: 0x060022CE RID: 8910 RVA: 0x0008EDF4 File Offset: 0x0008CFF4
		public override void Disconnect(bool isLogout)
		{
			base.State = SubSystemState.Disconnected;
		}

		// Token: 0x060022CF RID: 8911 RVA: 0x0008EE00 File Offset: 0x0008D000
		public override void ShowLeaderboardUI()
		{
			Debug.Log("ShowLeaderboardUI", new object[0]);
			Social.ShowLeaderboardUI();
		}

		// Token: 0x060022D0 RID: 8912 RVA: 0x0008EE18 File Offset: 0x0008D018
		public override void ShowAchievementsUI()
		{
			Debug.Log("ShowAchievementsUI", new object[0]);
			Social.ShowAchievementsUI();
		}

		// Token: 0x060022D1 RID: 8913 RVA: 0x0008EE30 File Offset: 0x0008D030
		public void IssueChallengeAchievement(string achievementName, string players, string message)
		{
		}

		// Token: 0x060022D2 RID: 8914 RVA: 0x0008EE34 File Offset: 0x0008D034
		public void GetAchievementChallengeablePlayers(string achievementName, Action<string, string> callback)
		{
			this._callbacks.emitter.Once<object>("achievementChallengePlayers", delegate(object result)
			{
				string text = Dot.String("players", result, string.Empty);
				Debug.Log("Got list of challengeable players: " + text, new object[0]);
				if (callback != null)
				{
					callback(achievementName, text);
				}
			});
		}

		// Token: 0x060022D3 RID: 8915 RVA: 0x0008EE78 File Offset: 0x0008D078
		public void IssueChallengeScore(string leaderboardId, string players, string message)
		{
		}

		// Token: 0x060022D4 RID: 8916 RVA: 0x0008EE7C File Offset: 0x0008D07C
		public void GetScoreChallengeablePlayers(string leaderboardId, int playerScore, Action<string, string> callback)
		{
			this._callbacks.emitter.Once<object>("scoreChallengePlayers", delegate(object result)
			{
				string text = Dot.String("players", result, string.Empty);
				Debug.Log("Got list of challengeable players: " + text, new object[0]);
				if (callback != null)
				{
					callback(leaderboardId, text);
				}
			});
		}

		// Token: 0x060022D5 RID: 8917 RVA: 0x0008EEC0 File Offset: 0x0008D0C0
		public void GetLeaderboardTitle(string leaderboardId, Action<string, string> callback)
		{
			this._leaderboardTitleCallback = callback;
		}

		// Token: 0x060022D6 RID: 8918 RVA: 0x0008EECC File Offset: 0x0008D0CC
		private void OnLeaderboardTitle(object result)
		{
			string text = Dot.String("data", result, string.Empty);
			char[] separator = new char[]
			{
				';'
			};
			string[] array = text.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			if (this._leaderboardTitleCallback != null && array.Length == 2)
			{
				this._leaderboardTitleCallback(array[0], array[1]);
			}
		}

		// Token: 0x060022D7 RID: 8919 RVA: 0x0008EF24 File Offset: 0x0008D124
		public void GetActiveChallenges(Action<string> callback)
		{
			this._callbacks.emitter.Once<object>("activeChallenges", delegate(object result)
			{
				string text = Dot.String("challenges", result, string.Empty);
				Debug.Log("Got list of active challenges: " + text, new object[0]);
				if (callback != null)
				{
					callback(text);
				}
			});
		}

		// Token: 0x060022D8 RID: 8920 RVA: 0x0008EF60 File Offset: 0x0008D160
		public void DeclineChallenge(string challengerId, string challengeId)
		{
		}

		// Token: 0x060022D9 RID: 8921 RVA: 0x0008EF64 File Offset: 0x0008D164
		public void DisplayGcChallengeUI()
		{
		}

		// Token: 0x060022DA RID: 8922 RVA: 0x0008EF68 File Offset: 0x0008D168
		protected override bool ApplyUpdates(List<PlatformManagerAbstract.ProgressUpdate> updates)
		{
			updates.Clear();
			return false;
		}

		// Token: 0x060022DB RID: 8923 RVA: 0x0008EF74 File Offset: 0x0008D174
		protected override bool ApplyUpdates(List<PlatformManagerAbstract.ScoreUpdate> updates)
		{
			updates.Clear();
			return false;
		}

		// Token: 0x040015ED RID: 5613
		private SparxGameCenterManager _callbacks;

		// Token: 0x040015EE RID: 5614
		private Action<string, string> _leaderboardTitleCallback;
	}
}
