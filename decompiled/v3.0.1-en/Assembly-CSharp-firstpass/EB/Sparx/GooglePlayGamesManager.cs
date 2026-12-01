using System;
using System.Collections.Generic;
using GooglePlayGames;
using GooglePlayGames.Android;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000538 RID: 1336
	public class GooglePlayGamesManager : PlatformManagerAbstract
	{
		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x0600233F RID: 9023 RVA: 0x00090E60 File Offset: 0x0008F060
		// (set) Token: 0x06002340 RID: 9024 RVA: 0x00090E74 File Offset: 0x0008F074
		public static bool GooglePlaySilentLogin
		{
			get
			{
				return PlayerPrefs.GetInt("GooglePlaySilentLogin", 0) != 0;
			}
			set
			{
				PlayerPrefs.SetInt("GooglePlaySilentLogin", (!value) ? 0 : 1);
			}
		}

		// Token: 0x06002341 RID: 9025 RVA: 0x00090E90 File Offset: 0x0008F090
		public override void Initialize(Config config)
		{
			this._platform = PlayGamesPlatform.Instance;
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x06002342 RID: 9026 RVA: 0x00090EA0 File Offset: 0x0008F0A0
		public override bool IsLoggedIn
		{
			get
			{
				return this._platform.IsAuthenticated();
			}
		}

		// Token: 0x06002343 RID: 9027 RVA: 0x00090EB0 File Offset: 0x0008F0B0
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06002344 RID: 9028 RVA: 0x00090EBC File Offset: 0x0008F0BC
		public override void Disconnect(bool isLogout)
		{
			this._authId = string.Empty;
			base.State = SubSystemState.Disconnected;
		}

		// Token: 0x06002345 RID: 9029 RVA: 0x00090ED0 File Offset: 0x0008F0D0
		public void AddIdMapping(string alias, string id)
		{
			this._platform.AddIdMapping(alias, id);
		}

		// Token: 0x06002346 RID: 9030 RVA: 0x00090EE0 File Offset: 0x0008F0E0
		public void Authenticate(bool silent, Action<bool> cb)
		{
			if (this.IsLoggedIn)
			{
				cb(true);
				return;
			}
			if (this.willAuthenticate != null && !GooglePlayGamesManager.GooglePlaySilentLogin)
			{
				this.willAuthenticate(delegate(bool result)
				{
					GooglePlayGamesManager.GooglePlaySilentLogin = true;
					if (result)
					{
						this.AuthenticateInternal(false, cb);
					}
					else
					{
						cb(false);
					}
				});
			}
			else
			{
				this.AuthenticateInternal(silent, cb);
			}
		}

		// Token: 0x06002347 RID: 9031 RVA: 0x00090F58 File Offset: 0x0008F158
		private void AuthenticateInternal(bool silent, Action<bool> cb)
		{
			this._events.Once<bool>("authenticate", cb);
			this._platform.Authenticate(new Action<bool>(this.OnAuthenticate), silent);
		}

		// Token: 0x06002348 RID: 9032 RVA: 0x00090F90 File Offset: 0x0008F190
		private void OnAuthenticate(bool result)
		{
			Debug.Log("GooglePlayGamesManager: Authenticate: " + result, new object[0]);
			this._events.Emit<bool>("authenticate", result);
			if (result)
			{
				this._authId = this._platform.localUser.id;
				Debug.Log("GPG Local User is: " + this._authId, new object[0]);
			}
			else
			{
				this._authId = string.Empty;
			}
		}

		// Token: 0x06002349 RID: 9033 RVA: 0x00091010 File Offset: 0x0008F210
		protected override bool ApplyUpdates(List<PlatformManagerAbstract.ProgressUpdate> updates)
		{
			PlatformManagerAbstract.ProgressUpdate progressUpdate = updates[0];
			updates.RemoveAt(0);
			if (this._platform != null)
			{
				this._platform.ReportProgress(progressUpdate.Id, (double)progressUpdate.Percent, delegate(bool result)
				{
					base.UpdatesDone();
				});
				return true;
			}
			return false;
		}

		// Token: 0x0600234A RID: 9034 RVA: 0x00091060 File Offset: 0x0008F260
		protected override bool ApplyUpdates(List<PlatformManagerAbstract.ScoreUpdate> updates)
		{
			PlatformManagerAbstract.ScoreUpdate scoreUpdate = updates[0];
			updates.RemoveAt(0);
			if (this._platform != null)
			{
				this._platform.ReportScore((long)scoreUpdate.Score, scoreUpdate.Id, delegate(bool result)
				{
					base.UpdatesDone();
				});
				return true;
			}
			return false;
		}

		// Token: 0x0600234B RID: 9035 RVA: 0x000910B0 File Offset: 0x0008F2B0
		public void Logout()
		{
			if (this._platform != null)
			{
				GooglePlayGamesManager.GooglePlaySilentLogin = false;
				this._platform.SignOut();
			}
		}

		// Token: 0x0600234C RID: 9036 RVA: 0x000910D0 File Offset: 0x0008F2D0
		public override void ShowAchievementsUI()
		{
			Debug.Log("ShowAchievementsUI", new object[0]);
			if (this._platform != null)
			{
				this._platform.ShowAchievementsUI();
			}
		}

		// Token: 0x0600234D RID: 9037 RVA: 0x00091104 File Offset: 0x0008F304
		public override void ShowLeaderboardUI()
		{
			Debug.Log("ShowLeaderboardUI", new object[0]);
			if (this._platform != null)
			{
				this._platform.ShowLeaderboardUI();
			}
		}

		// Token: 0x0600234E RID: 9038 RVA: 0x00091138 File Offset: 0x0008F338
		public string GetEmail()
		{
			AndroidClient androidClient = (AndroidClient)this._platform.Client;
			AndroidJavaObject apiClient = androidClient.GHManager.GetApiClient();
			string text = this._helpers.CallStatic<string>("getEmail", new object[]
			{
				apiClient
			});
			Debug.Log("Android Get Email: {0}", new object[]
			{
				text
			});
			return text;
		}

		// Token: 0x0600234F RID: 9039 RVA: 0x00091194 File Offset: 0x0008F394
		public void GetToken(string client_id, Action<string> callback)
		{
			if (!this.IsLoggedIn)
			{
				callback(null);
				return;
			}
			AndroidClient androidClient = (AndroidClient)this._platform.Client;
			AndroidJavaObject apiClient = androidClient.GHManager.GetApiClient();
			string text;
			if (!string.IsNullOrEmpty(client_id))
			{
				text = this._helpers.CallStatic<string>("getJWT", new object[]
				{
					apiClient,
					client_id
				});
			}
			else
			{
				text = this._helpers.CallStatic<string>("getToken", new object[]
				{
					apiClient
				});
			}
			Debug.Log("Android Get Token: {0}", new object[]
			{
				text
			});
			callback(text);
		}

		// Token: 0x0400161E RID: 5662
		private PlayGamesPlatform _platform;

		// Token: 0x0400161F RID: 5663
		public Action<Action<bool>> willAuthenticate;

		// Token: 0x04001620 RID: 5664
		private AndroidJavaClass _helpers = new AndroidJavaClass("com.explodingbarrel.gpg.Helpers");

		// Token: 0x04001621 RID: 5665
		private EventEmitter _events = new EventEmitter();

		// Token: 0x04001622 RID: 5666
		private string _authId = string.Empty;
	}
}
