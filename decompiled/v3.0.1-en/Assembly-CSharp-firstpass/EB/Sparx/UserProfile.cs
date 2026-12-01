using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020005CF RID: 1487
	public class UserProfile
	{
		// Token: 0x060028EB RID: 10475 RVA: 0x000A6C58 File Offset: 0x000A4E58
		public UserProfile(Hashtable data, bool abbrivated = false)
		{
			this.ParseData(data, abbrivated);
		}

		// Token: 0x060028EC RID: 10476 RVA: 0x000A6C68 File Offset: 0x000A4E68
		public void ParseData(Hashtable data, bool abbrivated = false)
		{
			this.entitlements = new Dictionary<string, bool>();
			this.gameIntStats = new Dictionary<string, int>();
			this.gameFloatStats = new Dictionary<string, float>();
			this.gameStringStats = new Dictionary<string, string>();
			this.gameJSONStats = new Dictionary<string, Hashtable>();
			if (data != null)
			{
				this.uid = new Id(Dot.Find("uid", data));
				this.aid = new Id(Dot.Find("aid", data));
				this.name = Dot.String("name", data, string.Empty);
				this.tag = Dot.String("tag", data, string.Empty);
				this.lastLogin = Dot.Integer("time_last", data, 0);
				this.locale = Dot.String("locale", data, string.Empty);
				this.language = Dot.String("lang", data, string.Empty);
				this.title = Dot.String("title", data, string.Empty);
				Hashtable hashtable = Dot.Object("alliance", data, null);
				this.alliance = ((hashtable == null) ? null : new Alliance(hashtable));
				Hashtable hashtable2 = Dot.Object("levelrewards", data, null);
				this.levelRewards = ((hashtable2 == null) ? null : new LevelRewardsStatus(hashtable2));
				Hashtable hashtable3 = Dot.Object("res", data, null);
				this.resources = ((hashtable3 == null) ? null : new ResourcesStatus(hashtable3));
				Hashtable hashtable4 = Dot.Object("ent", data, null);
				if (hashtable4 != null)
				{
					foreach (object obj in hashtable4)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						this.entitlements[dictionaryEntry.Key.ToString()] = (bool)dictionaryEntry.Value;
					}
				}
				Hashtable hashtable5 = Dot.Object("gamestats", data, new Hashtable());
				foreach (object obj2 in hashtable5)
				{
					DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
					string id = dictionaryEntry2.Key.ToString();
					string text = string.Empty;
					StatObject statObject = Hub.Instance.StatsManager.GetStatObject(id);
					if (statObject != null)
					{
						text = statObject.DataType;
					}
					string text2 = text;
					switch (text2)
					{
					case "float":
					{
						float value = 0f;
						if (dictionaryEntry2.Value != null)
						{
							value = (float)((double)dictionaryEntry2.Value);
						}
						this.gameFloatStats[dictionaryEntry2.Key.ToString()] = value;
						continue;
					}
					case "string":
					{
						string value2 = string.Empty;
						if (dictionaryEntry2.Value != null)
						{
							value2 = (string)dictionaryEntry2.Value;
						}
						this.gameStringStats[dictionaryEntry2.Key.ToString()] = value2;
						continue;
					}
					case "json":
					{
						Hashtable value3 = dictionaryEntry2.Value as Hashtable;
						this.gameJSONStats[dictionaryEntry2.Key.ToString()] = value3;
						continue;
					}
					}
					try
					{
						int value4 = 0;
						if (dictionaryEntry2.Value != null)
						{
							value4 = (int)((double)dictionaryEntry2.Value);
						}
						this.gameIntStats[dictionaryEntry2.Key.ToString()] = value4;
					}
					catch
					{
					}
				}
				if (!this.IsLocal())
				{
					Hub.Instance.BuffsManager.AddUserBuffs(this.uid, data);
					Hub.Instance.FactionsManager.AddUserFaction(this.uid, data);
				}
				this.gameData = data;
				this.UpdateProfile();
			}
			this._abbrivated = Dot.Bool("_abbrivated", data, abbrivated);
			this._createTime = Dot.Integer("_createTime", data, Time.Now);
		}

		// Token: 0x060028ED RID: 10477 RVA: 0x000A70F4 File Offset: 0x000A52F4
		public bool IsLocal()
		{
			return this.uid == Hub.Instance.LoginManager.LocalUserId;
		}

		// Token: 0x060028EE RID: 10478 RVA: 0x000A711C File Offset: 0x000A531C
		public bool IsValid()
		{
			return this.uid.Valid;
		}

		// Token: 0x060028EF RID: 10479 RVA: 0x000A712C File Offset: 0x000A532C
		public bool IsStale()
		{
			return UserProfileManager.profile_stale_time >= 0 && Time.Now > this._createTime + UserProfileManager.profile_stale_time;
		}

		// Token: 0x060028F0 RID: 10480 RVA: 0x000A715C File Offset: 0x000A535C
		public bool IsAbbrivatedStale()
		{
			return UserProfileManager.abbrivated_profile_stale_time >= 0 && Time.Now > this._createTime + UserProfileManager.abbrivated_profile_stale_time;
		}

		// Token: 0x060028F1 RID: 10481 RVA: 0x000A718C File Offset: 0x000A538C
		public bool IsAbbrivated()
		{
			return this._abbrivated;
		}

		// Token: 0x060028F2 RID: 10482 RVA: 0x000A7194 File Offset: 0x000A5394
		public void UpdateProfile()
		{
			if (!this.IsLocal())
			{
				return;
			}
			this.name = Hub.Instance.LoginManager.LocalUser.Name;
			this.gameIntStats = Hub.Instance.StatsManager.UserIntStats;
			this.gameFloatStats = Hub.Instance.StatsManager.UserFloatStats;
			this.gameStringStats = Hub.Instance.StatsManager.UserStringStats;
			this.gameJSONStats = Hub.Instance.StatsManager.UserJSONStats;
		}

		// Token: 0x060028F3 RID: 10483 RVA: 0x000A721C File Offset: 0x000A541C
		public int GetIntStat(string id, int defaultValue = 0)
		{
			if (this.gameIntStats.ContainsKey(id))
			{
				return this.gameIntStats[id];
			}
			return defaultValue;
		}

		// Token: 0x060028F4 RID: 10484 RVA: 0x000A7248 File Offset: 0x000A5448
		public float GetFloatStat(string id, float defaultValue = 0f)
		{
			if (this.gameFloatStats.ContainsKey(id))
			{
				return this.gameFloatStats[id];
			}
			return defaultValue;
		}

		// Token: 0x060028F5 RID: 10485 RVA: 0x000A7274 File Offset: 0x000A5474
		public string GetStringStat(string id, string defaultValue = "")
		{
			if (this.gameStringStats.ContainsKey(id))
			{
				return this.gameStringStats[id];
			}
			return defaultValue;
		}

		// Token: 0x060028F6 RID: 10486 RVA: 0x000A72A0 File Offset: 0x000A54A0
		public Hashtable GetJSONStat(string id, Hashtable defaultValue = null)
		{
			if (this.gameJSONStats.ContainsKey(id))
			{
				return this.gameJSONStats[id];
			}
			return defaultValue;
		}

		// Token: 0x060028F7 RID: 10487 RVA: 0x000A72CC File Offset: 0x000A54CC
		public string GetLocalizedTitle()
		{
			if (this.title == string.Empty)
			{
				return this.title;
			}
			UserTitle title = Hub.Instance.UserTitleManager.GetTitle(this.title);
			return (title == null) ? this.title : title.localized;
		}

		// Token: 0x060028F8 RID: 10488 RVA: 0x000A7324 File Offset: 0x000A5524
		public void UpdateAllianceData(Id new_aid, string new_tag, Alliance new_alliance)
		{
			this.aid = new_aid;
			this.tag = new_tag;
			this.alliance = new_alliance;
		}

		// Token: 0x060028F9 RID: 10489 RVA: 0x000A733C File Offset: 0x000A553C
		public int CompareTo(UserProfile other)
		{
			return (this._createTime >= other._createTime) ? 1 : -1;
		}

		// Token: 0x060028FA RID: 10490 RVA: 0x000A7358 File Offset: 0x000A5558
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				"uid=",
				this.uid.ToString(),
				" name=",
				this.name,
				" aid=",
				this.aid.ToString(),
				" _abbrivated=",
				this._abbrivated
			});
		}

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x060028FB RID: 10491 RVA: 0x000A73C4 File Offset: 0x000A55C4
		// (set) Token: 0x060028FC RID: 10492 RVA: 0x000A73CC File Offset: 0x000A55CC
		public Id uid { get; private set; }

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x060028FD RID: 10493 RVA: 0x000A73D8 File Offset: 0x000A55D8
		// (set) Token: 0x060028FE RID: 10494 RVA: 0x000A73E0 File Offset: 0x000A55E0
		public Id aid { get; private set; }

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x060028FF RID: 10495 RVA: 0x000A73EC File Offset: 0x000A55EC
		// (set) Token: 0x06002900 RID: 10496 RVA: 0x000A73F4 File Offset: 0x000A55F4
		public string name { get; private set; }

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06002901 RID: 10497 RVA: 0x000A7400 File Offset: 0x000A5600
		// (set) Token: 0x06002902 RID: 10498 RVA: 0x000A7408 File Offset: 0x000A5608
		public string tag { get; private set; }

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06002903 RID: 10499 RVA: 0x000A7414 File Offset: 0x000A5614
		// (set) Token: 0x06002904 RID: 10500 RVA: 0x000A741C File Offset: 0x000A561C
		public string locale { get; private set; }

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06002905 RID: 10501 RVA: 0x000A7428 File Offset: 0x000A5628
		// (set) Token: 0x06002906 RID: 10502 RVA: 0x000A7430 File Offset: 0x000A5630
		public string language { get; private set; }

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x06002907 RID: 10503 RVA: 0x000A743C File Offset: 0x000A563C
		// (set) Token: 0x06002908 RID: 10504 RVA: 0x000A7444 File Offset: 0x000A5644
		public string title { get; private set; }

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x06002909 RID: 10505 RVA: 0x000A7450 File Offset: 0x000A5650
		// (set) Token: 0x0600290A RID: 10506 RVA: 0x000A7458 File Offset: 0x000A5658
		public Dictionary<string, bool> entitlements { get; private set; }

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x0600290B RID: 10507 RVA: 0x000A7464 File Offset: 0x000A5664
		// (set) Token: 0x0600290C RID: 10508 RVA: 0x000A746C File Offset: 0x000A566C
		public int lastLogin { get; private set; }

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x0600290D RID: 10509 RVA: 0x000A7478 File Offset: 0x000A5678
		// (set) Token: 0x0600290E RID: 10510 RVA: 0x000A7480 File Offset: 0x000A5680
		public Alliance alliance { get; private set; }

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x0600290F RID: 10511 RVA: 0x000A748C File Offset: 0x000A568C
		// (set) Token: 0x06002910 RID: 10512 RVA: 0x000A7494 File Offset: 0x000A5694
		public LevelRewardsStatus levelRewards { get; private set; }

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06002911 RID: 10513 RVA: 0x000A74A0 File Offset: 0x000A56A0
		// (set) Token: 0x06002912 RID: 10514 RVA: 0x000A74A8 File Offset: 0x000A56A8
		public ResourcesStatus resources { get; private set; }

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x06002913 RID: 10515 RVA: 0x000A74B4 File Offset: 0x000A56B4
		// (set) Token: 0x06002914 RID: 10516 RVA: 0x000A74BC File Offset: 0x000A56BC
		public Dictionary<string, int> gameIntStats { get; private set; }

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06002915 RID: 10517 RVA: 0x000A74C8 File Offset: 0x000A56C8
		// (set) Token: 0x06002916 RID: 10518 RVA: 0x000A74D0 File Offset: 0x000A56D0
		public Dictionary<string, float> gameFloatStats { get; private set; }

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06002917 RID: 10519 RVA: 0x000A74DC File Offset: 0x000A56DC
		// (set) Token: 0x06002918 RID: 10520 RVA: 0x000A74E4 File Offset: 0x000A56E4
		public Dictionary<string, string> gameStringStats { get; private set; }

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06002919 RID: 10521 RVA: 0x000A74F0 File Offset: 0x000A56F0
		// (set) Token: 0x0600291A RID: 10522 RVA: 0x000A74F8 File Offset: 0x000A56F8
		public Dictionary<string, Hashtable> gameJSONStats { get; private set; }

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x0600291B RID: 10523 RVA: 0x000A7504 File Offset: 0x000A5704
		// (set) Token: 0x0600291C RID: 10524 RVA: 0x000A750C File Offset: 0x000A570C
		public Hashtable gameData { get; private set; }

		// Token: 0x04001914 RID: 6420
		public int _createTime;

		// Token: 0x04001915 RID: 6421
		public bool _abbrivated;
	}
}
