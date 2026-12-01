using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace EB.Sparx
{
	// Token: 0x020005D0 RID: 1488
	public class UserProfileManager : SubSystem, Updatable
	{
		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x0600291F RID: 10527 RVA: 0x000A7544 File Offset: 0x000A5744
		// (set) Token: 0x06002920 RID: 10528 RVA: 0x000A754C File Offset: 0x000A574C
		public List<UserProfile> searchResults { get; private set; }

		// Token: 0x06002921 RID: 10529 RVA: 0x000A7558 File Offset: 0x000A5758
		public void GetProfile(Id uid, bool forceRefresh, Action<string, UserProfile> cb)
		{
			UserProfile cachedProfile = this.GetCachedProfile(uid);
			if (!forceRefresh && cachedProfile != null && !cachedProfile.IsStale() && !cachedProfile.IsAbbrivated())
			{
				cb(string.Empty, cachedProfile);
			}
			else
			{
				this._api.GetProfile(uid.Value, delegate(string err, Hashtable data)
				{
					if (!string.IsNullOrEmpty(err))
					{
						cb(err, null);
					}
					else
					{
						UserProfile userProfile = new UserProfile(data, false);
						if (!userProfile.IsValid())
						{
							cb("notFound", null);
							return;
						}
						this.AddCached(userProfile);
						this.SaveCachedProfiles();
						cb(string.Empty, userProfile);
					}
				});
			}
		}

		// Token: 0x06002922 RID: 10530 RVA: 0x000A75D8 File Offset: 0x000A57D8
		public void GetProfilesBulk(List<Id> uids, bool forceRefresh, Action<string, Dictionary<long, UserProfile>> cb)
		{
			Dictionary<long, UserProfile> bulkProfiles = new Dictionary<long, UserProfile>();
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < uids.Count; i++)
			{
				UserProfile cachedProfile = this.GetCachedProfile(uids[i]);
				if (forceRefresh || cachedProfile == null || cachedProfile.IsAbbrivatedStale())
				{
					arrayList.Add(uids[i]);
				}
				else
				{
					bulkProfiles[cachedProfile.uid.Value] = cachedProfile;
				}
			}
			if (arrayList.Count == 0)
			{
				cb(string.Empty, bulkProfiles);
			}
			else
			{
				this._api.GetProfilesBulk(arrayList, delegate(string err, Hashtable data)
				{
					if (!string.IsNullOrEmpty(err))
					{
						cb(err, null);
					}
					else
					{
						ArrayList arrayList2 = Dot.Array("users", data, new ArrayList());
						for (int j = 0; j < arrayList2.Count; j++)
						{
							UserProfile userProfile = new UserProfile(arrayList2[j] as Hashtable, true);
							if (userProfile.IsValid())
							{
								bulkProfiles[userProfile.uid.Value] = userProfile;
							}
							this.AddCached(userProfile);
						}
						this.SaveCachedProfiles();
						cb(null, bulkProfiles);
					}
				});
			}
		}

		// Token: 0x06002923 RID: 10531 RVA: 0x000A76B0 File Offset: 0x000A58B0
		public UserProfile GetCachedProfile(Id uid)
		{
			if (this.cachedProfiles != null && uid != null && this.cachedProfiles.ContainsKey(uid.Value))
			{
				UserProfile userProfile = this.cachedProfiles[uid.Value];
				userProfile.UpdateProfile();
				return userProfile;
			}
			return null;
		}

		// Token: 0x06002924 RID: 10532 RVA: 0x000A7708 File Offset: 0x000A5908
		public void FindProfiles(string name, int maxResults, Action<string, List<UserProfile>> cb)
		{
			this._api.FindProfiles(name, maxResults, delegate(string err, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(err, null);
				}
				else
				{
					this.searchResults.Clear();
					ArrayList arrayList = Dot.Array("users", data, new ArrayList());
					for (int i = 0; i < arrayList.Count; i++)
					{
						UserProfile userProfile = new UserProfile(arrayList[i] as Hashtable, true);
						this.searchResults.Add(userProfile);
						this.AddCached(userProfile);
					}
					this.SaveCachedProfiles();
					cb(null, this.searchResults);
				}
			});
		}

		// Token: 0x06002925 RID: 10533 RVA: 0x000A7744 File Offset: 0x000A5944
		private void AddCached(UserProfile profile)
		{
			if (this.cachedProfiles.Count > UserProfileManager.cached_max)
			{
				List<KeyValuePair<long, UserProfile>> list = this.cachedProfiles.ToList<KeyValuePair<long, UserProfile>>();
				list.Sort((KeyValuePair<long, UserProfile> firstPair, KeyValuePair<long, UserProfile> nextPair) => firstPair.Value.CompareTo(nextPair.Value));
				for (int i = 0; i < list.Count; i++)
				{
					if (!list[i].Value.IsLocal())
					{
						long key = list[i].Key;
						this.cachedProfiles.Remove(key);
						break;
					}
				}
			}
			if (profile.IsValid())
			{
				this.cachedProfiles[profile.uid.Value] = profile;
			}
		}

		// Token: 0x06002926 RID: 10534 RVA: 0x000A7810 File Offset: 0x000A5A10
		private void SaveCachedProfiles()
		{
			if (this.cachedProfiles.Count > 0)
			{
				Hashtable hashtable = new Hashtable();
				foreach (KeyValuePair<long, UserProfile> keyValuePair in this.cachedProfiles)
				{
					UserProfile value = keyValuePair.Value;
					if (!value.IsAbbrivatedStale())
					{
						value.gameData["_createTime"] = value._createTime;
						value.gameData["_abbrivated"] = value._abbrivated;
						hashtable[value.uid.ToString()] = value.gameData;
					}
				}
				base.SaveCache(hashtable);
			}
		}

		// Token: 0x06002927 RID: 10535 RVA: 0x000A78F4 File Offset: 0x000A5AF4
		private void LoadCachedProfiles()
		{
			Hashtable hashtable = base.LoadCache() as Hashtable;
			if (hashtable != null)
			{
				foreach (object obj in hashtable)
				{
					Hashtable hashtable2 = ((DictionaryEntry)obj).Value as Hashtable;
					if (hashtable2 != null)
					{
						UserProfile userProfile = new UserProfile(hashtable2, false);
						if (userProfile.IsValid())
						{
							this.AddCached(userProfile);
						}
					}
				}
			}
		}

		// Token: 0x06002928 RID: 10536 RVA: 0x000A799C File Offset: 0x000A5B9C
		private bool DependenciesReady()
		{
			bool result = true;
			StatsManager statsManager = Hub.Instance.StatsManager;
			if (statsManager == null || statsManager.State != SubSystemState.Connected)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06002929 RID: 10537 RVA: 0x000A79CC File Offset: 0x000A5BCC
		public override void Initialize(Config config)
		{
			this._api = new UserProfileAPI(base.Hub.ApiEndPoint);
			this.cachedProfiles = new Dictionary<long, UserProfile>();
			this.searchResults = new List<UserProfile>();
		}

		// Token: 0x0600292A RID: 10538 RVA: 0x000A7A08 File Offset: 0x000A5C08
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("userprofile", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				UserProfileManager.cached_max = Dot.Integer("cached_max", hashtable, UserProfileManager.cached_max);
				UserProfileManager.name_min_search_len = Dot.Integer("name_min_search_len", hashtable, UserProfileManager.name_min_search_len);
				UserProfileManager.profile_stale_time = Dot.Integer("profile_stale_time", hashtable, UserProfileManager.profile_stale_time);
				UserProfileManager.abbrivated_profile_stale_time = Dot.Integer("abbrivated_profile_stale_time", hashtable, UserProfileManager.abbrivated_profile_stale_time);
			}
			base.State = SubSystemState.Connected;
		}

		// Token: 0x0600292B RID: 10539 RVA: 0x000A7A94 File Offset: 0x000A5C94
		public void Update()
		{
			if (!this.cacheLoaded && base.State == SubSystemState.Connected && this.DependenciesReady())
			{
				this.cacheLoaded = true;
				this.LoadCachedProfiles();
			}
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x0600292C RID: 10540 RVA: 0x000A7AC8 File Offset: 0x000A5CC8
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600292D RID: 10541 RVA: 0x000A7ACC File Offset: 0x000A5CCC
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x04001928 RID: 6440
		private UserProfileAPI _api;

		// Token: 0x04001929 RID: 6441
		private Dictionary<long, UserProfile> cachedProfiles;

		// Token: 0x0400192A RID: 6442
		private bool cacheLoaded;

		// Token: 0x0400192B RID: 6443
		public static int cached_max = 100;

		// Token: 0x0400192C RID: 6444
		public static int profile_stale_time = 300;

		// Token: 0x0400192D RID: 6445
		public static int abbrivated_profile_stale_time = 172800;

		// Token: 0x0400192E RID: 6446
		public static int name_min_search_len = 4;
	}
}
