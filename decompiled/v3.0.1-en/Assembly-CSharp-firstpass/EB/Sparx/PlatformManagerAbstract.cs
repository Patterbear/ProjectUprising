using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000588 RID: 1416
	public abstract class PlatformManagerAbstract : SubSystem, Updatable
	{
		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x060026B2 RID: 9906 RVA: 0x0009E518 File Offset: 0x0009C718
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x060026B3 RID: 9907
		public abstract bool IsLoggedIn { get; }

		// Token: 0x060026B4 RID: 9908
		protected abstract bool ApplyUpdates(List<PlatformManagerAbstract.ProgressUpdate> updates);

		// Token: 0x060026B5 RID: 9909
		protected abstract bool ApplyUpdates(List<PlatformManagerAbstract.ScoreUpdate> updates);

		// Token: 0x060026B6 RID: 9910 RVA: 0x0009E51C File Offset: 0x0009C71C
		protected PlatformManagerAbstract.ScoreUpdate GetScoreUpdate(string id)
		{
			PlatformManagerAbstract.ScoreUpdate scoreUpdate = this._scoreUpdates.Find((PlatformManagerAbstract.ScoreUpdate a) => a.Id == id);
			if (scoreUpdate == null)
			{
				scoreUpdate = new PlatformManagerAbstract.ScoreUpdate(id);
				this._scoreUpdates.Add(scoreUpdate);
			}
			return scoreUpdate;
		}

		// Token: 0x060026B7 RID: 9911 RVA: 0x0009E570 File Offset: 0x0009C770
		protected PlatformManagerAbstract.ProgressUpdate GetProgessUpdate(string id)
		{
			PlatformManagerAbstract.ProgressUpdate progressUpdate = this._progressUpdates.Find((PlatformManagerAbstract.ProgressUpdate a) => a.Id == id);
			if (progressUpdate == null)
			{
				progressUpdate = new PlatformManagerAbstract.ProgressUpdate(id);
				this._progressUpdates.Add(progressUpdate);
			}
			return progressUpdate;
		}

		// Token: 0x060026B8 RID: 9912 RVA: 0x0009E5C4 File Offset: 0x0009C7C4
		protected void UpdatesDone()
		{
			this._updateInProgress = false;
		}

		// Token: 0x060026B9 RID: 9913 RVA: 0x0009E5D0 File Offset: 0x0009C7D0
		public void Delay(float delay)
		{
			this._scoreDelay = Mathf.Max(this._scoreDelay, delay);
			this._progressDelay = Mathf.Max(this._progressDelay, delay);
		}

		// Token: 0x060026BA RID: 9914 RVA: 0x0009E604 File Offset: 0x0009C804
		public void ReportScore(string leaderboardId, int score)
		{
			this.GetScoreUpdate(leaderboardId).Score = score;
			this._scoreDelay = 0.5f;
		}

		// Token: 0x060026BB RID: 9915 RVA: 0x0009E620 File Offset: 0x0009C820
		public void ReportProgress(string achievementId, float percent)
		{
			percent = Mathf.Clamp(percent, 0f, 100f);
			this.GetProgessUpdate(achievementId).Percent = percent;
			this._progressDelay = 0.5f;
		}

		// Token: 0x060026BC RID: 9916 RVA: 0x0009E658 File Offset: 0x0009C858
		public virtual void Update()
		{
			if (base.State != SubSystemState.Connected || !this.IsLoggedIn)
			{
				return;
			}
			this._progressDelay -= Time.deltaTime;
			this._scoreDelay -= Time.deltaTime;
			if (!this._updateInProgress)
			{
				if (this._progressUpdates.Count > 0 && this._progressDelay < 0f)
				{
					Debug.Log("Doing progress updates {0}", new object[]
					{
						this._progressUpdates.Count
					});
					this._updateInProgress = true;
					if (!this.ApplyUpdates(this._progressUpdates))
					{
						this.UpdatesDone();
					}
					return;
				}
				if (this._scoreUpdates.Count > 0 && this._scoreDelay < 0f)
				{
					Debug.Log("Doing score updates {0}", new object[]
					{
						this._scoreUpdates.Count
					});
					this._updateInProgress = true;
					if (!this.ApplyUpdates(this._scoreUpdates))
					{
						this.UpdatesDone();
					}
					return;
				}
			}
		}

		// Token: 0x060026BD RID: 9917 RVA: 0x0009E774 File Offset: 0x0009C974
		public virtual void ResetAchievements()
		{
			this._progressUpdates.Clear();
		}

		// Token: 0x060026BE RID: 9918
		public abstract void ShowLeaderboardUI();

		// Token: 0x060026BF RID: 9919
		public abstract void ShowAchievementsUI();

		// Token: 0x040017EE RID: 6126
		private const float kDefaultDelay = 0.5f;

		// Token: 0x040017EF RID: 6127
		private List<PlatformManagerAbstract.ScoreUpdate> _scoreUpdates = new List<PlatformManagerAbstract.ScoreUpdate>();

		// Token: 0x040017F0 RID: 6128
		private List<PlatformManagerAbstract.ProgressUpdate> _progressUpdates = new List<PlatformManagerAbstract.ProgressUpdate>();

		// Token: 0x040017F1 RID: 6129
		private float _scoreDelay;

		// Token: 0x040017F2 RID: 6130
		private float _progressDelay;

		// Token: 0x040017F3 RID: 6131
		private bool _updateInProgress;

		// Token: 0x02000589 RID: 1417
		[Serializable]
		protected class ScoreUpdate
		{
			// Token: 0x060026C0 RID: 9920 RVA: 0x0009E784 File Offset: 0x0009C984
			public ScoreUpdate(string id)
			{
				this.Id = id;
			}

			// Token: 0x040017F4 RID: 6132
			public string Id;

			// Token: 0x040017F5 RID: 6133
			public int Score;
		}

		// Token: 0x0200058A RID: 1418
		[Serializable]
		protected class ProgressUpdate
		{
			// Token: 0x060026C1 RID: 9921 RVA: 0x0009E794 File Offset: 0x0009C994
			public ProgressUpdate(string id)
			{
				this.Id = id;
			}

			// Token: 0x040017F6 RID: 6134
			public string Id;

			// Token: 0x040017F7 RID: 6135
			public float Percent;
		}
	}
}
