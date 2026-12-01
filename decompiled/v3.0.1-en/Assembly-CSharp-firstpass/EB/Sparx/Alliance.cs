using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020004F7 RID: 1271
	public class Alliance
	{
		// Token: 0x060020C6 RID: 8390 RVA: 0x00084E5C File Offset: 0x0008305C
		public Alliance(Hashtable data)
		{
			this.Parse(data);
		}

		// Token: 0x060020C7 RID: 8391 RVA: 0x00084E6C File Offset: 0x0008306C
		public void Parse(Hashtable data)
		{
			this.members = new List<AllianceMember>();
			this.aid = new Id(Dot.Find("uid", data));
			this.name = Dot.String("name", data, string.Empty);
			this.tag = Dot.String("tag", data, string.Empty);
			this.msg = Dot.String("msg", data, string.Empty);
			this.language = Dot.String("lang", data, string.Empty);
			this.locale = Dot.String("locale", data, string.Empty);
			this.localizedCountry = Dot.String("localizedCountry", data, string.Empty);
			this.creationTime = Dot.Integer("time_join", data, 0);
			this.pubType = Dot.String("pubType", data, string.Empty);
			this.data = Dot.Object("data", data, Dot.EmptyObject);
			this.numMembers = Dot.Integer("count", data, 0);
			ArrayList data2 = Dot.Array("members", data, null);
			this.AddMembers(data2);
			this.kickedMembers = new List<string>();
			Hashtable hashtable = Dot.Object("kickedMembers", data, Dot.EmptyObject);
			foreach (object obj in hashtable.Keys)
			{
				string text = obj as string;
				if (text != null)
				{
					this.kickedMembers.Add(text);
				}
			}
			this.isUserBanned = Dot.Bool("isUserBanned", data, false);
			this.stats = new Dictionary<string, AllianceStatValue>();
			Hashtable hashtable2 = Dot.Object("gamestats", data, null);
			if (hashtable2 != null)
			{
				foreach (object obj2 in hashtable2)
				{
					string key = ((DictionaryEntry)obj2).Key as string;
					this.stats[key] = new AllianceStatValue(hashtable2, key);
				}
			}
			Hashtable data3 = Dot.Object("res", data, null);
			this.resourcesStatus = new ResourcesStatus(data3);
		}

		// Token: 0x060020C8 RID: 8392 RVA: 0x000850E0 File Offset: 0x000832E0
		public static bool IsValid(Hashtable data)
		{
			return data != null && Dot.Find("uid", data) != null && !(Dot.String("tag", data, string.Empty) == string.Empty);
		}

		// Token: 0x060020C9 RID: 8393 RVA: 0x0008512C File Offset: 0x0008332C
		public bool IsPublic()
		{
			AlliancePubType alliancePubType = null;
			return Hub.Instance.AlliancesManager.DB == null || Hub.Instance.AlliancesManager.DB.config == null || Hub.Instance.AlliancesManager.DB.config.pubTypes == null || !Hub.Instance.AlliancesManager.DB.config.pubTypes.TryGetValue(this.pubType, out alliancePubType) || alliancePubType.isPublic;
		}

		// Token: 0x060020CA RID: 8394 RVA: 0x000851BC File Offset: 0x000833BC
		public bool AllowsRequests()
		{
			AlliancePubType alliancePubType = null;
			return Hub.Instance.AlliancesManager.DB == null || Hub.Instance.AlliancesManager.DB.config == null || Hub.Instance.AlliancesManager.DB.config.pubTypes == null || !Hub.Instance.AlliancesManager.DB.config.pubTypes.TryGetValue(this.pubType, out alliancePubType) || alliancePubType.allowRequests;
		}

		// Token: 0x060020CB RID: 8395 RVA: 0x0008524C File Offset: 0x0008344C
		public void AddExistingMembers(List<AllianceMember> existingMembers)
		{
			if (this.members != null)
			{
				this.members = existingMembers;
			}
		}

		// Token: 0x060020CC RID: 8396 RVA: 0x00085260 File Offset: 0x00083460
		public void AddMembers(ArrayList data)
		{
			if (data != null)
			{
				for (int i = 0; i < data.Count; i++)
				{
					this.AddMember(data[i] as Hashtable);
				}
			}
		}

		// Token: 0x060020CD RID: 8397 RVA: 0x000852A0 File Offset: 0x000834A0
		public AllianceMember AddMember(Hashtable data)
		{
			if (data != null)
			{
				AllianceMember allianceMember = new AllianceMember(data);
				this.members.Add(allianceMember);
				return allianceMember;
			}
			return null;
		}

		// Token: 0x060020CE RID: 8398 RVA: 0x000852CC File Offset: 0x000834CC
		public AllianceMember UpdateMember(Id uid, Hashtable data)
		{
			for (int i = 0; i < this.members.Count; i++)
			{
				if (this.members[i].uid == uid)
				{
					this.members[i].ParseData(data);
					return this.members[i];
				}
			}
			return null;
		}

		// Token: 0x060020CF RID: 8399 RVA: 0x00085334 File Offset: 0x00083534
		public AllianceMember RemoveMember(Id uid)
		{
			for (int i = 0; i < this.members.Count; i++)
			{
				if (this.members[i].uid == uid)
				{
					AllianceMember result = this.members[i];
					this.members.Remove(this.members[i]);
					return result;
				}
			}
			return null;
		}

		// Token: 0x060020D0 RID: 8400 RVA: 0x000853A4 File Offset: 0x000835A4
		public AllianceMember GetLocalMember()
		{
			for (int i = 0; i < this.members.Count; i++)
			{
				if (this.members[i].IsLocal())
				{
					return this.members[i];
				}
			}
			return null;
		}

		// Token: 0x060020D1 RID: 8401 RVA: 0x000853F4 File Offset: 0x000835F4
		public string GetChatRoomName()
		{
			if (this.GetLocalMember() != null)
			{
				return this.aid.ToString();
			}
			return string.Empty;
		}

		// Token: 0x060020D2 RID: 8402 RVA: 0x00085414 File Offset: 0x00083614
		public string GetActivityRoomName()
		{
			if (this.GetLocalMember() != null)
			{
				return this.aid.ToString() + "a";
			}
			return string.Empty;
		}

		// Token: 0x060020D3 RID: 8403 RVA: 0x00085448 File Offset: 0x00083648
		public int GetAverageStatInt(string id, int minContributorLevel = 1)
		{
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < this.members.Count; i++)
			{
				if (this.members[i].stats.ContainsKey(id) && this.members[i].GetLevel() >= minContributorLevel)
				{
					num += this.members[i].stats[id].intValue;
					num2++;
				}
			}
			return (num2 <= 0) ? 0 : (num / num2);
		}

		// Token: 0x060020D4 RID: 8404 RVA: 0x000854DC File Offset: 0x000836DC
		public int GetAggregateStatInt(string id, int minContributorLevel = 1)
		{
			int num = 0;
			for (int i = 0; i < this.members.Count; i++)
			{
				if (this.members[i].stats.ContainsKey(id) && this.members[i].GetLevel() >= minContributorLevel)
				{
					num += this.members[i].stats[id].intValue;
				}
			}
			return num;
		}

		// Token: 0x060020D5 RID: 8405 RVA: 0x0008555C File Offset: 0x0008375C
		public float GetAggregateStatFloat(string id, int minContributorLevel = 1)
		{
			float num = 0f;
			for (int i = 0; i < this.members.Count; i++)
			{
				if (this.members[i].stats.ContainsKey(id) && this.members[i].GetLevel() >= minContributorLevel)
				{
					num += this.members[i].stats[id].floatValue;
				}
			}
			return num;
		}

		// Token: 0x060020D6 RID: 8406 RVA: 0x000855E0 File Offset: 0x000837E0
		public int GetMemberCount(int minLevel = 1, string withStat = "")
		{
			int num = 0;
			for (int i = 0; i < this.members.Count; i++)
			{
				if (this.members[i].GetLevel() >= minLevel && (withStat == string.Empty || this.members[i].stats.ContainsKey(withStat)))
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x060020D7 RID: 8407 RVA: 0x00085654 File Offset: 0x00083854
		// (set) Token: 0x060020D8 RID: 8408 RVA: 0x0008565C File Offset: 0x0008385C
		public Id aid { get; private set; }

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x060020D9 RID: 8409 RVA: 0x00085668 File Offset: 0x00083868
		// (set) Token: 0x060020DA RID: 8410 RVA: 0x00085670 File Offset: 0x00083870
		public string name { get; private set; }

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x060020DB RID: 8411 RVA: 0x0008567C File Offset: 0x0008387C
		// (set) Token: 0x060020DC RID: 8412 RVA: 0x00085684 File Offset: 0x00083884
		public string tag { get; private set; }

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x060020DD RID: 8413 RVA: 0x00085690 File Offset: 0x00083890
		// (set) Token: 0x060020DE RID: 8414 RVA: 0x00085698 File Offset: 0x00083898
		public string msg { get; private set; }

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x060020DF RID: 8415 RVA: 0x000856A4 File Offset: 0x000838A4
		// (set) Token: 0x060020E0 RID: 8416 RVA: 0x000856AC File Offset: 0x000838AC
		public string language { get; private set; }

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x060020E1 RID: 8417 RVA: 0x000856B8 File Offset: 0x000838B8
		// (set) Token: 0x060020E2 RID: 8418 RVA: 0x000856C0 File Offset: 0x000838C0
		public string locale { get; private set; }

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x060020E3 RID: 8419 RVA: 0x000856CC File Offset: 0x000838CC
		// (set) Token: 0x060020E4 RID: 8420 RVA: 0x000856D4 File Offset: 0x000838D4
		public string localizedCountry { get; private set; }

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x060020E5 RID: 8421 RVA: 0x000856E0 File Offset: 0x000838E0
		// (set) Token: 0x060020E6 RID: 8422 RVA: 0x000856E8 File Offset: 0x000838E8
		public string pubType { get; private set; }

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x060020E7 RID: 8423 RVA: 0x000856F4 File Offset: 0x000838F4
		// (set) Token: 0x060020E8 RID: 8424 RVA: 0x000856FC File Offset: 0x000838FC
		public Hashtable data { get; private set; }

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x060020E9 RID: 8425 RVA: 0x00085708 File Offset: 0x00083908
		// (set) Token: 0x060020EA RID: 8426 RVA: 0x00085710 File Offset: 0x00083910
		public int creationTime { get; private set; }

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x060020EB RID: 8427 RVA: 0x0008571C File Offset: 0x0008391C
		// (set) Token: 0x060020EC RID: 8428 RVA: 0x00085724 File Offset: 0x00083924
		public ResourcesStatus resourcesStatus { get; private set; }

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x060020ED RID: 8429 RVA: 0x00085730 File Offset: 0x00083930
		// (set) Token: 0x060020EE RID: 8430 RVA: 0x00085738 File Offset: 0x00083938
		public int numMembers { get; private set; }

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x060020EF RID: 8431 RVA: 0x00085744 File Offset: 0x00083944
		// (set) Token: 0x060020F0 RID: 8432 RVA: 0x0008574C File Offset: 0x0008394C
		public List<AllianceMember> members { get; private set; }

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x060020F1 RID: 8433 RVA: 0x00085758 File Offset: 0x00083958
		// (set) Token: 0x060020F2 RID: 8434 RVA: 0x00085760 File Offset: 0x00083960
		public List<string> kickedMembers { get; private set; }

		// Token: 0x040014E7 RID: 5351
		public Dictionary<string, AllianceStatValue> stats;

		// Token: 0x040014E8 RID: 5352
		public bool isUserBanned;
	}
}
