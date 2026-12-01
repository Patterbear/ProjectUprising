using System;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
	// Token: 0x020006A3 RID: 1699
	public class PlayGamesAchievement : IAchievement
	{
		// Token: 0x06002ED7 RID: 11991 RVA: 0x000C5B68 File Offset: 0x000C3D68
		internal PlayGamesAchievement()
		{
		}

		// Token: 0x06002ED8 RID: 11992 RVA: 0x000C5B9C File Offset: 0x000C3D9C
		public void ReportProgress(Action<bool> callback)
		{
			PlayGamesPlatform.Instance.ReportProgress(this.mId, this.mPercentComplete, callback);
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06002ED9 RID: 11993 RVA: 0x000C5BB8 File Offset: 0x000C3DB8
		// (set) Token: 0x06002EDA RID: 11994 RVA: 0x000C5BC0 File Offset: 0x000C3DC0
		public string id
		{
			get
			{
				return this.mId;
			}
			set
			{
				this.mId = value;
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06002EDB RID: 11995 RVA: 0x000C5BCC File Offset: 0x000C3DCC
		// (set) Token: 0x06002EDC RID: 11996 RVA: 0x000C5BD4 File Offset: 0x000C3DD4
		public double percentCompleted
		{
			get
			{
				return this.mPercentComplete;
			}
			set
			{
				this.mPercentComplete = value;
			}
		}

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06002EDD RID: 11997 RVA: 0x000C5BE0 File Offset: 0x000C3DE0
		public bool completed
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06002EDE RID: 11998 RVA: 0x000C5BE4 File Offset: 0x000C3DE4
		public bool hidden
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06002EDF RID: 11999 RVA: 0x000C5BE8 File Offset: 0x000C3DE8
		public DateTime lastReportedDate
		{
			get
			{
				return this.mLastReportedDate;
			}
		}

		// Token: 0x04001E00 RID: 7680
		private string mId = string.Empty;

		// Token: 0x04001E01 RID: 7681
		private double mPercentComplete;

		// Token: 0x04001E02 RID: 7682
		private DateTime mLastReportedDate = new DateTime(1970, 1, 1, 0, 0, 0, 0);
	}
}
