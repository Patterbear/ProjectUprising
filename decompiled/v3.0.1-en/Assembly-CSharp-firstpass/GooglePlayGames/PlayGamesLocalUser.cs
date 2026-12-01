using System;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
	// Token: 0x020006A4 RID: 1700
	public class PlayGamesLocalUser : PlayGamesUserProfile, IUserProfile, ILocalUser
	{
		// Token: 0x06002EE0 RID: 12000 RVA: 0x000C5BF0 File Offset: 0x000C3DF0
		internal PlayGamesLocalUser(PlayGamesPlatform plaf)
		{
			this.mPlatform = plaf;
		}

		// Token: 0x06002EE1 RID: 12001 RVA: 0x000C5C00 File Offset: 0x000C3E00
		public void Authenticate(Action<bool> callback)
		{
			this.mPlatform.Authenticate(callback);
		}

		// Token: 0x06002EE2 RID: 12002 RVA: 0x000C5C10 File Offset: 0x000C3E10
		public void Authenticate(Action<bool> callback, bool silent)
		{
			this.mPlatform.Authenticate(callback, silent);
		}

		// Token: 0x06002EE3 RID: 12003 RVA: 0x000C5C20 File Offset: 0x000C3E20
		public void LoadFriends(Action<bool> callback)
		{
			if (callback != null)
			{
				callback(false);
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06002EE4 RID: 12004 RVA: 0x000C5C30 File Offset: 0x000C3E30
		public IUserProfile[] friends
		{
			get
			{
				return new IUserProfile[0];
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06002EE5 RID: 12005 RVA: 0x000C5C38 File Offset: 0x000C3E38
		public bool authenticated
		{
			get
			{
				return this.mPlatform.IsAuthenticated();
			}
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06002EE6 RID: 12006 RVA: 0x000C5C48 File Offset: 0x000C3E48
		public bool underage
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06002EE7 RID: 12007 RVA: 0x000C5C4C File Offset: 0x000C3E4C
		public new string userName
		{
			get
			{
				return (!this.authenticated) ? string.Empty : this.mPlatform.GetUserDisplayName();
			}
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06002EE8 RID: 12008 RVA: 0x000C5C7C File Offset: 0x000C3E7C
		public new string id
		{
			get
			{
				return (!this.authenticated) ? string.Empty : this.mPlatform.GetUserId();
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06002EE9 RID: 12009 RVA: 0x000C5CAC File Offset: 0x000C3EAC
		public new bool isFriend
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06002EEA RID: 12010 RVA: 0x000C5CB0 File Offset: 0x000C3EB0
		public new UserState state
		{
			get
			{
				return UserState.Online;
			}
		}

		// Token: 0x04001E03 RID: 7683
		private PlayGamesPlatform mPlatform;
	}
}
