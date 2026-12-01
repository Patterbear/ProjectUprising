using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200053F RID: 1343
	public class InvitesManager : SubSystem, Updatable
	{
		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06002399 RID: 9113 RVA: 0x00092380 File Offset: 0x00090580
		// (set) Token: 0x0600239A RID: 9114 RVA: 0x00092388 File Offset: 0x00090588
		public int MaxHelpsPerRequest { get; private set; }

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x0600239B RID: 9115 RVA: 0x00092394 File Offset: 0x00090594
		// (set) Token: 0x0600239C RID: 9116 RVA: 0x0009239C File Offset: 0x0009059C
		public Dictionary<string, InvitesDB> invitesDB { get; private set; }

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x0600239D RID: 9117 RVA: 0x000923A8 File Offset: 0x000905A8
		// (set) Token: 0x0600239E RID: 9118 RVA: 0x000923B0 File Offset: 0x000905B0
		public List<Invite> invites { get; private set; }

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x0600239F RID: 9119 RVA: 0x000923BC File Offset: 0x000905BC
		// (set) Token: 0x060023A0 RID: 9120 RVA: 0x000923C4 File Offset: 0x000905C4
		public List<Invite> requests { get; private set; }

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x060023A1 RID: 9121 RVA: 0x000923D0 File Offset: 0x000905D0
		// (set) Token: 0x060023A2 RID: 9122 RVA: 0x000923D8 File Offset: 0x000905D8
		public List<Invite> sentInvites { get; private set; }

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x060023A3 RID: 9123 RVA: 0x000923E4 File Offset: 0x000905E4
		// (set) Token: 0x060023A4 RID: 9124 RVA: 0x000923EC File Offset: 0x000905EC
		public List<Invite> sentRequests { get; private set; }

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x060023A5 RID: 9125 RVA: 0x000923F8 File Offset: 0x000905F8
		public bool RefreshOnScreenEnter
		{
			get
			{
				return this.LastRefresh < 0 || Time.Now > this.LastRefresh + this.InvitesMinRefreshInterval;
			}
		}

		// Token: 0x060023A6 RID: 9126 RVA: 0x00092430 File Offset: 0x00090630
		public void Refresh(Action<string, InvitesManager> cb)
		{
			this.triggerRefresh = false;
			this._api.Refresh(delegate(string err, Hashtable data)
			{
				this.ClearInvites();
				this.OnInviteData(data);
				this.LastRefresh = Time.Now;
				cb(err, this);
			});
		}

		// Token: 0x060023A7 RID: 9127 RVA: 0x00092470 File Offset: 0x00090670
		public bool InvitePrivacySetting(string category, string type)
		{
			string key = string.Format("{0}.{1}", category, type);
			if (!this.privacySettings.ContainsKey(key))
			{
				return true;
			}
			bool result = true;
			this.privacySettings.TryGetValue(key, out result);
			return result;
		}

		// Token: 0x060023A8 RID: 9128 RVA: 0x000924B0 File Offset: 0x000906B0
		public void UpdatePrivacy(string category, bool allowInv, bool allowReq, Action<string, InvitesManager> cb)
		{
			this._api.UpdatePrivacy(category, allowInv, allowReq, delegate(string err, Hashtable updates)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(err, null);
					return;
				}
				foreach (object obj in updates)
				{
					string key = (string)obj;
					if (this.privacySettings == null)
					{
						this.privacySettings = new Dictionary<string, bool>();
					}
					try
					{
						this.privacySettings[key] = (bool)updates[key];
					}
					catch (Exception ex)
					{
						Debug.LogError("Failed to parse privacy update: {0}", new object[]
						{
							ex.Message
						});
					}
				}
				cb(null, this);
			});
		}

		// Token: 0x060023A9 RID: 9129 RVA: 0x000924EC File Offset: 0x000906EC
		public void Accept(string inviteId, Action<string, string, InvitesManager> cb)
		{
			this.AcceptList(new List<string>
			{
				inviteId
			}, cb);
		}

		// Token: 0x060023AA RID: 9130 RVA: 0x00092510 File Offset: 0x00090710
		private List<Hashtable> BuildAnswerInviteData(List<string> inviteIds)
		{
			List<Hashtable> list = new List<Hashtable>();
			for (int i = 0; i < inviteIds.Count; i++)
			{
				Invite invite = this.GetInvite(inviteIds[i]);
				if (invite != null)
				{
					list.Add(new Hashtable
					{
						{
							"_id",
							invite.id
						},
						{
							"s_uid",
							invite.sender
						},
						{
							"c",
							invite.category
						},
						{
							"d",
							invite.data
						},
						{
							"o_id",
							invite.organization
						}
					});
				}
			}
			return list;
		}

		// Token: 0x060023AB RID: 9131 RVA: 0x000925B4 File Offset: 0x000907B4
		public void AcceptList(List<string> inviteIds, Action<string, string, InvitesManager> cb)
		{
			List<Hashtable> invites = this.BuildAnswerInviteData(inviteIds);
			this._api.Accept(invites, delegate(string err, string localizedError, Hashtable data)
			{
				Hashtable hashtable = Dot.Object("remove", data, null);
				if (hashtable != null)
				{
					foreach (object obj in hashtable)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						string inviteId = dictionaryEntry.Key.ToString();
						bool flag = (bool)dictionaryEntry.Value;
						if (flag)
						{
							this.RemoveInvite(inviteId);
						}
					}
				}
				if (!string.IsNullOrEmpty(err))
				{
					this.Refresh(delegate(string refreshErr, InvitesManager db)
					{
						cb(err, localizedError, this);
					});
				}
				else
				{
					cb(null, null, this);
				}
			});
		}

		// Token: 0x060023AC RID: 9132 RVA: 0x000925F8 File Offset: 0x000907F8
		public void Reject(string inviteId, Action<string, string, InvitesManager> cb)
		{
			this.RejectList(new List<string>
			{
				inviteId
			}, cb);
		}

		// Token: 0x060023AD RID: 9133 RVA: 0x0009261C File Offset: 0x0009081C
		public void RejectList(List<string> inviteIds, Action<string, string, InvitesManager> cb)
		{
			List<Hashtable> invites = this.BuildAnswerInviteData(inviteIds);
			this._api.Reject(invites, delegate(string err, string localizedError, Hashtable data)
			{
				Hashtable hashtable = Dot.Object("remove", data, null);
				if (hashtable != null)
				{
					foreach (object obj in hashtable)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						string inviteId = dictionaryEntry.Key.ToString();
						bool flag = (bool)dictionaryEntry.Value;
						if (flag)
						{
							this.RemoveInvite(inviteId);
						}
					}
				}
				if (!string.IsNullOrEmpty(err))
				{
					this.Refresh(delegate(string refreshErr, InvitesManager db)
					{
						cb(err, localizedError, this);
					});
				}
				else
				{
					cb(null, null, this);
				}
			});
		}

		// Token: 0x060023AE RID: 9134 RVA: 0x00092660 File Offset: 0x00090860
		private void OnInviteData(Hashtable data)
		{
			this.MaxHelpsPerRequest = Dot.Integer("invite_max_helps", data, this.MaxHelpsPerRequest);
			Hashtable hashtable = Dot.Object("invitesDB", data, null);
			if (hashtable != null)
			{
				foreach (object obj in hashtable.Keys)
				{
					this.invitesDB[obj as string] = new InvitesDB(hashtable[obj] as Hashtable);
				}
			}
			ArrayList arrayList = Dot.Array("invites", data, Dot.EmptyArray);
			for (int i = 0; i < arrayList.Count; i++)
			{
				this.AddInvite(arrayList[i] as Hashtable);
			}
			ArrayList arrayList2 = Dot.Array("sentInvites", data, new ArrayList());
			for (int j = 0; j < arrayList2.Count; j++)
			{
				this.AddInvite(arrayList2[j] as Hashtable);
			}
			this.InvitesMinRefreshInterval = Dot.Integer("imri", data, this.InvitesMinRefreshInterval);
			Hashtable hashtable2 = Dot.Object("privacySettings", data, null);
			if (hashtable2 != null)
			{
				this.privacySettings = new Dictionary<string, bool>();
				foreach (object obj2 in hashtable2.Keys)
				{
					string key = (string)obj2;
					this.privacySettings[key] = (bool)hashtable2[key];
				}
			}
		}

		// Token: 0x060023AF RID: 9135 RVA: 0x00092848 File Offset: 0x00090A48
		public Invite GetInvite(Id targetUid, string category)
		{
			for (int i = 0; i < this.invites.Count; i++)
			{
				if (this.invites[i].remainingTargets.Contains(targetUid))
				{
					return this.invites[i];
				}
			}
			for (int j = 0; j < this.requests.Count; j++)
			{
				if (this.requests[j].remainingTargets.Contains(targetUid))
				{
					return this.requests[j];
				}
			}
			for (int k = 0; k < this.sentInvites.Count; k++)
			{
				if (this.sentInvites[k].remainingTargets.Contains(targetUid))
				{
					return this.sentInvites[k];
				}
			}
			for (int l = 0; l < this.sentRequests.Count; l++)
			{
				if (this.sentRequests[l].remainingTargets.Contains(targetUid))
				{
					return this.sentRequests[l];
				}
			}
			return null;
		}

		// Token: 0x060023B0 RID: 9136 RVA: 0x0009296C File Offset: 0x00090B6C
		public Invite GetInvite(string inviteId)
		{
			for (int i = 0; i < this.invites.Count; i++)
			{
				if (this.invites[i].id == inviteId)
				{
					return this.invites[i];
				}
			}
			for (int j = 0; j < this.requests.Count; j++)
			{
				if (this.requests[j].id == inviteId)
				{
					return this.requests[j];
				}
			}
			for (int k = 0; k < this.sentInvites.Count; k++)
			{
				if (this.sentInvites[k].id == inviteId)
				{
					return this.sentInvites[k];
				}
			}
			for (int l = 0; l < this.sentRequests.Count; l++)
			{
				if (this.sentRequests[l].id == inviteId)
				{
					return this.sentRequests[l];
				}
			}
			return null;
		}

		// Token: 0x060023B1 RID: 9137 RVA: 0x00092A90 File Offset: 0x00090C90
		private bool UpdateInvite(Invite invite)
		{
			string id = invite.id;
			for (int i = 0; i < this.invites.Count; i++)
			{
				if (this.invites[i].id == id)
				{
					this.invites[i] = invite;
					return true;
				}
			}
			for (int j = 0; j < this.requests.Count; j++)
			{
				if (this.requests[j].id == id)
				{
					this.requests[j] = invite;
					return true;
				}
			}
			for (int k = 0; k < this.sentInvites.Count; k++)
			{
				if (this.sentInvites[k].id == id)
				{
					this.sentInvites[k] = invite;
					return true;
				}
			}
			for (int l = 0; l < this.sentRequests.Count; l++)
			{
				if (this.sentRequests[l].id == id)
				{
					this.sentRequests[l] = invite;
					return true;
				}
			}
			return false;
		}

		// Token: 0x060023B2 RID: 9138 RVA: 0x00092BC8 File Offset: 0x00090DC8
		private List<string> FindInviteToRemove(List<Invite> invites, string type, string category, int max)
		{
			List<string> list = new List<string>();
			int num = 0;
			for (int i = invites.Count - 1; i >= 0; i--)
			{
				if (invites[i].category == category && invites[i].type == type)
				{
					num++;
					if (num > max - 1)
					{
						list.Add(invites[i].id);
					}
				}
			}
			return list;
		}

		// Token: 0x060023B3 RID: 9139 RVA: 0x00092C48 File Offset: 0x00090E48
		private void PruneInvites(string type, string category)
		{
			if (type == "inv")
			{
				List<string> list = this.FindInviteToRemove(this.sentInvites, type, category, this.invitesDB[category].configs[type].max);
				if (list.Count != 0)
				{
					this.RemoveInvites(list);
				}
				list = this.FindInviteToRemove(this.invites, type, category, this.invitesDB[category].configs[type].max);
				if (list.Count != 0)
				{
					this.RemoveInvites(list);
				}
			}
			else
			{
				List<string> list = this.FindInviteToRemove(this.sentRequests, type, category, this.invitesDB[category].configs[type].max);
				if (list.Count != 0)
				{
					this.RemoveInvites(list);
				}
				list = this.FindInviteToRemove(this.requests, type, category, this.invitesDB[category].configs[type].max);
				if (list.Count != 0)
				{
					this.RemoveInvites(list);
				}
			}
		}

		// Token: 0x060023B4 RID: 9140 RVA: 0x00092D60 File Offset: 0x00090F60
		private Invite AddInvite(Hashtable data)
		{
			if (data == null)
			{
				return null;
			}
			Invite invite = new Invite(data);
			if (this.UpdateInvite(invite))
			{
				return invite;
			}
			if (!this.invitesDB.ContainsKey(invite.category))
			{
				return null;
			}
			if (!this.invitesDB[invite.category].configs.ContainsKey(invite.type))
			{
				return null;
			}
			if (invite.IsFromLocal())
			{
				if (invite.type == "inv")
				{
					this.sentInvites.Add(invite);
				}
				else if (invite.type == "req")
				{
					this.sentRequests.Add(invite);
				}
			}
			else if (invite.type == "inv")
			{
				this.invites.Add(invite);
			}
			else if (invite.type == "req")
			{
				this.requests.Add(invite);
			}
			return invite;
		}

		// Token: 0x060023B5 RID: 9141 RVA: 0x00092E6C File Offset: 0x0009106C
		private void RemoveInvites(List<string> removeIds)
		{
			for (int i = 0; i < removeIds.Count; i++)
			{
				this.RemoveInvite(removeIds[i]);
			}
		}

		// Token: 0x060023B6 RID: 9142 RVA: 0x00092EA0 File Offset: 0x000910A0
		private bool RemoveInvite(string inviteId)
		{
			for (int i = 0; i < this.invites.Count; i++)
			{
				if (this.invites[i].id == inviteId)
				{
					this.invites.Remove(this.invites[i]);
					return true;
				}
			}
			for (int j = 0; j < this.requests.Count; j++)
			{
				if (this.requests[j].id == inviteId)
				{
					this.requests.Remove(this.requests[j]);
					return true;
				}
			}
			for (int k = 0; k < this.sentInvites.Count; k++)
			{
				if (this.sentInvites[k].id == inviteId)
				{
					this.sentInvites.Remove(this.sentInvites[k]);
					return true;
				}
			}
			for (int l = 0; l < this.sentRequests.Count; l++)
			{
				if (this.sentRequests[l].id == inviteId)
				{
					this.sentRequests.Remove(this.sentRequests[l]);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060023B7 RID: 9143 RVA: 0x00092FF8 File Offset: 0x000911F8
		private void ClearInvites()
		{
			this.invites.Clear();
			this.requests.Clear();
			this.sentInvites.Clear();
			this.sentRequests.Clear();
		}

		// Token: 0x060023B8 RID: 9144 RVA: 0x00093034 File Offset: 0x00091234
		public override void Initialize(Config config)
		{
			this._api = new InvitesAPI(base.Hub.ApiEndPoint);
			this.invitesDB = new Dictionary<string, InvitesDB>();
			this.MaxHelpsPerRequest = 1;
			this.invites = new List<Invite>();
			this.requests = new List<Invite>();
			this.sentInvites = new List<Invite>();
			this.sentRequests = new List<Invite>();
		}

		// Token: 0x060023B9 RID: 9145 RVA: 0x00093098 File Offset: 0x00091298
		public void Update()
		{
			if (this.triggerRefresh)
			{
				this.Refresh(delegate(string refreshErr, InvitesManager db)
				{
					if (this.OnInvitesRefreshed != null)
					{
						this.OnInvitesRefreshed(db);
					}
				});
			}
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x060023BA RID: 9146 RVA: 0x000930B8 File Offset: 0x000912B8
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060023BB RID: 9147 RVA: 0x000930BC File Offset: 0x000912BC
		public override void Connect()
		{
			this.OnInviteData(base.Hub.LoginManager.LoginData);
			base.State = SubSystemState.Connected;
		}

		// Token: 0x060023BC RID: 9148 RVA: 0x000930E8 File Offset: 0x000912E8
		public override void Disconnect(bool isLogout)
		{
			this.ClearInvites();
			this.InvitesMinRefreshInterval = -1;
		}

		// Token: 0x060023BD RID: 9149 RVA: 0x000930F8 File Offset: 0x000912F8
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			switch (text)
			{
			case "refresh":
				this.triggerRefresh = true;
				break;
			case "inv":
			{
				Invite invite = this.AddInvite(payload as Hashtable);
				if (invite != null && this.OnInviteAdded != null)
				{
					this.OnInviteAdded(invite);
				}
				break;
			}
			case "req":
			{
				Invite invite2 = this.AddInvite(payload as Hashtable);
				if (invite2 != null && this.OnInviteAdded != null)
				{
					this.OnInviteAdded(invite2);
				}
				break;
			}
			case "accept":
			{
				Invite invite3 = new Invite(payload as Hashtable);
				if (this.GetInvite(invite3.id) != null)
				{
					if (invite3.IsFulfilled() && !invite3.IsFromLocal())
					{
						this.RemoveInvite(invite3.id);
						if (this.OnInviteAccepted != null)
						{
							this.OnInviteAccepted(invite3);
						}
						if (this.OnInviteRemoved != null)
						{
							this.OnInviteRemoved(invite3);
						}
					}
					else
					{
						this.AddInvite(payload as Hashtable);
						if (this.OnInviteAccepted != null)
						{
							this.OnInviteAccepted(invite3);
						}
					}
				}
				break;
			}
			case "reject":
			{
				Invite invite4 = new Invite(payload as Hashtable);
				if (this.GetInvite(invite4.id) != null)
				{
					if (invite4.IsFulfilled() && !invite4.IsFromLocal())
					{
						this.RemoveInvite(invite4.id);
						if (this.OnInviteRejected != null)
						{
							this.OnInviteRejected(invite4);
						}
						if (this.OnInviteRemoved != null)
						{
							this.OnInviteRemoved(invite4);
						}
					}
					else
					{
						this.AddInvite(payload as Hashtable);
						if (this.OnInviteRejected != null)
						{
							this.OnInviteRejected(invite4);
						}
					}
				}
				break;
			}
			case "remove":
			{
				Invite invite5 = new Invite(payload as Hashtable);
				bool flag = this.RemoveInvite(invite5.id);
				if (flag && this.OnInviteRemoved != null)
				{
					this.OnInviteRemoved(invite5);
				}
				break;
			}
			case "remove-target":
			{
				string inviteId = Dot.String("_id", payload, string.Empty);
				Id id = new Id(Dot.Find("target", payload));
				Invite invite6 = this.GetInvite(inviteId);
				if (invite6 != null)
				{
					if (id == Hub.Instance.LoginManager.LocalUserId)
					{
						this.RemoveInvite(invite6.id);
						if (this.OnInviteRemoved != null)
						{
							this.OnInviteRemoved(invite6);
						}
					}
					else
					{
						invite6.RemoveTarget(id);
						if (this.OnInviteUpdated != null)
						{
							this.OnInviteUpdated(invite6);
						}
					}
				}
				break;
			}
			case "updated":
			{
				Invite invite7 = new Invite(payload as Hashtable);
				if (this.GetInvite(invite7.id) != null)
				{
					this.AddInvite(payload as Hashtable);
					if (this.OnInviteUpdated != null)
					{
						this.OnInviteUpdated(invite7);
					}
				}
				break;
			}
			case "privacy-changed":
			{
				Hashtable hashtable = payload as Hashtable;
				if (hashtable != null)
				{
					foreach (object obj in hashtable.Keys)
					{
						string key = (string)obj;
						if (this.privacySettings == null)
						{
							this.privacySettings = new Dictionary<string, bool>();
						}
						this.privacySettings[key] = (bool)hashtable[key];
					}
				}
				break;
			}
			}
		}

		// Token: 0x04001644 RID: 5700
		private InvitesAPI _api;

		// Token: 0x04001645 RID: 5701
		private bool triggerRefresh;

		// Token: 0x04001646 RID: 5702
		private int InvitesMinRefreshInterval = 300;

		// Token: 0x04001647 RID: 5703
		private int LastRefresh = -1;

		// Token: 0x04001648 RID: 5704
		public Dictionary<string, bool> privacySettings;

		// Token: 0x04001649 RID: 5705
		public InvitesManager.InviteInfoDel OnInviteAccepted;

		// Token: 0x0400164A RID: 5706
		public InvitesManager.InviteInfoDel OnInviteRejected;

		// Token: 0x0400164B RID: 5707
		public InvitesManager.InviteInfoDel OnInviteRemoved;

		// Token: 0x0400164C RID: 5708
		public InvitesManager.InviteInfoDel OnInviteUpdated;

		// Token: 0x0400164D RID: 5709
		public InvitesManager.InviteInfoDel OnInviteAdded;

		// Token: 0x0400164E RID: 5710
		public InvitesManager.InviteDbDel OnInvitesRefreshed;

		// Token: 0x02000928 RID: 2344
		// (Invoke) Token: 0x06003C71 RID: 15473
		public delegate void InviteInfoDel(Invite invite);

		// Token: 0x02000929 RID: 2345
		// (Invoke) Token: 0x06003C75 RID: 15477
		public delegate void InviteDbDel(InvitesManager db);
	}
}
