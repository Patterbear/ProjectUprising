using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020008B9 RID: 2233
	public class GuildManager : SubSystem
	{
		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x06004274 RID: 17012 RVA: 0x0015CFB0 File Offset: 0x0015B1B0
		public GuildConfigData Config
		{
			get
			{
				if (this._config == null)
				{
					this.GetConfig(delegate(eResponseCode error, GuildConfigData config)
					{
					});
				}
				return this._config;
			}
		}

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x06004275 RID: 17013 RVA: 0x0015CFF4 File Offset: 0x0015B1F4
		// (set) Token: 0x06004276 RID: 17014 RVA: 0x0015CFFC File Offset: 0x0015B1FC
		public int ApplicationCount { get; private set; }

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x06004277 RID: 17015 RVA: 0x0015D008 File Offset: 0x0015B208
		public GuildMemberData OwnMemberData
		{
			get
			{
				if (this.CurrentGuild == null)
				{
					return null;
				}
				Id localUserId = Hub.Instance.LoginManager.LocalUserId;
				foreach (GuildMemberData guildMemberData in this.CurrentGuild.Members)
				{
					if (guildMemberData.Uid == localUserId)
					{
						return guildMemberData;
					}
				}
				return null;
			}
		}

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x06004278 RID: 17016 RVA: 0x0015D0A4 File Offset: 0x0015B2A4
		public bool CanInvite
		{
			get
			{
				return this.CurrentGuild != null && this.OwnMemberData != null && this.OwnMemberData.Role.CanInvite() && this.CurrentGuild.MemberCount < this.Config.MemberLimit;
			}
		}

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x06004279 RID: 17017 RVA: 0x0015D0F8 File Offset: 0x0015B2F8
		public GuildRankCurveData CurrentRank
		{
			get
			{
				if (this.CurrentGuild == null)
				{
					return null;
				}
				return this._config.RankCurve[this.CurrentGuild.Rank];
			}
		}

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x0600427A RID: 17018 RVA: 0x0015D130 File Offset: 0x0015B330
		public GuildRankCurveData NextRank
		{
			get
			{
				if (this.CurrentGuild == null)
				{
					return null;
				}
				if (this.CurrentGuild.Rank + 1 >= this._config.RankCurve.Count)
				{
					return null;
				}
				return this._config.RankCurve[this.CurrentGuild.Rank + 1];
			}
		}

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x0600427B RID: 17019 RVA: 0x0015D18C File Offset: 0x0015B38C
		// (set) Token: 0x0600427C RID: 17020 RVA: 0x0015D194 File Offset: 0x0015B394
		public int XPBeforeCompletingDungeon { get; set; }

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x0600427D RID: 17021 RVA: 0x0015D1A0 File Offset: 0x0015B3A0
		// (set) Token: 0x0600427E RID: 17022 RVA: 0x0015D1A8 File Offset: 0x0015B3A8
		public int XPEarnedFromDungeon { get; set; }

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x0600427F RID: 17023 RVA: 0x0015D1B4 File Offset: 0x0015B3B4
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06004280 RID: 17024 RVA: 0x0015D1B8 File Offset: 0x0015B3B8
		public override void Initialize(Config config)
		{
			this._api = new GuildAPI(base.Hub.ApiEndPoint);
			this.ChangeCurrentGuild(null);
			this.OnActivity = (Action<GuildActivityData>)Delegate.Combine(this.OnActivity, new Action<GuildActivityData>(delegate(GuildActivityData activity)
			{
				switch (activity.Action)
				{
				case GuildActivityData.eActivityType.Joined:
					if (activity.Data.Count > 1)
					{
						int num = Convert.ToInt32(activity.Data[1]);
						if (num >= 0)
						{
							this.ApplicationCount = num;
							if (this.OnApplicationCountChanged != null)
							{
								this.OnApplicationCountChanged(this.ApplicationCount);
							}
						}
					}
					break;
				case GuildActivityData.eActivityType.RankUp:
					if (this.CurrentGuild != null)
					{
						this.CurrentGuild.Rank = Convert.ToInt32(activity.Data[0]);
					}
					break;
				case GuildActivityData.eActivityType.ApplicationCountChanged:
					this.ApplicationCount = Convert.ToInt32(activity.Data[0]);
					if (this.OnApplicationCountChanged != null)
					{
						this.OnApplicationCountChanged(this.ApplicationCount);
					}
					break;
				case GuildActivityData.eActivityType.StatsChanged:
				{
					GuildStatsChangeData guildStatsChangeData = new GuildStatsChangeData(this.CurrentGuild, activity.Data);
					if (guildStatsChangeData.NewXp >= 0 && this.CurrentGuild != null)
					{
						this.CurrentGuild.XP = guildStatsChangeData.NewXp;
						if (guildStatsChangeData.ContributorUid.Value > 0L)
						{
							GuildMemberData memberByUid = this.GetMemberByUid(guildStatsChangeData.ContributorUid);
							if (memberByUid != null)
							{
								memberByUid.Contribution = guildStatsChangeData.ContributorNewContribution;
							}
						}
						if (this.OnStatsChanged != null)
						{
							this.OnStatsChanged(guildStatsChangeData);
						}
					}
					break;
				}
				case GuildActivityData.eActivityType.MemberCharacterChanged:
				{
					object obj = JSON.Parse(activity.Data[0]);
					GuildMemberData guildMemberData = new GuildMemberData((Hashtable)obj);
					GuildMemberData memberByUid2 = this.GetMemberByUid(guildMemberData.Uid);
					if (memberByUid2 != null)
					{
						memberByUid2.CharacterName = guildMemberData.CharacterName;
						memberByUid2.CharacterLevel = guildMemberData.CharacterLevel;
						memberByUid2.CharacterClass = guildMemberData.CharacterClass;
						memberByUid2.LastActiveTime = guildMemberData.LastActiveTime;
					}
					if (this.OnGuildInfoUpdate != null)
					{
						this.OnGuildInfoUpdate(this.CurrentGuild);
					}
					break;
				}
				}
				if (this.CurrentGuild != null && activity.Action == GuildActivityData.eActivityType.RankUp)
				{
					this.CurrentGuild.ActivityLogs.Add(activity);
				}
			}));
		}

		// Token: 0x06004281 RID: 17025 RVA: 0x0015D204 File Offset: 0x0015B404
		public override void Connect()
		{
			this.ClearGuildData();
			this._fusionChatManager = base.Hub.GetManager<FusionChatManager>();
			Hashtable hashtable = Dot.Object("guildConfig", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this._config = new GuildConfigData(hashtable);
				this._eventEmitter.Emit<eResponseCode, GuildConfigData>("requestConfig", eResponseCode.Success, this._config);
				base.State = SubSystemState.Connected;
			}
			else
			{
				this.GetConfig(delegate(eResponseCode error, GuildConfigData config)
				{
					base.State = SubSystemState.Connected;
				});
			}
			Hashtable hashtable2 = Dot.Object("guildInvitation", base.Hub.LoginManager.LoginData, null);
			if (hashtable2 != null)
			{
				this.ProcessGuildInvitations(hashtable2);
			}
			else
			{
				this.GetInvitations(0, 0, delegate(eResponseCode error, int invitationCount, List<GuildInvitationData> invitations)
				{
				});
			}
			Hashtable hashtable3 = Dot.Object("currentGuild", base.Hub.LoginManager.LoginData, null);
			if (hashtable3 != null)
			{
				this.ProcessCurrentGuild(hashtable3);
			}
			else
			{
				this.FetchCurrent(delegate(eResponseCode error, GuildData guild)
				{
				});
			}
		}

		// Token: 0x06004282 RID: 17026 RVA: 0x0015D330 File Offset: 0x0015B530
		public override void Disconnect(bool isLogout)
		{
			this.ClearGuildData();
			this._config = null;
			this._eventEmitter.Emit<eResponseCode, GuildConfigData>("requestConfig", eResponseCode.Unknown, this._config);
			this._eventEmitter.RemoveAll("requestConfig");
		}

		// Token: 0x06004283 RID: 17027 RVA: 0x0015D374 File Offset: 0x0015B574
		private void ClearGuildData()
		{
			this.ChangeCurrentGuild(null);
			this.ApplicationCount = 0;
			this.InvitationCount = 0;
		}

		// Token: 0x06004284 RID: 17028 RVA: 0x0015D38C File Offset: 0x0015B58C
		public bool IsOwnGuild(GuildData guild)
		{
			return this.CurrentGuild != null && guild != null && guild.Id == this.CurrentGuild.Id;
		}

		// Token: 0x06004285 RID: 17029 RVA: 0x0015D3B8 File Offset: 0x0015B5B8
		public Action<eResponseCode, ArrayList> FindResultHandler(Action<eResponseCode, List<GuildData>> callback)
		{
			return delegate(eResponseCode error, ArrayList Data)
			{
				if (error != eResponseCode.Success)
				{
					callback(error, null);
				}
				else
				{
					List<GuildData> list = new List<GuildData>();
					for (int i = 0; i < Data.Count; i++)
					{
						GuildData item = new GuildData((Hashtable)Data[i]);
						list.Add(item);
					}
					callback(error, list);
				}
			};
		}

		// Token: 0x06004286 RID: 17030 RVA: 0x0015D3E0 File Offset: 0x0015B5E0
		private Action<eResponseCode, Hashtable> GeneralGuildUpdater(Action<eResponseCode, GuildData> callback)
		{
			return delegate(eResponseCode error, Hashtable data)
			{
				if (error != eResponseCode.Success)
				{
					callback(error, null);
				}
				else
				{
					this.ChangeCurrentGuild(new GuildData(data));
					callback(error, this.CurrentGuild);
				}
			};
		}

		// Token: 0x06004287 RID: 17031 RVA: 0x0015D410 File Offset: 0x0015B610
		public GuildData.eMajordomoState GetMajordomoState()
		{
			int majordomoUnlockLevel = this.Config.majordomoUnlockLevel;
			FusionOpportunityManager manager = Hub.Instance.GetManager<FusionOpportunityManager>();
			if (this.CurrentGuild.Rank < majordomoUnlockLevel)
			{
				return GuildData.eMajordomoState.Locked;
			}
			if (!SectorMapHelper.IsAnyBattleFillingReadiness())
			{
				return GuildData.eMajordomoState.SectorBattle;
			}
			if (manager.IsCartelOpportunityComplete())
			{
				return GuildData.eMajordomoState.Complete;
			}
			if (manager.CartelOpportunityExpiresAt() == 0)
			{
				return GuildData.eMajordomoState.NoOpportunities;
			}
			if (manager.HasCatelOpportunityBeenAccepted())
			{
				return GuildData.eMajordomoState.Started;
			}
			return GuildData.eMajordomoState.Available;
		}

		// Token: 0x06004288 RID: 17032 RVA: 0x0015D47C File Offset: 0x0015B67C
		public string getCurrentOrNextMajordomoTargetId()
		{
			int majordomoUnlockLevel = this.Config.majordomoUnlockLevel;
			if (this.CurrentGuild.Rank < majordomoUnlockLevel)
			{
				return "UNAVAILABLE";
			}
			FusionOpportunityManager manager = Hub.Instance.GetManager<FusionOpportunityManager>();
			if (!manager.IsCartelOpportunityComplete() && this.CurrentGuild.MajordomoTargetUpdated >= manager.StartOfDay)
			{
				return this.CurrentGuild.MajordomoTargetOld;
			}
			return this.CurrentGuild.MajordomoTarget;
		}

		// Token: 0x06004289 RID: 17033 RVA: 0x0015D4F0 File Offset: 0x0015B6F0
		public Action<eResponseCode, Hashtable> LeaderboardResponseHandler(Action<eResponseCode, int, int, int, List<GuildLeaderboardEntryData>> callback)
		{
			return delegate(eResponseCode error, Hashtable data)
			{
				if (error != eResponseCode.Success)
				{
					callback(error, 0, 0, 0, null);
				}
				else
				{
					int obj = Dot.Integer("totalCount", data, 0);
					int obj2 = Dot.Integer("skip", data, 0);
					int obj3 = Dot.Integer("limit", data, 0);
					ArrayList arrayList = Dot.Array("data", data, null);
					List<GuildLeaderboardEntryData> list = new List<GuildLeaderboardEntryData>();
					if (arrayList != null)
					{
						for (int i = 0; i < arrayList.Count; i++)
						{
							list.Add(new GuildLeaderboardEntryData((Hashtable)arrayList[i]));
						}
					}
					callback(error, obj, obj2, obj3, list);
				}
			};
		}

		// Token: 0x0600428A RID: 17034 RVA: 0x0015D518 File Offset: 0x0015B718
		public void AcceptInvitation(string guildId, Action<eResponseCode, GuildData> callback)
		{
			this._api.AcceptInvitation(guildId, delegate(eResponseCode error, Hashtable data)
			{
				if (error != eResponseCode.Success)
				{
					callback(error, null);
				}
				else
				{
					this.ChangeCurrentGuild(new GuildData(data));
					this.InvitationCount = Math.Max(0, this.InvitationCount - 1);
					if (this.OnInvitationCountChanged != null)
					{
						this.OnInvitationCountChanged(this.InvitationCount);
					}
					if (this.OnJoin != null)
					{
						this.OnJoin();
					}
					callback(error, this.CurrentGuild);
				}
			});
		}

		// Token: 0x0600428B RID: 17035 RVA: 0x0015D554 File Offset: 0x0015B754
		public void ApproveJoin(Id memberUid, Action<eResponseCode, GuildData> callback)
		{
			this._api.ApproveJoin(memberUid.Value, this.GeneralGuildUpdater(callback));
		}

		// Token: 0x0600428C RID: 17036 RVA: 0x0015D570 File Offset: 0x0015B770
		public void CheckNewGuildName(string name, Action<eResponseCode> callback)
		{
			this._api.CheckNewGuildName(name, delegate(eResponseCode error, Hashtable data)
			{
				if (error != eResponseCode.Success)
				{
					callback(error);
				}
				else
				{
					callback(error);
				}
			});
		}

		// Token: 0x0600428D RID: 17037 RVA: 0x0015D5A4 File Offset: 0x0015B7A4
		public void Create(string name, string description, Hashtable emblem, GuildData.eRecruitmentType recruitment, Action<eResponseCode, GuildData, long> callback)
		{
			this._api.Create(name, description, emblem, (int)recruitment, delegate(eResponseCode error, Hashtable data)
			{
				if (error != eResponseCode.Success)
				{
					callback(error, null, -1L);
				}
				else
				{
					Hashtable hashtable = Dot.Object("guild", data, null);
					if (hashtable != null)
					{
						this.ChangeCurrentGuild(new GuildData(hashtable));
						callback(error, this.CurrentGuild, CharacterManager.Instance.CurrentCharacter.SparxCharacterData.ParseAndSetGold(data));
					}
					else
					{
						callback(eResponseCode.Unknown, null, -1L);
					}
				}
			});
		}

		// Token: 0x0600428E RID: 17038 RVA: 0x0015D5E4 File Offset: 0x0015B7E4
		public void FetchCurrent(Action<eResponseCode, GuildData> callback)
		{
			this._api.Current(delegate(eResponseCode error, Hashtable data)
			{
				if (error != eResponseCode.Success)
				{
					callback(error, null);
					return;
				}
				this.ProcessCurrentGuild(data);
				callback(error, this.CurrentGuild);
			});
		}

		// Token: 0x0600428F RID: 17039 RVA: 0x0015D61C File Offset: 0x0015B81C
		private void ProcessCurrentGuild(Hashtable data)
		{
			Hashtable hashtable = Dot.Object("guild", data, null);
			if (hashtable == null)
			{
				return;
			}
			GuildData newGuild = new GuildData(hashtable);
			this.ChangeCurrentGuild(newGuild);
			this.ApplicationCount = Dot.Integer("applicationCount", data, 0);
		}

		// Token: 0x06004290 RID: 17040 RVA: 0x0015D660 File Offset: 0x0015B860
		public void Demote(Id memberUid, Action<eResponseCode, GuildData> callback)
		{
			this._api.Demote(memberUid.Value, this.GeneralGuildUpdater(callback));
		}

		// Token: 0x06004291 RID: 17041 RVA: 0x0015D67C File Offset: 0x0015B87C
		public void Find(string name, Action<eResponseCode, List<GuildData>> callback)
		{
			this._api.Find(name, this.FindResultHandler(callback));
		}

		// Token: 0x06004292 RID: 17042 RVA: 0x0015D694 File Offset: 0x0015B894
		public void FindJoinable(int skip, int limit, Action<eResponseCode, List<GuildData>> callback)
		{
			this._api.FindJoinable(skip, limit, this.FindResultHandler(callback));
		}

		// Token: 0x06004293 RID: 17043 RVA: 0x0015D6AC File Offset: 0x0015B8AC
		public void Get(string guildId, Action<eResponseCode, GuildData> callback)
		{
			this._api.Get(guildId, delegate(eResponseCode error, Hashtable data)
			{
				if (error != eResponseCode.Success)
				{
					callback(error, null);
				}
				else
				{
					GuildData obj = new GuildData(data);
					callback(error, obj);
				}
			});
		}

		// Token: 0x06004294 RID: 17044 RVA: 0x0015D6E0 File Offset: 0x0015B8E0
		public void GetApplications(Action<eResponseCode, GuildApplicationsData> callback)
		{
			this._api.GetApplications(delegate(eResponseCode error, Hashtable data)
			{
				if (error != eResponseCode.Success)
				{
					callback(error, null);
				}
				else
				{
					GuildApplicationsData guildApplicationsData = new GuildApplicationsData(data);
					this.ApplicationCount = guildApplicationsData.Members.Count;
					callback(error, guildApplicationsData);
				}
			});
		}

		// Token: 0x06004295 RID: 17045 RVA: 0x0015D718 File Offset: 0x0015B918
		public void GetApplicationCount(Action<eResponseCode, int> callback)
		{
			this._api.GetApplicationCount(delegate(eResponseCode error, Hashtable data)
			{
				if (error != eResponseCode.Success)
				{
					callback(error, 0);
				}
				else
				{
					callback(error, Dot.Integer("count", data, 0));
				}
			});
		}

		// Token: 0x06004296 RID: 17046 RVA: 0x0015D74C File Offset: 0x0015B94C
		public void GetConfig(Action<eResponseCode, GuildConfigData> callback)
		{
			if (this._config != null)
			{
				callback(eResponseCode.Success, this._config);
				return;
			}
			this._eventEmitter.Once<eResponseCode, GuildConfigData>("requestConfig", callback);
			if (this._isWaitingConfigResponse)
			{
				return;
			}
			this._isWaitingConfigResponse = true;
			this._api.GetConfig(delegate(eResponseCode error, Hashtable data)
			{
				this._isWaitingConfigResponse = false;
				if (error == eResponseCode.Success)
				{
					this._config = new GuildConfigData(data);
				}
				this._eventEmitter.Emit<eResponseCode, GuildConfigData>("requestConfig", error, this._config);
			});
		}

		// Token: 0x06004297 RID: 17047 RVA: 0x0015D7B0 File Offset: 0x0015B9B0
		public void GetInvitations(int skip, int limit, Action<eResponseCode, int, List<GuildInvitationData>> callback)
		{
			this._api.GetInvitations(skip, limit, delegate(eResponseCode error, Hashtable data)
			{
				if (error != eResponseCode.Success)
				{
					callback(error, 0, null);
				}
				else
				{
					List<GuildInvitationData> obj = this.ProcessGuildInvitations(data);
					callback(error, this.InvitationCount, obj);
				}
			});
		}

		// Token: 0x06004298 RID: 17048 RVA: 0x0015D7EC File Offset: 0x0015B9EC
		private List<GuildInvitationData> ProcessGuildInvitations(Hashtable data)
		{
			this.InvitationCount = Dot.Integer("invitationCount", data, 0);
			ArrayList arrayList = Dot.Array("invitations", data, null);
			List<GuildInvitationData> list = new List<GuildInvitationData>();
			if (arrayList != null)
			{
				for (int i = 0; i < arrayList.Count; i++)
				{
					list.Add(new GuildInvitationData((Hashtable)arrayList[i]));
				}
			}
			return list;
		}

		// Token: 0x06004299 RID: 17049 RVA: 0x0015D854 File Offset: 0x0015BA54
		public void GetLeaderboard(int page, Action<eResponseCode, int, int, int, List<GuildLeaderboardEntryData>> callback)
		{
			this._api.GetLeaderboard(page, this.LeaderboardResponseHandler(callback));
		}

		// Token: 0x0600429A RID: 17050 RVA: 0x0015D86C File Offset: 0x0015BA6C
		public void GetLeaderboardByGuildId(string guildId, Action<eResponseCode, int, int, int, List<GuildLeaderboardEntryData>> callback)
		{
			this._api.GetLeaderboardByGuildId(guildId, this.LeaderboardResponseHandler(callback));
		}

		// Token: 0x0600429B RID: 17051 RVA: 0x0015D884 File Offset: 0x0015BA84
		public GuildMemberData GetMemberByUid(Id uid)
		{
			if (this.CurrentGuild == null)
			{
				return null;
			}
			for (int i = 0; i < this.CurrentGuild.Members.Count; i++)
			{
				if (this.CurrentGuild.Members[i].Uid == uid)
				{
					return this.CurrentGuild.Members[i];
				}
			}
			return null;
		}

		// Token: 0x0600429C RID: 17052 RVA: 0x0015D8F4 File Offset: 0x0015BAF4
		public void InviteByUserName(string name, Action<eResponseCode, bool> callback)
		{
			this._api.InviteByUserName(name, delegate(eResponseCode error, Hashtable data)
			{
				callback(error, eResponseCode.Success == error);
			});
		}

		// Token: 0x0600429D RID: 17053 RVA: 0x0015D928 File Offset: 0x0015BB28
		public void InviteByUid(Id uid, Action<eResponseCode, bool> callback)
		{
			this._api.InviteByUid(uid.Value, delegate(eResponseCode error, Hashtable data)
			{
				callback(error, eResponseCode.Success == error);
			});
		}

		// Token: 0x0600429E RID: 17054 RVA: 0x0015D960 File Offset: 0x0015BB60
		public void Join(string guildId, Action<eResponseCode, bool> callback)
		{
			SparxAPI.ShowLoadingSpinner();
			this._api.Join(guildId, delegate(eResponseCode error, Hashtable data)
			{
				SparxAPI.HideLoadingSpinner();
				if (error == eResponseCode.Success)
				{
					this.ChangeCurrentGuild(new GuildData(data));
					this.OnReceiveMessageJoinApproved();
				}
				callback(error, eResponseCode.Success == error);
			});
		}

		// Token: 0x0600429F RID: 17055 RVA: 0x0015D9A0 File Offset: 0x0015BBA0
		public void Kick(Id memberUid, Action<eResponseCode, GuildData> callback)
		{
			this._api.Kick(memberUid.Value, delegate(eResponseCode error, Hashtable data)
			{
				if (error != eResponseCode.Success)
				{
					callback(error, null);
				}
				else
				{
					if (data == null)
					{
						DebugSystem.Log("Ouch", LogType.Log);
						this.ChangeCurrentGuild(null);
					}
					else
					{
						this.ChangeCurrentGuild(new GuildData(data));
					}
					callback(error, this.CurrentGuild);
				}
			});
		}

		// Token: 0x060042A0 RID: 17056 RVA: 0x0015D9E0 File Offset: 0x0015BBE0
		public void Leave(Action<eResponseCode, bool> callback)
		{
			if (this.CurrentGuild == null)
			{
				callback(eResponseCode.Success, false);
			}
			else
			{
				this._api.Leave(delegate(eResponseCode error, Hashtable Data)
				{
					if (error != eResponseCode.Success)
					{
						callback(error, false);
					}
					else
					{
						this.ChangeCurrentGuild(null);
						callback(error, true);
					}
				});
			}
		}

		// Token: 0x060042A1 RID: 17057 RVA: 0x0015DA38 File Offset: 0x0015BC38
		public void Promote(Id memberUid, Action<eResponseCode, GuildData> callback)
		{
			this._api.Promote(memberUid.Value, this.GeneralGuildUpdater(callback));
		}

		// Token: 0x060042A2 RID: 17058 RVA: 0x0015DA54 File Offset: 0x0015BC54
		public void RejectInvitation(string guildId, Action<eResponseCode> callback)
		{
			this._api.RejectInvitation(guildId, delegate(eResponseCode error, Hashtable data)
			{
				if (error == eResponseCode.Success)
				{
					this.InvitationCount = Math.Max(0, this.InvitationCount - 1);
					if (this.OnInvitationCountChanged != null)
					{
						this.OnInvitationCountChanged(this.InvitationCount);
					}
				}
				callback(error);
			});
		}

		// Token: 0x060042A3 RID: 17059 RVA: 0x0015DA90 File Offset: 0x0015BC90
		public void RejectJoin(Id memberUid, Action<eResponseCode> callback)
		{
			this._api.RejectJoin(memberUid.Value, delegate(eResponseCode error, Hashtable data)
			{
				callback(error);
			});
		}

		// Token: 0x060042A4 RID: 17060 RVA: 0x0015DAC8 File Offset: 0x0015BCC8
		public void SetDescription(string description, Action<eResponseCode, GuildData> callback)
		{
			this._api.SetDescription(description, this.GeneralGuildUpdater(callback));
		}

		// Token: 0x060042A5 RID: 17061 RVA: 0x0015DAE0 File Offset: 0x0015BCE0
		public void SetEmblem(Hashtable emblem, Action<eResponseCode, GuildData> callback)
		{
			this._api.SetEmblem(emblem, this.GeneralGuildUpdater(callback));
		}

		// Token: 0x060042A6 RID: 17062 RVA: 0x0015DAF8 File Offset: 0x0015BCF8
		public void SetRecruitment(GuildData.eRecruitmentType recruitment, Action<eResponseCode, GuildData> callback)
		{
			this._api.SetRecruitment((int)recruitment, this.GeneralGuildUpdater(callback));
		}

		// Token: 0x060042A7 RID: 17063 RVA: 0x0015DB10 File Offset: 0x0015BD10
		public void UpdateSetting(string description, Hashtable emblem, GuildData.eRecruitmentType recruitment, Action<eResponseCode, GuildData> callback)
		{
			this._api.UpdateSetting(description, emblem, (int)recruitment, this.GeneralGuildUpdater(callback));
		}

		// Token: 0x060042A8 RID: 17064 RVA: 0x0015DB28 File Offset: 0x0015BD28
		public void SetMajordomo(string domoNameInput, string starSystemSelect, Action<eResponseCode, GuildData> callback)
		{
			this._api.SetMajordomo(domoNameInput, starSystemSelect, this.GeneralGuildUpdater(callback));
		}

		// Token: 0x060042A9 RID: 17065 RVA: 0x0015DB40 File Offset: 0x0015BD40
		public override void Async(string message, object payload)
		{
			switch (message)
			{
			case "1":
				this.OnReceiveMessageInvitation(payload);
				break;
			case "2":
				this.OnReceiveMessageGuildInfo(payload);
				break;
			case "3":
				this.OnReceiveMessageLeft();
				break;
			case "4":
				this.OnReceiveMessageJoinApproved();
				break;
			case "6":
				this.OnReceiveMessageJoinRejected((Hashtable)payload);
				break;
			case "5":
				this.OnReceiveMessageActivity((Hashtable)payload);
				break;
			}
		}

		// Token: 0x060042AA RID: 17066 RVA: 0x0015DC3C File Offset: 0x0015BE3C
		private void OnReceiveMessageActivity(Hashtable payload)
		{
			Hashtable hashtable = Dot.Object("g", payload, null);
			if (hashtable != null)
			{
				this.ChangeCurrentGuild(new GuildData(hashtable));
			}
			if (this.OnActivity != null)
			{
				GuildActivityData obj = new GuildActivityData(payload);
				this.OnActivity(obj);
			}
		}

		// Token: 0x060042AB RID: 17067 RVA: 0x0015DC88 File Offset: 0x0015BE88
		private void OnReceiveMessageJoinApproved()
		{
			if (this.OnJoinApproved != null)
			{
				this.OnJoinApproved();
			}
			if (this.OnJoin != null)
			{
				this.OnJoin();
			}
		}

		// Token: 0x060042AC RID: 17068 RVA: 0x0015DCC4 File Offset: 0x0015BEC4
		private void OnReceiveMessageJoinRejected(Hashtable payload)
		{
			if (this.OnJoinRejected == null)
			{
				return;
			}
			string obj = Dot.String("n", payload, string.Empty);
			this.OnJoinRejected(obj);
		}

		// Token: 0x060042AD RID: 17069 RVA: 0x0015DCFC File Offset: 0x0015BEFC
		private void OnReceiveMessageInvitation(object payload)
		{
			this.InvitationCount++;
			if (this.OnInvitationCountChanged != null)
			{
				this.OnInvitationCountChanged(this.InvitationCount);
			}
			if (this.OnInvited == null)
			{
				return;
			}
			this.OnInvited(new GuildInvitationData((Hashtable)payload));
		}

		// Token: 0x060042AE RID: 17070 RVA: 0x0015DD58 File Offset: 0x0015BF58
		private void OnReceiveMessageGuildInfo(object payload)
		{
			this.ChangeCurrentGuild(new GuildData((Hashtable)payload));
		}

		// Token: 0x060042AF RID: 17071 RVA: 0x0015DD6C File Offset: 0x0015BF6C
		private void OnReceiveMessageLeft()
		{
			this.ChangeCurrentGuild(null);
			if (this.OnLeft != null)
			{
				this.OnLeft();
			}
		}

		// Token: 0x060042B0 RID: 17072 RVA: 0x0015DD8C File Offset: 0x0015BF8C
		private void ChangeCurrentGuild(GuildData newGuild)
		{
			if (this._fusionChatManager != null)
			{
				if (newGuild == null)
				{
					this._fusionChatManager.UnsubscribeGuildRoom(this.CurrentGuild);
				}
				else if (this.CurrentGuild == null)
				{
					this._fusionChatManager.SubscribeGuildRoom(newGuild);
				}
				else if (newGuild.Id != this.CurrentGuild.Id)
				{
					this._fusionChatManager.UnsubscribeGuildRoom(this.CurrentGuild);
					this._fusionChatManager.SubscribeGuildRoom(newGuild);
				}
			}
			this.CurrentGuild = newGuild;
			if (this.OnGuildInfoUpdate == null)
			{
				this.ApplicationCount = 0;
			}
			else
			{
				this.OnGuildInfoUpdate(this.CurrentGuild);
			}
		}

		// Token: 0x0400491A RID: 18714
		private const string kMessageInvited = "1";

		// Token: 0x0400491B RID: 18715
		private const string kMessageUpdateInfo = "2";

		// Token: 0x0400491C RID: 18716
		private const string kMessageLeft = "3";

		// Token: 0x0400491D RID: 18717
		private const string kMessageJoinApproved = "4";

		// Token: 0x0400491E RID: 18718
		private const string kMessageActivity = "5";

		// Token: 0x0400491F RID: 18719
		private const string kMessageJoinRejected = "6";

		// Token: 0x04004920 RID: 18720
		private const string kEventRequestConfig = "requestConfig";

		// Token: 0x04004921 RID: 18721
		private const int MajordomoRefreshPeriod = 86400;

		// Token: 0x04004922 RID: 18722
		public Action<GuildActivityData> OnActivity;

		// Token: 0x04004923 RID: 18723
		public Action<int> OnApplicationCountChanged;

		// Token: 0x04004924 RID: 18724
		public Action<int> OnInvitationCountChanged;

		// Token: 0x04004925 RID: 18725
		public Action<GuildData> OnGuildInfoUpdate;

		// Token: 0x04004926 RID: 18726
		public Action<GuildInvitationData> OnInvited;

		// Token: 0x04004927 RID: 18727
		public Action OnJoinApproved;

		// Token: 0x04004928 RID: 18728
		public Action<string> OnJoinRejected;

		// Token: 0x04004929 RID: 18729
		public Action OnLeft;

		// Token: 0x0400492A RID: 18730
		public Action<GuildStatsChangeData> OnStatsChanged;

		// Token: 0x0400492B RID: 18731
		public Action OnJoin;

		// Token: 0x0400492C RID: 18732
		public GuildData CurrentGuild;

		// Token: 0x0400492D RID: 18733
		public int InvitationCount;

		// Token: 0x0400492E RID: 18734
		private GuildAPI _api;

		// Token: 0x0400492F RID: 18735
		private EventEmitter _eventEmitter = new EventEmitter();

		// Token: 0x04004930 RID: 18736
		private bool _isWaitingConfigResponse;

		// Token: 0x04004931 RID: 18737
		private GuildConfigData _config;

		// Token: 0x04004932 RID: 18738
		private FusionChatManager _fusionChatManager;
	}
}
