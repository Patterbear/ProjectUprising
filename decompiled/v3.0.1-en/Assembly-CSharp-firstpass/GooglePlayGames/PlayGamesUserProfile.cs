using System;
using UnityEngine;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
	// Token: 0x020006A7 RID: 1703
	public class PlayGamesUserProfile : IUserProfile
	{
		// Token: 0x06002F1C RID: 12060 RVA: 0x000C648C File Offset: 0x000C468C
		internal PlayGamesUserProfile()
		{
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06002F1D RID: 12061 RVA: 0x000C6494 File Offset: 0x000C4694
		public string userName
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06002F1E RID: 12062 RVA: 0x000C649C File Offset: 0x000C469C
		public string id
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06002F1F RID: 12063 RVA: 0x000C64A4 File Offset: 0x000C46A4
		public bool isFriend
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06002F20 RID: 12064 RVA: 0x000C64A8 File Offset: 0x000C46A8
		public UserState state
		{
			get
			{
				return UserState.Online;
			}
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06002F21 RID: 12065 RVA: 0x000C64AC File Offset: 0x000C46AC
		public Texture2D image
		{
			get
			{
				return null;
			}
		}
	}
}
