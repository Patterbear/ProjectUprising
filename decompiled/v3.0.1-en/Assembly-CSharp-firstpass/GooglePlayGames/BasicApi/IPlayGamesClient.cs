using System;
using GooglePlayGames.BasicApi.Multiplayer;

namespace GooglePlayGames.BasicApi
{
	// Token: 0x02000694 RID: 1684
	public interface IPlayGamesClient
	{
		// Token: 0x06002E71 RID: 11889
		void Authenticate(Action<bool> callback, bool silent);

		// Token: 0x06002E72 RID: 11890
		bool IsAuthenticated();

		// Token: 0x06002E73 RID: 11891
		void SignOut();

		// Token: 0x06002E74 RID: 11892
		string GetUserId();

		// Token: 0x06002E75 RID: 11893
		string GetUserDisplayName();

		// Token: 0x06002E76 RID: 11894
		Achievement GetAchievement(string achId);

		// Token: 0x06002E77 RID: 11895
		void UnlockAchievement(string achId, Action<bool> callback);

		// Token: 0x06002E78 RID: 11896
		void RevealAchievement(string achId, Action<bool> callback);

		// Token: 0x06002E79 RID: 11897
		void IncrementAchievement(string achId, int steps, Action<bool> callback);

		// Token: 0x06002E7A RID: 11898
		void SetStepsAchievement(string achId, int steps, Action<bool> callback);

		// Token: 0x06002E7B RID: 11899
		void ShowAchievementsUI();

		// Token: 0x06002E7C RID: 11900
		void ShowLeaderboardUI(string lbId);

		// Token: 0x06002E7D RID: 11901
		void SubmitScore(string lbId, long score, Action<bool> callback);

		// Token: 0x06002E7E RID: 11902
		void SetCloudCacheEncrypter(BufferEncrypter encrypter);

		// Token: 0x06002E7F RID: 11903
		void LoadState(int slot, OnStateLoadedListener listener);

		// Token: 0x06002E80 RID: 11904
		void UpdateState(int slot, byte[] data, OnStateLoadedListener listener);

		// Token: 0x06002E81 RID: 11905
		IRealTimeMultiplayerClient GetRtmpClient();

		// Token: 0x06002E82 RID: 11906
		ITurnBasedMultiplayerClient GetTbmpClient();

		// Token: 0x06002E83 RID: 11907
		void RegisterInvitationDelegate(InvitationReceivedDelegate deleg);
	}
}
