using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000525 RID: 1317
	public class FactionsManager : SubSystem
	{
		// Token: 0x06002285 RID: 8837 RVA: 0x0008CBDC File Offset: 0x0008ADDC
		public override void Initialize(Config config)
		{
			this.Api = new FactionsAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x06002286 RID: 8838 RVA: 0x0008CBF4 File Offset: 0x0008ADF4
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06002287 RID: 8839 RVA: 0x0008CC00 File Offset: 0x0008AE00
		public override void Disconnect(bool isLogout)
		{
			this.FactionsData = new FactionsData(null);
			this.Factions.Clear();
			this.UserFactionDict = new UserFactionDict();
			this._preLoginDataComplete = false;
		}

		// Token: 0x06002288 RID: 8840 RVA: 0x0008CC2C File Offset: 0x0008AE2C
		public override void PreLoginData(Hashtable data)
		{
			Hashtable hashtable = Dot.Object("factions", data, null);
			if (hashtable == null)
			{
				this.HandleFactionUIClosed(false);
				return;
			}
			this.OnData(hashtable);
			int factionPreSelectEnd = this.GetFactionPreSelectEnd(Time.Now);
			if (!this.FactionsData.PreLoginUIPrompt || factionPreSelectEnd > Time.Now)
			{
				this.HandleFactionUIClosed(false);
				return;
			}
			this.DisplayFactionUISelection();
		}

		// Token: 0x06002289 RID: 8841 RVA: 0x0008CC90 File Offset: 0x0008AE90
		public override bool IsPreLoginDataComplete()
		{
			return this._preLoginDataComplete;
		}

		// Token: 0x0600228A RID: 8842 RVA: 0x0008CC98 File Offset: 0x0008AE98
		public string BuildImagePath(string image, bool isS3)
		{
			if (!isS3)
			{
				return image;
			}
			return Uri.Combine(this._cdn, image);
		}

		// Token: 0x0600228B RID: 8843 RVA: 0x0008CCBC File Offset: 0x0008AEBC
		private void OnData(Hashtable data)
		{
			this._cdn = Dot.String("cdn", data, string.Empty);
			Hashtable hashtable = Dot.Object("data", data, null);
			if (hashtable != null)
			{
				this.FactionsData = new FactionsData(hashtable);
			}
			Hashtable hashtable2 = Dot.Object("factions", data, null);
			if (hashtable2 != null)
			{
				foreach (object obj in hashtable2)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					Faction value = new Faction(dictionaryEntry.Value as Hashtable);
					string key = dictionaryEntry.Key as string;
					this.Factions[key] = value;
				}
			}
			Hashtable hashtable3 = Dot.Object("userFaction", data, null);
			if (hashtable3 != null)
			{
				UserFaction value2 = new UserFaction(hashtable3);
				this.UserFactionDict[base.Hub.LoginManager.LocalUserId] = value2;
			}
		}

		// Token: 0x0600228C RID: 8844 RVA: 0x0008CDD8 File Offset: 0x0008AFD8
		public int GetFactionExpiry(int timestamp)
		{
			if (this.FactionsData == null)
			{
				return -1;
			}
			int startDate = this.FactionsData.StartDate;
			int num = (timestamp <= startDate) ? 0 : (timestamp - startDate);
			int num2 = (int)Mathf.Floor((float)(num / this.FactionsData.ResetInterval));
			int num3 = startDate + this.FactionsData.ResetInterval * num2;
			int num4 = num3 + this.FactionsData.ResetInterval;
			if (this.FactionsData.EndDate != 0 && num4 > this.FactionsData.EndDate)
			{
				num4 = this.FactionsData.EndDate;
			}
			return num4;
		}

		// Token: 0x0600228D RID: 8845 RVA: 0x0008CE74 File Offset: 0x0008B074
		public int GetFactionIntervalStart(int timestamp)
		{
			int factionExpiry = this.GetFactionExpiry(timestamp);
			if (factionExpiry == -1)
			{
				return factionExpiry;
			}
			if (this.FactionsData == null || this.FactionsData.PreSelectDuration < 0)
			{
				return -1;
			}
			return factionExpiry - this.FactionsData.ResetInterval;
		}

		// Token: 0x0600228E RID: 8846 RVA: 0x0008CEC0 File Offset: 0x0008B0C0
		public int GetFactionPreSelectEnd(int timestamp)
		{
			int factionIntervalStart = this.GetFactionIntervalStart(timestamp);
			if (factionIntervalStart == -1)
			{
				return factionIntervalStart;
			}
			return factionIntervalStart + this.FactionsData.PreSelectDuration;
		}

		// Token: 0x0600228F RID: 8847 RVA: 0x0008CEF0 File Offset: 0x0008B0F0
		public int GetFactionGrace(int timestamp)
		{
			int factionExpiry = this.GetFactionExpiry(timestamp);
			if (factionExpiry == -1)
			{
				return factionExpiry;
			}
			if (this.FactionsData == null || this.FactionsData.GraceDuration <= 0)
			{
				return factionExpiry;
			}
			return factionExpiry - this.FactionsData.GraceDuration;
		}

		// Token: 0x06002290 RID: 8848 RVA: 0x0008CF3C File Offset: 0x0008B13C
		public bool IsIntervalInGrace(int timestamp)
		{
			int factionGrace = this.GetFactionGrace(timestamp);
			return factionGrace != -1 && Time.Now > factionGrace;
		}

		// Token: 0x06002291 RID: 8849 RVA: 0x0008CF64 File Offset: 0x0008B164
		public bool IsUserFactionExpired(UserFaction userFaction)
		{
			int factionExpiry = this.GetFactionExpiry(userFaction.SelectTime);
			return factionExpiry != -1 && factionExpiry < Time.Now;
		}

		// Token: 0x06002292 RID: 8850 RVA: 0x0008CF90 File Offset: 0x0008B190
		public UserFaction GetUserFaction(Id uid)
		{
			return this.GetUserFaction(uid, true);
		}

		// Token: 0x06002293 RID: 8851 RVA: 0x0008CF9C File Offset: 0x0008B19C
		private UserFaction GetUserFaction(Id uid, bool checkExpired)
		{
			if (this.FactionsData == null || !this.FactionsData.Enabled)
			{
				return null;
			}
			if (this.FactionsData.MinLevel > 0 && this.FactionsData.MinLevel > Hub.Instance.LoginManager.LocalUser.Level)
			{
				return null;
			}
			if (this.FactionsData == null || !this.FactionsData.Enabled)
			{
				return null;
			}
			UserFaction userFaction = null;
			this.UserFactionDict.TryGetValue(uid, out userFaction);
			if (userFaction == null || string.IsNullOrEmpty(userFaction.FactionId))
			{
				return null;
			}
			if (checkExpired && this.IsUserFactionExpired(userFaction))
			{
				return null;
			}
			return userFaction;
		}

		// Token: 0x06002294 RID: 8852 RVA: 0x0008D058 File Offset: 0x0008B258
		public void AddUserFaction(Id uid, Hashtable data)
		{
			Hashtable data2 = Dot.Object("faction", data, null);
			UserFaction value = new UserFaction(data2);
			this.UserFactionDict[uid] = value;
		}

		// Token: 0x06002295 RID: 8853 RVA: 0x0008D088 File Offset: 0x0008B288
		public void SelectFaction(string factionId, Action<string, UserFaction, List<RedeemerItem>> cb)
		{
			this.Api.SelectFaction(factionId, delegate(string err, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(err, null, new List<RedeemerItem>());
					return;
				}
				Hashtable data2 = Dot.Object("userFaction", data, Dot.EmptyObject);
				UserFaction userFaction = new UserFaction(data2);
				this.UserFactionDict[this.Hub.LoginManager.LocalUserId] = userFaction;
				List<RedeemerItem> obj = Dot.List<RedeemerItem>("redeemers", data, new List<RedeemerItem>(), false);
				cb(err, userFaction, obj);
			});
		}

		// Token: 0x06002296 RID: 8854 RVA: 0x0008D0C4 File Offset: 0x0008B2C4
		public EUserFactionState GetUserFactionState()
		{
			if (this.FactionsData == null || !this.FactionsData.Enabled || (this.FactionsData.EndDate > 0 && this.FactionsData.EndDate < Time.Now))
			{
				return EUserFactionState.DISABLED;
			}
			bool flag = this.IsIntervalInGrace(Time.Now);
			UserFaction userFaction = this.GetUserFaction(base.Hub.LoginManager.LocalUserId, false);
			if (userFaction == null)
			{
				if (flag)
				{
					return EUserFactionState.GRACE;
				}
				return EUserFactionState.NONE;
			}
			else if (this.IsUserFactionExpired(userFaction))
			{
				if (flag)
				{
					return EUserFactionState.GRACE;
				}
				return EUserFactionState.EXPIRED;
			}
			else
			{
				if (userFaction.Pending)
				{
					return EUserFactionState.PENDING;
				}
				return EUserFactionState.ACTIVE;
			}
		}

		// Token: 0x06002297 RID: 8855 RVA: 0x0008D16C File Offset: 0x0008B36C
		public void DisplayFactionUISelection()
		{
			if (this.FactionUIPopupCallback == null)
			{
				this.HandleFactionUIClosed(false);
				return;
			}
			if (this.FactionsData == null || !this.FactionsData.Enabled || (this.FactionsData.StartDate > 0 && this.FactionsData.StartDate > Time.Now) || (this.FactionsData.EndDate > 0 && this.FactionsData.EndDate < Time.Now))
			{
				this.HandleFactionUIClosed(false);
				return;
			}
			UserFaction userFaction = this.GetUserFaction(base.Hub.LoginManager.LocalUserId);
			if (userFaction != null)
			{
				this.HandleFactionUIClosed(false);
				return;
			}
			this.FactionUIPopupCallback(new Action<bool>(this.HandleFactionUIClosed));
		}

		// Token: 0x06002298 RID: 8856 RVA: 0x0008D238 File Offset: 0x0008B438
		public void HandleFactionUIClosed(bool factionChanged)
		{
			if (!this._preLoginDataComplete)
			{
				this._preLoginDataComplete = true;
				return;
			}
			if (factionChanged)
			{
				int factionPreSelectEnd = this.GetFactionPreSelectEnd(Time.Now);
				if (this.FactionsData.ReLogin && factionPreSelectEnd < Time.Now)
				{
					Hub.Instance.Disconnect(false);
				}
			}
		}

		// Token: 0x040015D5 RID: 5589
		public Action<Action<bool>> FactionUIPopupCallback;

		// Token: 0x040015D6 RID: 5590
		private bool _preLoginDataComplete;

		// Token: 0x040015D7 RID: 5591
		private string _cdn;

		// Token: 0x040015D8 RID: 5592
		private FactionsAPI Api;

		// Token: 0x040015D9 RID: 5593
		private UserFactionDict UserFactionDict = new UserFactionDict();

		// Token: 0x040015DA RID: 5594
		public FactionsData FactionsData = new FactionsData(null);

		// Token: 0x040015DB RID: 5595
		public Dictionary<string, Faction> Factions = new Dictionary<string, Faction>();
	}
}
