using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi.Multiplayer;

namespace GooglePlayGames.BasicApi
{
	// Token: 0x02000693 RID: 1683
	public class DummyClient : IPlayGamesClient
	{
		// Token: 0x06002E5B RID: 11867 RVA: 0x000C5444 File Offset: 0x000C3644
		public void Authenticate(Action<bool> callback, bool silent)
		{
			if (callback != null)
			{
				callback(false);
			}
		}

		// Token: 0x06002E5C RID: 11868 RVA: 0x000C5454 File Offset: 0x000C3654
		public bool IsAuthenticated()
		{
			return false;
		}

		// Token: 0x06002E5D RID: 11869 RVA: 0x000C5458 File Offset: 0x000C3658
		public void SignOut()
		{
		}

		// Token: 0x06002E5E RID: 11870 RVA: 0x000C545C File Offset: 0x000C365C
		public string GetUserId()
		{
			return "DummyID";
		}

		// Token: 0x06002E5F RID: 11871 RVA: 0x000C5464 File Offset: 0x000C3664
		public string GetUserDisplayName()
		{
			return "Player";
		}

		// Token: 0x06002E60 RID: 11872 RVA: 0x000C546C File Offset: 0x000C366C
		public List<Achievement> GetAchievements()
		{
			return new List<Achievement>();
		}

		// Token: 0x06002E61 RID: 11873 RVA: 0x000C5474 File Offset: 0x000C3674
		public Achievement GetAchievement(string achId)
		{
			return null;
		}

		// Token: 0x06002E62 RID: 11874 RVA: 0x000C5478 File Offset: 0x000C3678
		public void UnlockAchievement(string achId, Action<bool> callback)
		{
			if (callback != null)
			{
				callback(false);
			}
		}

		// Token: 0x06002E63 RID: 11875 RVA: 0x000C5488 File Offset: 0x000C3688
		public void RevealAchievement(string achId, Action<bool> callback)
		{
			if (callback != null)
			{
				callback(false);
			}
		}

		// Token: 0x06002E64 RID: 11876 RVA: 0x000C5498 File Offset: 0x000C3698
		public void IncrementAchievement(string achId, int steps, Action<bool> callback)
		{
			if (callback != null)
			{
				callback(false);
			}
		}

		// Token: 0x06002E65 RID: 11877 RVA: 0x000C54A8 File Offset: 0x000C36A8
		public void SetStepsAchievement(string achId, int steps, Action<bool> callback)
		{
			if (callback != null)
			{
				callback(false);
			}
		}

		// Token: 0x06002E66 RID: 11878 RVA: 0x000C54B8 File Offset: 0x000C36B8
		public void ShowAchievementsUI()
		{
		}

		// Token: 0x06002E67 RID: 11879 RVA: 0x000C54BC File Offset: 0x000C36BC
		public void ShowLeaderboardUI(string lbId)
		{
		}

		// Token: 0x06002E68 RID: 11880 RVA: 0x000C54C0 File Offset: 0x000C36C0
		public void SubmitScore(string lbId, long score, Action<bool> callback)
		{
			if (callback != null)
			{
				callback(false);
			}
		}

		// Token: 0x06002E69 RID: 11881 RVA: 0x000C54D0 File Offset: 0x000C36D0
		public void LoadState(int slot, OnStateLoadedListener listener)
		{
			if (listener != null)
			{
				listener.OnStateLoaded(false, slot, null);
			}
		}

		// Token: 0x06002E6A RID: 11882 RVA: 0x000C54E4 File Offset: 0x000C36E4
		public void UpdateState(int slot, byte[] data, OnStateLoadedListener listener)
		{
		}

		// Token: 0x06002E6B RID: 11883 RVA: 0x000C54E8 File Offset: 0x000C36E8
		public void SetCloudCacheEncrypter(BufferEncrypter encrypter)
		{
		}

		// Token: 0x06002E6C RID: 11884 RVA: 0x000C54EC File Offset: 0x000C36EC
		public IRealTimeMultiplayerClient GetRtmpClient()
		{
			return null;
		}

		// Token: 0x06002E6D RID: 11885 RVA: 0x000C54F0 File Offset: 0x000C36F0
		public ITurnBasedMultiplayerClient GetTbmpClient()
		{
			return null;
		}

		// Token: 0x06002E6E RID: 11886 RVA: 0x000C54F4 File Offset: 0x000C36F4
		public void RegisterInvitationDelegate(InvitationReceivedDelegate deleg)
		{
		}

		// Token: 0x06002E6F RID: 11887 RVA: 0x000C54F8 File Offset: 0x000C36F8
		public Invitation GetInvitationFromNotification()
		{
			return null;
		}

		// Token: 0x06002E70 RID: 11888 RVA: 0x000C54FC File Offset: 0x000C36FC
		public bool HasInvitationFromNotification()
		{
			return false;
		}
	}
}
