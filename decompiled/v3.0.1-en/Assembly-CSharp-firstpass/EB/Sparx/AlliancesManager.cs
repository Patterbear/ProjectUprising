using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004FB RID: 1275
	public class AlliancesManager : SubSystem, Updatable
	{
		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06002111 RID: 8465 RVA: 0x00085EC4 File Offset: 0x000840C4
		public AlliancesDB DB
		{
			get
			{
				return this._db;
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06002112 RID: 8466 RVA: 0x00085ECC File Offset: 0x000840CC
		public bool RefreshOnScreenEnter
		{
			get
			{
				return this.LastRefresh < 0 || Time.Now > this.LastRefresh + this._db.AllianceMinRefreshInterval;
			}
		}

		// Token: 0x06002113 RID: 8467 RVA: 0x00085EFC File Offset: 0x000840FC
		public void CreateAlliance(AllianceCreateData createData, Action<string, AlliancesDB> cb)
		{
			if (this._config.gamestore_create_join_cost)
			{
				cb("missingPricing", this._db);
				return;
			}
			this.CreateAllianceWithPricing(createData, null, cb);
		}

		// Token: 0x06002114 RID: 8468 RVA: 0x00085F34 File Offset: 0x00084134
		public void CreateAllianceWithPricing(AllianceCreateData createData, GameStorePricing pricing, Action<string, AlliancesDB> cb)
		{
			this._api.CreateAlliance(createData, pricing, delegate(string err, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(err, this._db);
				}
				else
				{
					Id oldAllianceId = (this._db.currentAlliance == null) ? Id.Null : this._db.currentAlliance.aid;
					this.OnAllianceData(oldAllianceId, data);
					cb(null, this._db);
				}
			});
		}

		// Token: 0x06002115 RID: 8469 RVA: 0x00085F70 File Offset: 0x00084170
		public void JoinAlliance(Id aid, Action<string, AlliancesDB> cb)
		{
			this._api.JoinAlliance(aid.Value, false, delegate(string err, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(err, this._db);
				}
				else
				{
					Id oldAllianceId = (this._db.currentAlliance == null) ? Id.Null : this._db.currentAlliance.aid;
					this.OnAllianceData(oldAllianceId, data);
					cb(null, this._db);
				}
			});
		}

		// Token: 0x06002116 RID: 8470 RVA: 0x00085FB0 File Offset: 0x000841B0
		public void SwitchAlliance(Id aid, Action<string, AlliancesDB> cb)
		{
			this._api.JoinAlliance(aid.Value, true, delegate(string err, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(err, this._db);
				}
				else
				{
					Id oldAllianceId = (this._db.currentAlliance == null) ? Id.Null : this._db.currentAlliance.aid;
					this.OnAllianceData(oldAllianceId, data);
					cb(null, this._db);
				}
			});
		}

		// Token: 0x06002117 RID: 8471 RVA: 0x00085FF0 File Offset: 0x000841F0
		public void LeaveAlliance(Action<string, AlliancesDB> cb)
		{
			long aid = (this._db.currentAlliance == null) ? 0L : this._db.currentAlliance.aid.Value;
			this._api.LeaveAlliance(aid, delegate(string err, Hashtable data)
			{
				this._db.ClearAlliance();
				Hub.Instance.PushManager.UpdateToken();
				Hub.Instance.ChatManager.Reconnect();
				this.UpdateUserProfile(Hub.Instance.LoginManager.LocalUserId, true);
				if (!string.IsNullOrEmpty(err))
				{
					cb(err, this._db);
				}
				else
				{
					cb(null, this._db);
				}
			});
		}

		// Token: 0x06002118 RID: 8472 RVA: 0x00086058 File Offset: 0x00084258
		public void UpdateAlliance(AllianceCreateData createData, Action<string, AlliancesDB> cb)
		{
			long aid = (this._db.currentAlliance == null) ? 0L : this._db.currentAlliance.aid.Value;
			this._api.UpdateAlliance(aid, createData, delegate(string err, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					this.Refresh(delegate(string refreshErr, AlliancesDB db)
					{
						cb(err, this._db);
					});
				}
				else
				{
					Hashtable hashtable = Dot.Object("alliance", data, null);
					if (hashtable != null)
					{
						this._db.SetCurrentAlliance(hashtable, true);
					}
					cb(null, this._db);
				}
			});
		}

		// Token: 0x06002119 RID: 8473 RVA: 0x000860C0 File Offset: 0x000842C0
		public void GetAllianceDetails(Id aid, Action<string, AlliancesDB> cb)
		{
			if (this._db.currentAlliance != null && this._db.currentAlliance.aid == aid)
			{
				cb(null, this._db);
				return;
			}
			this._api.GetAllianceDetails(aid.Value, delegate(string err, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(err, this._db);
				}
				else
				{
					Hashtable hashtable = Dot.Object("alliance", data, null);
					if (hashtable != null)
					{
						ArrayList members = Dot.Array("members", data, null);
						this._db.SetAlliance(hashtable, members);
						this._db.ApplyRanks();
					}
					cb(null, this._db);
				}
			});
		}

		// Token: 0x0600211A RID: 8474 RVA: 0x0008613C File Offset: 0x0008433C
		public void FindAlliances(string name, string tag, string pubType, bool exactMatch, int maxResults, Action<string, AlliancesDB> cb)
		{
			this.FindAlliances(new AllianceSearchData
			{
				name = name,
				tag = tag,
				pubType = pubType,
				exactMatch = exactMatch,
				maxResults = maxResults
			}, cb);
		}

		// Token: 0x0600211B RID: 8475 RVA: 0x00086180 File Offset: 0x00084380
		public void FindAlliances(AllianceSearchData searchData, Action<string, AlliancesDB> cb)
		{
			this._api.FindAlliances(searchData, delegate(string err, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(err, this._db);
				}
				else
				{
					this._db.searchResults.Clear();
					ArrayList arrayList = Dot.Array("alliances", data, Dot.EmptyArray);
					for (int i = 0; i < arrayList.Count; i++)
					{
						this._db.searchResults.Add(new Alliance(arrayList[i] as Hashtable));
					}
					this._db.ApplyRanks();
					cb(null, this._db);
				}
			});
		}

		// Token: 0x0600211C RID: 8476 RVA: 0x000861BC File Offset: 0x000843BC
		public void FindRecommendedAlliances(Action<string, AlliancesDB> cb)
		{
			int num = this._db.recommendedExpiry - Time.Now;
			if (num > 0)
			{
				cb(null, this._db);
				return;
			}
			this._api.FindRecommendedAlliances(delegate(string err, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(err, this._db);
				}
				else
				{
					this._db.recommendedResults.Clear();
					int recommendedExpiry = Dot.Integer("expiry", data, 0);
					this._db.SetRecommendedExpiry(recommendedExpiry);
					ArrayList arrayList = Dot.Array("alliances", data, Dot.EmptyArray);
					for (int i = 0; i < arrayList.Count; i++)
					{
						this._db.recommendedResults.Add(new Alliance(arrayList[i] as Hashtable));
					}
					this._db.ApplyRanks();
					cb(null, this._db);
				}
			});
		}

		// Token: 0x0600211D RID: 8477 RVA: 0x00086220 File Offset: 0x00084420
		public void KickMember(Id uid, Action<string, string, AlliancesDB> cb)
		{
			long aid = (this._db.currentAlliance == null) ? 0L : this._db.currentAlliance.aid.Value;
			this._api.KickMember(aid, uid.Value, delegate(string err, string localizedError, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					this.Refresh(delegate(string refreshErr, AlliancesDB db)
					{
						cb(err, localizedError, this._db);
					});
				}
				else
				{
					if (this._db.currentAlliance != null)
					{
						this._db.currentAlliance.RemoveMember(uid);
					}
					cb(null, null, this._db);
				}
			});
		}

		// Token: 0x0600211E RID: 8478 RVA: 0x00086298 File Offset: 0x00084498
		public void PromoteMember(Id uid, string rank, Action<string, string, AlliancesDB> cb)
		{
			long aid = (this._db.currentAlliance == null) ? 0L : this._db.currentAlliance.aid.Value;
			this._api.PromoteMember(aid, uid.Value, rank, delegate(string err, string localizedError, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					this.Refresh(delegate(string refreshErr, AlliancesDB db)
					{
						cb(err, localizedError, this._db);
					});
				}
				else
				{
					if (this._db.currentAlliance != null)
					{
						this._db.currentAlliance.UpdateMember(uid, data);
						this._db.ApplyRanks();
					}
					cb(null, null, this._db);
				}
			});
		}

		// Token: 0x0600211F RID: 8479 RVA: 0x00086314 File Offset: 0x00084514
		public void DemoteMember(Id uid, string rank, Action<string, string, AlliancesDB> cb)
		{
			long aid = (this._db.currentAlliance == null) ? 0L : this._db.currentAlliance.aid.Value;
			this._api.DemoteMember(aid, uid.Value, rank, delegate(string err, string localizedError, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					this.Refresh(delegate(string refreshErr, AlliancesDB db)
					{
						cb(err, localizedError, this._db);
					});
				}
				else
				{
					if (this._db.currentAlliance != null)
					{
						this._db.currentAlliance.UpdateMember(uid, data);
						this._db.ApplyRanks();
					}
					cb(null, null, this._db);
				}
			});
		}

		// Token: 0x06002120 RID: 8480 RVA: 0x00086390 File Offset: 0x00084590
		public void AssignOwner(Id uid, Action<string, string, AlliancesDB> cb)
		{
			long aid = (this._db.currentAlliance == null) ? 0L : this._db.currentAlliance.aid.Value;
			this._api.AssignOwner(aid, uid.Value, delegate(string err, string localizedError, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					this.Refresh(delegate(string refreshErr, AlliancesDB db)
					{
						cb(err, localizedError, this._db);
					});
				}
				else
				{
					if (this._db.currentAlliance != null)
					{
						Hashtable hashtable = Dot.Object("updatedTarget", data, null);
						if (hashtable != null)
						{
							this._db.currentAlliance.UpdateMember(uid, hashtable);
						}
						Hashtable hashtable2 = Dot.Object("updatedUser", data, null);
						if (hashtable2 != null)
						{
							this._db.currentAlliance.UpdateMember(Hub.Instance.LoginManager.LocalUserId, hashtable2);
						}
						this._db.ApplyRanks();
					}
					cb(null, null, this._db);
				}
			});
		}

		// Token: 0x06002121 RID: 8481 RVA: 0x00086408 File Offset: 0x00084608
		public void InviteJoinAlliance(Id uid, Action<string, string, AlliancesDB> cb)
		{
			long aid = (this._db.currentAlliance == null) ? 0L : this._db.currentAlliance.aid.Value;
			this._api.InviteJoinAlliance(aid, uid.Value, delegate(string err, string localizedError, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					this.Refresh(delegate(string refreshErr, AlliancesDB db)
					{
						cb(err, localizedError, this._db);
					});
				}
				else
				{
					cb(null, null, this._db);
				}
			});
		}

		// Token: 0x06002122 RID: 8482 RVA: 0x00086474 File Offset: 0x00084674
		public void RequestJoinAlliance(Id aid, Action<string, string, AlliancesDB> cb)
		{
			this._api.RequestJoinAlliance(aid.Value, delegate(string err, string localizedError, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(err, localizedError, this._db);
				}
				else
				{
					cb(null, null, this._db);
				}
			});
		}

		// Token: 0x06002123 RID: 8483 RVA: 0x000864B4 File Offset: 0x000846B4
		public void RequestMembers(string category, Hashtable requestData, Action<string, string, AlliancesDB> cb)
		{
			long aid = (this._db.currentAlliance == null) ? 0L : this._db.currentAlliance.aid.Value;
			this._api.RequestMembers(aid, category, requestData, delegate(string err, string localizedError, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					this.Refresh(delegate(string refreshErr, AlliancesDB db)
					{
						cb(err, localizedError, this._db);
					});
				}
				else
				{
					cb(null, null, this._db);
				}
			});
		}

		// Token: 0x06002124 RID: 8484 RVA: 0x0008651C File Offset: 0x0008471C
		public void Refresh(Action<string, AlliancesDB> cb)
		{
			Id oldAllianceId = (this._db.currentAlliance == null) ? Id.Null : this._db.currentAlliance.aid;
			this._api.Refresh(delegate(string err, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(err, this._db);
				}
				else
				{
					this.LastRefresh = Time.Now;
					this._db.ClearAlliance();
					this.OnAllianceData(oldAllianceId, data);
					cb(null, this._db);
				}
			});
		}

		// Token: 0x06002125 RID: 8485 RVA: 0x00086584 File Offset: 0x00084784
		public static void PrintHashTable(string title, Hashtable data)
		{
			Debug.Log(string.Concat(new object[]
			{
				"******[AlliancesStatus] ",
				title,
				" data.Count=",
				data.Count
			}), new object[0]);
			foreach (object obj in data)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				Debug.Log("      Entry: " + dictionaryEntry.Key.ToString() + " : " + dictionaryEntry.Value.ToString(), new object[0]);
			}
		}

		// Token: 0x06002126 RID: 8486 RVA: 0x00086654 File Offset: 0x00084854
		private void OnResourcesUpdate(object update)
		{
			ResourcesManager.UpdateResource(this._db.currentAlliance.resourcesStatus, update);
		}

		// Token: 0x06002127 RID: 8487 RVA: 0x0008666C File Offset: 0x0008486C
		public override void Initialize(Config config)
		{
			this._api = new AlliancesAPI(base.Hub.ApiEndPoint);
			this._config = config.AlliancesConfig;
			base.Hub.URLManager.Register("/alliances/:aid", delegate(URLRequest req)
			{
				long @long = req.GetLong("aid", 0L);
				if (this._config.JumpToAlliance != null && @long > 0L)
				{
					this._config.JumpToAlliance(@long);
				}
				else
				{
					this._config.JumpToAllianceNav();
				}
			}, null);
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06002128 RID: 8488 RVA: 0x000866C0 File Offset: 0x000848C0
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002129 RID: 8489 RVA: 0x000866C4 File Offset: 0x000848C4
		public override void Connect()
		{
			this._db.ClearAlliance();
			Hashtable hashtable = Dot.Object("alliance", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this._db.SetCurrentAlliance(hashtable, false);
				Hashtable hashtable2 = Dot.Object("config", hashtable, null);
				Hashtable setData = Dot.Object("set", hashtable, null);
				if (hashtable2 != null)
				{
					this._db.SetConfig(hashtable2, setData);
					this._db.ApplyRanks();
				}
			}
			base.State = SubSystemState.Connected;
		}

		// Token: 0x0600212A RID: 8490 RVA: 0x0008674C File Offset: 0x0008494C
		private void OnAllianceData(Id oldAllianceId, Hashtable data)
		{
			Hashtable hashtable = Dot.Object("alliance", data, null);
			if (hashtable != null)
			{
				this._db.SetCurrentAlliance(hashtable, false);
			}
			ArrayList arrayList = Dot.Array("members", data, null);
			if (arrayList != null && this._db.currentAlliance != null)
			{
				this._db.currentAlliance.AddMembers(arrayList);
			}
			this._db.AllianceMinRefreshInterval = Dot.Integer("amri", data, this._db.AllianceMinRefreshInterval);
			this._db.ApplyRanks();
			Id b = (this._db.currentAlliance == null) ? Id.Null : this._db.currentAlliance.aid;
			if (oldAllianceId != b)
			{
				Hub.Instance.PushManager.UpdateToken();
				Hub.Instance.ChatManager.Reconnect();
			}
			this.UpdateUserProfiles();
		}

		// Token: 0x0600212B RID: 8491 RVA: 0x00086834 File Offset: 0x00084A34
		public void Update()
		{
		}

		// Token: 0x0600212C RID: 8492 RVA: 0x00086838 File Offset: 0x00084A38
		public override void Disconnect(bool isLogout)
		{
			this._db.ClearAlliance();
			this._db.AllianceMinRefreshInterval = -1;
		}

		// Token: 0x0600212D RID: 8493 RVA: 0x00086854 File Offset: 0x00084A54
		private void UpdateUserProfile(Id uid, bool remove = false)
		{
			UserProfile cachedProfile = Hub.Instance.UserProfileManager.GetCachedProfile(uid);
			if (cachedProfile != null)
			{
				if (remove)
				{
					cachedProfile.UpdateAllianceData(new Id(null), string.Empty, null);
				}
				else
				{
					cachedProfile.UpdateAllianceData(this._db.currentAlliance.aid, this._db.currentAlliance.tag, this._db.currentAlliance);
				}
			}
		}

		// Token: 0x0600212E RID: 8494 RVA: 0x000868C8 File Offset: 0x00084AC8
		private void UpdateUserProfiles()
		{
			if (this._db.currentAlliance != null)
			{
				for (int i = 0; i < this._db.currentAlliance.members.Count; i++)
				{
					this.UpdateUserProfile(this._db.currentAlliance.members[i].uid, false);
				}
			}
		}

		// Token: 0x0600212F RID: 8495 RVA: 0x00086930 File Offset: 0x00084B30
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			switch (text)
			{
			case "update":
			{
				Hashtable obj = payload as Hashtable;
				Hashtable hashtable = Dot.Object("alliance", obj, null);
				if (hashtable != null)
				{
					this._db.SetCurrentAlliance(hashtable, true);
				}
				if (this.OnLocalUserAllianceUpdated != null)
				{
					this.OnLocalUserAllianceUpdated(this._db.currentAlliance);
				}
				break;
			}
			case "local-join":
			{
				Hashtable obj = payload as Hashtable;
				Hashtable hashtable2 = Dot.Object("alliance", obj, null);
				ArrayList arrayList = Dot.Array("members", obj, null);
				if (hashtable2 != null)
				{
					this._db.SetCurrentAlliance(hashtable2, false);
				}
				if (arrayList != null && this._db.currentAlliance != null)
				{
					this._db.currentAlliance.AddMembers(arrayList);
				}
				this._db.ApplyRanks();
				Hub.Instance.PushManager.UpdateToken();
				Hub.Instance.ChatManager.Reconnect();
				this.UpdateUserProfiles();
				if (this.OnLocalUserJoined != null)
				{
					this.OnLocalUserJoined(this._db.currentAlliance);
				}
				break;
			}
			case "join":
			{
				Hashtable obj = payload as Hashtable;
				Hashtable hashtable3 = Dot.Object("member", obj, null);
				if (hashtable3 != null && this._db.currentAlliance != null)
				{
					AllianceMember allianceMember = this._db.currentAlliance.AddMember(hashtable3);
					this._db.ApplyRanks();
					this.UpdateUserProfile(allianceMember.uid, false);
					if (this.OnMemberJoined != null)
					{
						this.OnMemberJoined(allianceMember, this._db.currentAlliance);
					}
				}
				break;
			}
			case "leave":
			{
				Hashtable obj = payload as Hashtable;
				Hashtable hashtable4 = Dot.Object("member", obj, null);
				if (hashtable4 != null && this._db.currentAlliance != null)
				{
					Id b = new Id(Dot.Find("aid", hashtable4));
					if (!(this._db.currentAlliance.aid != b))
					{
						AllianceMember allianceMember2 = new AllianceMember(hashtable4);
						if (!allianceMember2.IsLocal())
						{
							AllianceMember member = this._db.currentAlliance.RemoveMember(allianceMember2.uid);
							if (this.OnMemberLeft != null)
							{
								this.OnMemberLeft(member, this._db.currentAlliance);
							}
						}
						else
						{
							Alliance currentAlliance = this._db.currentAlliance;
							this._db.ClearAlliance();
							if (this.OnLocalUserLeft != null)
							{
								this.OnLocalUserLeft(currentAlliance);
							}
						}
						this.UpdateUserProfile(allianceMember2.uid, true);
					}
				}
				break;
			}
			case "kick":
			{
				Hashtable obj = payload as Hashtable;
				Hashtable hashtable5 = Dot.Object("member", obj, null);
				if (hashtable5 != null && this._db.currentAlliance != null)
				{
					AllianceMember allianceMember3 = new AllianceMember(hashtable5);
					AllianceMember localMember = this._db.currentAlliance.GetLocalMember();
					this.UpdateUserProfile(allianceMember3.uid, true);
					if (localMember != null && localMember.uid == allianceMember3.uid)
					{
						if (this.OnLocalUserKicked != null)
						{
							this.OnLocalUserKicked(this._db.currentAlliance);
						}
						this._db.ClearAlliance();
						Hub.Instance.PushManager.UpdateToken();
					}
					else
					{
						AllianceMember member2 = this._db.currentAlliance.RemoveMember(allianceMember3.uid);
						if (this.OnMemberKicked != null)
						{
							this.OnMemberKicked(member2, this._db.currentAlliance);
						}
					}
				}
				break;
			}
			case "promote":
			{
				Hashtable obj = payload as Hashtable;
				Hashtable hashtable6 = Dot.Object("member", obj, null);
				if (hashtable6 != null && this._db.currentAlliance != null)
				{
					AllianceMember allianceMember4 = new AllianceMember(hashtable6);
					AllianceMember allianceMember5 = this._db.currentAlliance.UpdateMember(allianceMember4.uid, hashtable6);
					this._db.ApplyRanks();
					if (allianceMember5.IsLocal())
					{
						if (this.OnLocalUserPromoted != null)
						{
							this.OnLocalUserPromoted(this._db.currentAlliance);
						}
					}
					else if (this.OnMemberPromoted != null)
					{
						this.OnMemberPromoted(allianceMember5, this._db.currentAlliance);
					}
				}
				break;
			}
			case "demote":
			{
				Hashtable obj = payload as Hashtable;
				Hashtable hashtable7 = Dot.Object("member", obj, null);
				if (hashtable7 != null && this._db.currentAlliance != null)
				{
					AllianceMember allianceMember6 = new AllianceMember(hashtable7);
					AllianceMember allianceMember7 = this._db.currentAlliance.UpdateMember(allianceMember6.uid, hashtable7);
					this._db.ApplyRanks();
					if (allianceMember7.IsLocal())
					{
						if (this.OnLocalUserDemoted != null)
						{
							this.OnLocalUserDemoted(this._db.currentAlliance);
						}
					}
					else if (this.OnMemberDemoted != null)
					{
						this.OnMemberDemoted(allianceMember7, this._db.currentAlliance);
					}
				}
				break;
			}
			case "member-updated":
			{
				Hashtable obj = payload as Hashtable;
				Hashtable hashtable8 = Dot.Object("member", obj, null);
				if (hashtable8 != null && this._db.currentAlliance != null)
				{
					AllianceMember allianceMember8 = new AllianceMember(hashtable8);
					this._db.currentAlliance.UpdateMember(allianceMember8.uid, hashtable8);
					this._db.ApplyRanks();
					if (allianceMember8.IsLocal())
					{
						if (this.OnLocalUserUpdated != null)
						{
							this.OnLocalUserUpdated(this._db.currentAlliance);
						}
					}
					else if (this.OnMemberUpdated != null)
					{
						this.OnMemberUpdated(allianceMember8, this._db.currentAlliance);
					}
				}
				break;
			}
			case "update_a":
			{
				ArrayList arrayList2 = payload as ArrayList;
				if (arrayList2 != null)
				{
					foreach (object update in arrayList2)
					{
						this.OnResourcesUpdate(update);
					}
				}
				else
				{
					this.OnResourcesUpdate(payload);
				}
				if (this.OnResourceChange != null)
				{
					this.OnResourceChange(this._db.currentAlliance.resourcesStatus);
				}
				break;
			}
			}
		}

		// Token: 0x04001509 RID: 5385
		private AlliancesAPI _api;

		// Token: 0x0400150A RID: 5386
		private AlliancesDB _db = new AlliancesDB();

		// Token: 0x0400150B RID: 5387
		private AlliancesConfig _config;

		// Token: 0x0400150C RID: 5388
		private int LastRefresh = -1;

		// Token: 0x0400150D RID: 5389
		public AlliancesManager.AllianceLocalUserEventDel OnLocalUserJoined;

		// Token: 0x0400150E RID: 5390
		public AlliancesManager.AllianceLocalUserEventDel OnLocalUserKicked;

		// Token: 0x0400150F RID: 5391
		public AlliancesManager.AllianceLocalUserEventDel OnLocalUserLeft;

		// Token: 0x04001510 RID: 5392
		public AlliancesManager.AllianceLocalUserEventDel OnLocalUserPromoted;

		// Token: 0x04001511 RID: 5393
		public AlliancesManager.AllianceLocalUserEventDel OnLocalUserDemoted;

		// Token: 0x04001512 RID: 5394
		public AlliancesManager.AllianceLocalUserEventDel OnLocalUserUpdated;

		// Token: 0x04001513 RID: 5395
		public AlliancesManager.AllianceLocalUserEventDel OnLocalUserAllianceUpdated;

		// Token: 0x04001514 RID: 5396
		public AlliancesManager.AllianceEventDel OnMemberJoined;

		// Token: 0x04001515 RID: 5397
		public AlliancesManager.AllianceEventDel OnMemberLeft;

		// Token: 0x04001516 RID: 5398
		public AlliancesManager.AllianceEventDel OnMemberKicked;

		// Token: 0x04001517 RID: 5399
		public AlliancesManager.AllianceEventDel OnMemberPromoted;

		// Token: 0x04001518 RID: 5400
		public AlliancesManager.AllianceEventDel OnMemberDemoted;

		// Token: 0x04001519 RID: 5401
		public AlliancesManager.AllianceEventDel OnMemberUpdated;

		// Token: 0x0400151A RID: 5402
		public AlliancesManager.ResourceChangeDel OnResourceChange;

		// Token: 0x02000921 RID: 2337
		// (Invoke) Token: 0x06003C55 RID: 15445
		public delegate void AllianceLocalUserEventDel(Alliance alliance);

		// Token: 0x02000922 RID: 2338
		// (Invoke) Token: 0x06003C59 RID: 15449
		public delegate void AllianceEventDel(AllianceMember member, Alliance alliance);

		// Token: 0x02000923 RID: 2339
		// (Invoke) Token: 0x06003C5D RID: 15453
		public delegate void ResourceChangeDel(ResourcesStatus status);
	}
}
