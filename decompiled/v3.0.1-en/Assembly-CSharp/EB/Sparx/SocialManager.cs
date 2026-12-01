using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020008C4 RID: 2244
	public class SocialManager : SubSystem
	{
		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x0600431A RID: 17178 RVA: 0x0015FDAC File Offset: 0x0015DFAC
		public bool IsPlayerPortraitSet
		{
			get
			{
				return this._portraitInfoCache != null && this._portraitInfoCache.ContainsKey(base.Hub.LoginManager.LocalUserId.Value);
			}
		}

		// Token: 0x0600431B RID: 17179 RVA: 0x0015FDE8 File Offset: 0x0015DFE8
		public override void Initialize(Config config)
		{
			this._api = new SocialAPI(base.Hub.ApiEndPoint);
			this._portraitInfoCache = new Dictionary<long, string>();
			this._allowGenerateUniqueTimestampUntil = DateTime.Now;
			base.StartCoroutine(this.UniqueTimestampGenerator());
		}

		// Token: 0x0600431C RID: 17180 RVA: 0x0015FE30 File Offset: 0x0015E030
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
			string text = Dot.String("portraitId", base.Hub.LoginManager.LoginData, string.Empty);
			if (text != string.Empty)
			{
				this.SetPortrait(base.Hub.LoginManager.LocalUserId.Value, text, SocialManager.PortraitPriority.High);
			}
			Config config = Hub.Instance.Config;
			EndPointOptions options = new EndPointOptions
			{
				Key = config.ApiKey.Value
			};
			Hashtable hashtable = Dot.Object("social", base.Hub.LoginManager.LoginData, null);
			if (hashtable == null)
			{
				return;
			}
			string url = Dot.String("endpoint", hashtable, null);
			this._imageBaseUrl = Dot.String("imageBase", hashtable, null);
			this._socialEndPoint = EndPointFactory.Create(url, options);
			this._socialEndPoint.AddData(string.Empty, "stoken", Hub.Instance.ApiEndPoint.GetData(string.Empty, "stoken"));
			this._api.SetSocialEndpoint(this._socialEndPoint);
			this._allowPullFriendsPortraitInfoUntil = new SocialManager.DateTimeRef(DateTime.Now);
			this._allowPullAdHocPortraitInfoUntil = new SocialManager.DateTimeRef(DateTime.Now);
			this.UpdateUniqueTimestamp();
			Hashtable hashtable2 = Dot.Object("portraitInfo", base.Hub.LoginManager.LoginData, null);
			if (hashtable2 != null)
			{
				this.PopulatePortraitInfoCache(hashtable2, SocialManager.PortraitPriority.High);
			}
			else
			{
				this.GetFriendsPortraitInfo(null);
			}
			PushManager manager = Hub.Instance.GetManager<PushManager>();
			manager.OnDisconnected = (Action)Delegate.Combine(manager.OnDisconnected, new Action(this.OnPushDisconnected));
		}

		// Token: 0x0600431D RID: 17181 RVA: 0x0015FFD8 File Offset: 0x0015E1D8
		public override void Disconnect(bool isLogout)
		{
			base.State = SubSystemState.Disconnected;
			PushManager manager = Hub.Instance.GetManager<PushManager>();
			manager.OnDisconnected = (Action)Delegate.Remove(manager.OnDisconnected, new Action(this.OnPushDisconnected));
			if (this._socialEndPoint != null)
			{
				this._socialEndPoint.Dispose();
			}
			this._socialEndPoint = null;
			this._imageBaseUrl = null;
			this._portraitInfoCache.Clear();
		}

		// Token: 0x0600431E RID: 17182 RVA: 0x00160048 File Offset: 0x0015E248
		public void FindUidByName(string name, Action<eResponseCode, List<FriendInfoData>> callback)
		{
			this._api.FindUidByName(name, delegate(eResponseCode response, Hashtable result)
			{
				if (response != eResponseCode.Success)
				{
					callback(response, null);
					return;
				}
				ArrayList arrayList = Dot.Array("users", result, new ArrayList());
				List<FriendInfoData> list = new List<FriendInfoData>();
				foreach (object obj in arrayList)
				{
					Hashtable data = (Hashtable)obj;
					FriendInfoData item = new FriendInfoData(data);
					list.Add(item);
				}
				callback(response, list);
			});
		}

		// Token: 0x0600431F RID: 17183 RVA: 0x0016007C File Offset: 0x0015E27C
		private void GetAdHocPortraitInfo(List<Id> uidList, Action<eResponseCode> callback)
		{
			base.StartCoroutine(this.PortraitInfoRequester(this._allowPullAdHocPortraitInfoUntil, delegate(Action done)
			{
				this._api.GetAdHocPortraitInfo(uidList, delegate(eResponseCode response, Hashtable result)
				{
					this._allowPullAdHocPortraitInfoUntil.Value = this._allowPullAdHocPortraitInfoUntil.Value.AddSeconds(3.0);
					done();
					if (response != eResponseCode.Success)
					{
						if (callback != null)
						{
							callback(response);
						}
						return;
					}
					this.PopulatePortraitInfoCache(result, SocialManager.PortraitPriority.Low);
					if (callback != null)
					{
						callback(response);
					}
				});
			}));
		}

		// Token: 0x06004320 RID: 17184 RVA: 0x001600C4 File Offset: 0x0015E2C4
		private void GetFriendsPortraitInfo(Action<eResponseCode> callback)
		{
			base.StartCoroutine(this.PortraitInfoRequester(this._allowPullFriendsPortraitInfoUntil, delegate(Action done)
			{
				this._api.GetFriendsPortraitInfo(delegate(eResponseCode response, Hashtable result)
				{
					this._allowPullFriendsPortraitInfoUntil.Value = this._allowPullFriendsPortraitInfoUntil.Value.AddSeconds(10.0);
					done();
					if (response != eResponseCode.Success)
					{
						if (callback != null)
						{
							callback(response);
						}
						return;
					}
					this.PopulatePortraitInfoCache(result, SocialManager.PortraitPriority.High);
					if (callback != null)
					{
						callback(response);
					}
				});
			}));
		}

		// Token: 0x06004321 RID: 17185 RVA: 0x00160104 File Offset: 0x0015E304
		public void GetPlayerCurrentCharacter(Id uid, Action<eResponseCode, CharacterRecord> callback)
		{
			this._api.GetPlayerCurrentCharacter(uid.Value, delegate(eResponseCode response, Hashtable result)
			{
				CharacterRecord obj = null;
				if (response == eResponseCode.Success)
				{
					CharacterData data = new CharacterData(Dot.Object("character", result, null));
					obj = new CharacterRecord(data);
				}
				callback(response, obj);
			});
		}

		// Token: 0x06004322 RID: 17186 RVA: 0x0016013C File Offset: 0x0015E33C
		public string GetPlayerImageUrl(Id uid)
		{
			if (this._socialEndPoint == null)
			{
				return null;
			}
			string result;
			try
			{
				result = string.Concat(new string[]
				{
					this._imageBaseUrl,
					uid.ToString(),
					"/",
					this._portraitInfoCache[uid.Value],
					".png"
				});
			}
			catch (KeyNotFoundException)
			{
				result = string.Concat(new string[]
				{
					this._imageBaseUrl,
					uid.ToString(),
					".png?t=",
					this._uniqueTimestamp,
					".png"
				});
			}
			return result;
		}

		// Token: 0x06004323 RID: 17187 RVA: 0x00160204 File Offset: 0x0015E404
		private void PopulatePortraitInfoCache(Hashtable data, SocialManager.PortraitPriority priority)
		{
			ArrayList arrayList = Dot.Array("portraitInfo", data, new ArrayList());
			foreach (object obj in arrayList)
			{
				Hashtable obj2 = (Hashtable)obj;
				this.SetPortrait(Dot.Long("u", obj2, -1L), Dot.String("p", obj2, null), priority);
			}
		}

		// Token: 0x06004324 RID: 17188 RVA: 0x00160298 File Offset: 0x0015E498
		private IEnumerator PortraitInfoRequester(SocialManager.DateTimeRef waitUntil, Action<Action> callback)
		{
			if (this._isPullingPortraitInfo)
			{
				yield return 1;
			}
			while (DateTime.Now < waitUntil.Value)
			{
				yield return WaitFor.Get(1f);
			}
			this._isPullingPortraitInfo = true;
			callback(delegate
			{
				this._isPullingPortraitInfo = false;
			});
			yield break;
		}

		// Token: 0x06004325 RID: 17189 RVA: 0x001602D0 File Offset: 0x0015E4D0
		public void SetPortrait(long uid, string portraitId, SocialManager.PortraitPriority priority)
		{
			if (uid < 0L)
			{
				return;
			}
			if (portraitId == null)
			{
				return;
			}
			this._portraitInfoCache[uid] = portraitId;
		}

		// Token: 0x06004326 RID: 17190 RVA: 0x001602F0 File Offset: 0x0015E4F0
		private IEnumerator UniqueTimestampGenerator()
		{
			int checkCoolDown = Math.Min(3600, 300);
			for (;;)
			{
				while (base.State != SubSystemState.Connected)
				{
					yield return WaitFor.Get(60f);
				}
				if (DateTime.Now >= this._allowGenerateUniqueTimestampUntil)
				{
					this.UpdateUniqueTimestamp();
					this._allowGenerateUniqueTimestampUntil = this._allowGenerateUniqueTimestampUntil.AddSeconds(3600.0);
				}
				yield return WaitFor.Get((float)checkCoolDown);
			}
			yield break;
		}

		// Token: 0x06004327 RID: 17191 RVA: 0x0016030C File Offset: 0x0015E50C
		private void UpdateUniqueTimestamp()
		{
			this._uniqueTimestamp = DateTime.UtcNow.ToString("%yyyy%MM%dd%HH");
		}

		// Token: 0x06004328 RID: 17192 RVA: 0x00160334 File Offset: 0x0015E534
		public void UploadPortrait(int characterId, string portraitInBase64, Action<eResponseCode> callback)
		{
			if (this._socialEndPoint == null || characterId < 0)
			{
				if (callback != null)
				{
					callback(eResponseCode.Unknown);
				}
				return;
			}
			this._api.UploadPortrait(characterId, portraitInBase64, delegate(eResponseCode response, Hashtable result)
			{
				if (response == eResponseCode.Success)
				{
					this.SetPortrait(this.Hub.LoginManager.LocalUserId.Value, Dot.String("portraitId", result, null), SocialManager.PortraitPriority.High);
				}
				if (callback != null)
				{
					callback(response);
				}
			});
		}

		// Token: 0x06004329 RID: 17193 RVA: 0x00160398 File Offset: 0x0015E598
		private void OnPushConnected()
		{
			this.GetFriendsPortraitInfo(null);
		}

		// Token: 0x0600432A RID: 17194 RVA: 0x001603A4 File Offset: 0x0015E5A4
		private void OnPushDisconnected()
		{
			PushManager manager = Hub.Instance.GetManager<PushManager>();
			manager.OnConnected = (Action)Delegate.Remove(manager.OnConnected, new Action(this.OnPushConnected));
			PushManager manager2 = Hub.Instance.GetManager<PushManager>();
			manager2.OnConnected = (Action)Delegate.Combine(manager2.OnConnected, new Action(this.OnPushConnected));
		}

		// Token: 0x0400497D RID: 18813
		public const int kAdHocPortraitInfoPullCooldownInSecond = 3;

		// Token: 0x0400497E RID: 18814
		public const int kFriendsPortraitInfoPullCooldownInSecond = 10;

		// Token: 0x0400497F RID: 18815
		public const int kUniqueTimestampGeneratingCooldownInSecond = 3600;

		// Token: 0x04004980 RID: 18816
		private SocialAPI _api;

		// Token: 0x04004981 RID: 18817
		private EndPoint _socialEndPoint;

		// Token: 0x04004982 RID: 18818
		private string _imageBaseUrl;

		// Token: 0x04004983 RID: 18819
		private bool _isPullingPortraitInfo;

		// Token: 0x04004984 RID: 18820
		private Dictionary<long, string> _portraitInfoCache;

		// Token: 0x04004985 RID: 18821
		private SocialManager.DateTimeRef _allowPullFriendsPortraitInfoUntil;

		// Token: 0x04004986 RID: 18822
		private SocialManager.DateTimeRef _allowPullAdHocPortraitInfoUntil;

		// Token: 0x04004987 RID: 18823
		private DateTime _allowGenerateUniqueTimestampUntil;

		// Token: 0x04004988 RID: 18824
		private string _uniqueTimestamp;

		// Token: 0x020008C5 RID: 2245
		public enum PortraitPriority
		{
			// Token: 0x0400498A RID: 18826
			High,
			// Token: 0x0400498B RID: 18827
			Mid,
			// Token: 0x0400498C RID: 18828
			Low
		}

		// Token: 0x020008C6 RID: 2246
		private class DateTimeRef
		{
			// Token: 0x0600432B RID: 17195 RVA: 0x00160408 File Offset: 0x0015E608
			public DateTimeRef(DateTime value)
			{
				this.Value = value;
			}

			// Token: 0x17000AB1 RID: 2737
			// (get) Token: 0x0600432C RID: 17196 RVA: 0x00160418 File Offset: 0x0015E618
			// (set) Token: 0x0600432D RID: 17197 RVA: 0x00160420 File Offset: 0x0015E620
			public DateTime Value { get; set; }
		}
	}
}
