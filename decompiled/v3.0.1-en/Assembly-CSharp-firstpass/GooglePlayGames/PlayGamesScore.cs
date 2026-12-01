using System;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
	// Token: 0x020006A6 RID: 1702
	public class PlayGamesScore : IScore
	{
		// Token: 0x06002F13 RID: 12051 RVA: 0x000C6418 File Offset: 0x000C4618
		public void ReportScore(Action<bool> callback)
		{
			PlayGamesPlatform.Instance.ReportScore(this.mValue, this.mLbId, callback);
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06002F14 RID: 12052 RVA: 0x000C6434 File Offset: 0x000C4634
		// (set) Token: 0x06002F15 RID: 12053 RVA: 0x000C643C File Offset: 0x000C463C
		public string leaderboardID
		{
			get
			{
				return this.mLbId;
			}
			set
			{
				this.mLbId = value;
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06002F16 RID: 12054 RVA: 0x000C6448 File Offset: 0x000C4648
		// (set) Token: 0x06002F17 RID: 12055 RVA: 0x000C6450 File Offset: 0x000C4650
		public long value
		{
			get
			{
				return this.mValue;
			}
			set
			{
				this.mValue = value;
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06002F18 RID: 12056 RVA: 0x000C645C File Offset: 0x000C465C
		public DateTime date
		{
			get
			{
				return new DateTime(1970, 1, 1, 0, 0, 0);
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06002F19 RID: 12057 RVA: 0x000C6470 File Offset: 0x000C4670
		public string formattedValue
		{
			get
			{
				return this.mValue.ToString();
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06002F1A RID: 12058 RVA: 0x000C6480 File Offset: 0x000C4680
		public string userID
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06002F1B RID: 12059 RVA: 0x000C6488 File Offset: 0x000C4688
		public int rank
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x04001E09 RID: 7689
		private string mLbId;

		// Token: 0x04001E0A RID: 7690
		private long mValue;
	}
}
