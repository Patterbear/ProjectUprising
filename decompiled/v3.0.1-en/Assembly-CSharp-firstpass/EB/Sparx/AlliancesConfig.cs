using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020004F4 RID: 1268
	public class AlliancesConfig
	{
		// Token: 0x0600207E RID: 8318 RVA: 0x00084410 File Offset: 0x00082610
		public AlliancesConfig()
		{
		}

		// Token: 0x0600207F RID: 8319 RVA: 0x00084418 File Offset: 0x00082618
		public AlliancesConfig(Hashtable data, Hashtable setData)
		{
			this.Initialize(data, setData);
		}

		// Token: 0x06002080 RID: 8320 RVA: 0x00084428 File Offset: 0x00082628
		public void Initialize(Hashtable data, Hashtable setData)
		{
			this.gamestore_create_join_cost = Dot.Bool("gamestore_create_join_cost", data, false);
			this.membership_max = Dot.Integer("membership_max", data, 1);
			this.name_min_len = Dot.Integer("name_min_len", data, 0);
			this.tag_min_len = Dot.Integer("tag_min_len", data, 0);
			this.msg_min_len = Dot.Integer("msg_min_len", data, 0);
			this.name_max_len = Dot.Integer("name_max_len", data, 0);
			this.tag_max_len = Dot.Integer("tag_max_len", data, 0);
			this.msg_max_len = Dot.Integer("msg_max_len", data, 0);
			this.name_min_search_len = Dot.Integer("name_min_search_len", data, this.name_min_len);
			this.tag_min_search_len = Dot.Integer("tag_min_search_len", data, this.tag_min_len);
			this.tag_case_sensitive = Dot.Bool("tag_case_sensitive", data, false);
			this.allow_switch_alliance_invite = Dot.Bool("allow_switch_alliance_invite", data, false);
			this.ranks = new List<AllianceRank>();
			Hashtable hashtable = Dot.Object("ranks", data, Dot.EmptyObject);
			foreach (object obj in hashtable)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this.ranks.Add(new AllianceRank(dictionaryEntry.Key.ToString(), dictionaryEntry.Value as Hashtable));
			}
			this.createCost = new List<RedeemerItem>();
			this.joinCost = new List<RedeemerItem>();
			this.firstJoinRewards = new List<RedeemerItem>();
			this.pubTypes = new Dictionary<string, AlliancePubType>();
			Hashtable hashtable2 = Dot.Object("pubTypes", data, Dot.EmptyObject);
			foreach (object obj2 in hashtable2)
			{
				DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
				AlliancePubType value = new AlliancePubType(dictionaryEntry2.Value as Hashtable);
				this.pubTypes[dictionaryEntry2.Key.ToString()] = value;
			}
			if (setData != null)
			{
				Hashtable hashtable3 = Dot.Object("pubTypes", setData, null);
				if (hashtable3 != null)
				{
					foreach (object obj3 in hashtable3.Keys)
					{
						string key = (string)obj3;
						string displayText = this.pubTypes[key].displayText;
						string localizedDisplayText = Dot.Loc("loc", hashtable3[key] as Hashtable, displayText);
						this.pubTypes[key].setLocalizedDisplayText(localizedDisplayText);
					}
				}
				Hashtable hashtable4 = Dot.Object("ranks", setData, null);
				if (hashtable4 != null)
				{
					foreach (object obj4 in hashtable4.Keys)
					{
						string text = (string)obj4;
						foreach (AllianceRank allianceRank in this.ranks)
						{
							if (allianceRank.name == text)
							{
								string localizedName = Dot.Loc("loc", hashtable4[text] as Hashtable, allianceRank.localizedName);
								allianceRank.setLocalizedName(localizedName);
							}
						}
					}
				}
				Hashtable hashtable5 = Dot.Object("createCost", setData, null);
				if (hashtable5 != null)
				{
					if (this.gamestore_create_join_cost)
					{
						this.createCostItem = Dot.String("item", hashtable5, string.Empty);
					}
					else
					{
						this.createCost = Dot.List<RedeemerItem>("redeemers", hashtable5, new List<RedeemerItem>(), false);
					}
				}
				Hashtable hashtable6 = Dot.Object("joinCost", setData, null);
				if (hashtable6 != null)
				{
					if (this.gamestore_create_join_cost)
					{
						this.joinCostItem = Dot.String("item", hashtable6, string.Empty);
					}
					else
					{
						this.joinCost = Dot.List<RedeemerItem>("redeemers", hashtable6, new List<RedeemerItem>(), false);
					}
				}
				Hashtable hashtable7 = Dot.Object("firstJoinReward", setData, null);
				if (hashtable7 != null)
				{
					this.firstJoinRewards = Dot.List<RedeemerItem>("redeemers", hashtable7, new List<RedeemerItem>(), false);
				}
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06002081 RID: 8321 RVA: 0x00084910 File Offset: 0x00082B10
		// (set) Token: 0x06002082 RID: 8322 RVA: 0x00084918 File Offset: 0x00082B18
		public bool gamestore_create_join_cost { get; private set; }

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06002083 RID: 8323 RVA: 0x00084924 File Offset: 0x00082B24
		// (set) Token: 0x06002084 RID: 8324 RVA: 0x0008492C File Offset: 0x00082B2C
		public int membership_max { get; private set; }

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06002085 RID: 8325 RVA: 0x00084938 File Offset: 0x00082B38
		// (set) Token: 0x06002086 RID: 8326 RVA: 0x00084940 File Offset: 0x00082B40
		public int name_min_len { get; private set; }

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06002087 RID: 8327 RVA: 0x0008494C File Offset: 0x00082B4C
		// (set) Token: 0x06002088 RID: 8328 RVA: 0x00084954 File Offset: 0x00082B54
		public int name_max_len { get; private set; }

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06002089 RID: 8329 RVA: 0x00084960 File Offset: 0x00082B60
		// (set) Token: 0x0600208A RID: 8330 RVA: 0x00084968 File Offset: 0x00082B68
		public int name_min_search_len { get; private set; }

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x0600208B RID: 8331 RVA: 0x00084974 File Offset: 0x00082B74
		// (set) Token: 0x0600208C RID: 8332 RVA: 0x0008497C File Offset: 0x00082B7C
		public int tag_min_len { get; private set; }

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x0600208D RID: 8333 RVA: 0x00084988 File Offset: 0x00082B88
		// (set) Token: 0x0600208E RID: 8334 RVA: 0x00084990 File Offset: 0x00082B90
		public int tag_max_len { get; private set; }

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x0600208F RID: 8335 RVA: 0x0008499C File Offset: 0x00082B9C
		// (set) Token: 0x06002090 RID: 8336 RVA: 0x000849A4 File Offset: 0x00082BA4
		public int tag_min_search_len { get; private set; }

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06002091 RID: 8337 RVA: 0x000849B0 File Offset: 0x00082BB0
		// (set) Token: 0x06002092 RID: 8338 RVA: 0x000849B8 File Offset: 0x00082BB8
		public int msg_min_len { get; private set; }

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06002093 RID: 8339 RVA: 0x000849C4 File Offset: 0x00082BC4
		// (set) Token: 0x06002094 RID: 8340 RVA: 0x000849CC File Offset: 0x00082BCC
		public int msg_max_len { get; private set; }

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06002095 RID: 8341 RVA: 0x000849D8 File Offset: 0x00082BD8
		// (set) Token: 0x06002096 RID: 8342 RVA: 0x000849E0 File Offset: 0x00082BE0
		public bool tag_case_sensitive { get; private set; }

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06002097 RID: 8343 RVA: 0x000849EC File Offset: 0x00082BEC
		// (set) Token: 0x06002098 RID: 8344 RVA: 0x000849F4 File Offset: 0x00082BF4
		public bool allow_switch_alliance_invite { get; private set; }

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06002099 RID: 8345 RVA: 0x00084A00 File Offset: 0x00082C00
		// (set) Token: 0x0600209A RID: 8346 RVA: 0x00084A08 File Offset: 0x00082C08
		public List<AllianceRank> ranks { get; private set; }

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x0600209B RID: 8347 RVA: 0x00084A14 File Offset: 0x00082C14
		// (set) Token: 0x0600209C RID: 8348 RVA: 0x00084A1C File Offset: 0x00082C1C
		public string createCostItem { get; private set; }

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x0600209D RID: 8349 RVA: 0x00084A28 File Offset: 0x00082C28
		// (set) Token: 0x0600209E RID: 8350 RVA: 0x00084A30 File Offset: 0x00082C30
		public string joinCostItem { get; private set; }

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x0600209F RID: 8351 RVA: 0x00084A3C File Offset: 0x00082C3C
		// (set) Token: 0x060020A0 RID: 8352 RVA: 0x00084A44 File Offset: 0x00082C44
		public List<RedeemerItem> createCost { get; private set; }

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x060020A1 RID: 8353 RVA: 0x00084A50 File Offset: 0x00082C50
		// (set) Token: 0x060020A2 RID: 8354 RVA: 0x00084A58 File Offset: 0x00082C58
		public List<RedeemerItem> joinCost { get; private set; }

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x060020A3 RID: 8355 RVA: 0x00084A64 File Offset: 0x00082C64
		// (set) Token: 0x060020A4 RID: 8356 RVA: 0x00084A6C File Offset: 0x00082C6C
		public List<RedeemerItem> firstJoinRewards { get; private set; }

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x060020A5 RID: 8357 RVA: 0x00084A78 File Offset: 0x00082C78
		// (set) Token: 0x060020A6 RID: 8358 RVA: 0x00084A80 File Offset: 0x00082C80
		public Dictionary<string, AlliancePubType> pubTypes { get; private set; }

		// Token: 0x060020A7 RID: 8359 RVA: 0x00084A8C File Offset: 0x00082C8C
		public List<GameStorePricing> GetCreatePricings()
		{
			if (!this.gamestore_create_join_cost)
			{
				return null;
			}
			if (string.IsNullOrEmpty(this.createCostItem))
			{
				return new List<GameStorePricing>();
			}
			GameStoreItem item = Hub.Instance.GameStoreManager.GetItem(this.createCostItem);
			if (item == null)
			{
				return new List<GameStorePricing>();
			}
			return item.Pricings;
		}

		// Token: 0x060020A8 RID: 8360 RVA: 0x00084AE4 File Offset: 0x00082CE4
		public List<GameStorePricing> GetJoinPricings()
		{
			if (!this.gamestore_create_join_cost)
			{
				return null;
			}
			if (string.IsNullOrEmpty(this.joinCostItem))
			{
				return new List<GameStorePricing>();
			}
			GameStoreItem item = Hub.Instance.GameStoreManager.GetItem(this.joinCostItem);
			if (item == null)
			{
				return new List<GameStorePricing>();
			}
			return item.Pricings;
		}

		// Token: 0x040014C7 RID: 5319
		public Action<long> JumpToAlliance;

		// Token: 0x040014C8 RID: 5320
		public Action JumpToAllianceNav;
	}
}
