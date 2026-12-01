using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200084C RID: 2124
	public class SpiritRealmTrack
	{
		// Token: 0x06003DBB RID: 15803 RVA: 0x001504DC File Offset: 0x0014E6DC
		public SpiritRealmTrack(Hashtable data)
		{
			this.UserConditions = new List<Condition>();
			this.CharacterConditions = new List<Condition>();
			this.DateConditions = new List<Condition>();
			this.Nodes = new Dictionary<string, SpiritRealmNode>();
			this.Id = Dot.String("id", data, string.Empty);
			this.DisplayName = QuestCatalogData.TryGetLocalizedValue("displayName", data, string.Empty);
			this.Region = Dot.String("realm", data, string.Empty);
			Hashtable obj = Dot.Object("prereqs", data, null);
			this.Tier = Dot.Integer("tier", data, 0);
			this.TierDisplayOrder = Dot.Integer("tierDisplayOrder", data, 0);
			this.RequiredMetapower = Dot.Integer("requiredMetapower", data, 0);
			this.EventDisplayName = QuestCatalogData.TryGetLocalizedValue("eventDisplayName", data, string.Empty);
			this.EventStarSystem = Dot.String("eventStarSystem", data, string.Empty);
			this.EventBackground = Dot.String("eventBackground", data, string.Empty);
			this._shardId = Dot.Integer("shardType", data, 0);
			ArrayList arrayList = Dot.Array("userConditions", obj, new ArrayList());
			for (int i = 0; i < arrayList.Count; i++)
			{
				this.UserConditions.Add(new Condition(arrayList[i] as Hashtable));
			}
			ArrayList arrayList2 = Dot.Array("characterConditions", obj, new ArrayList());
			for (int j = 0; j < arrayList2.Count; j++)
			{
				this.CharacterConditions.Add(new Condition(arrayList2[j] as Hashtable));
			}
			ArrayList arrayList3 = Dot.Array("dateConditions", obj, new ArrayList());
			for (int k = 0; k < arrayList3.Count; k++)
			{
				this.DateConditions.Add(new Condition(arrayList3[k] as Hashtable));
			}
			Hashtable hashtable = Dot.Object("nodes", data, null);
			if (hashtable != null)
			{
				foreach (object obj2 in hashtable)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
					string key = dictionaryEntry.Key as string;
					Hashtable data2 = dictionaryEntry.Value as Hashtable;
					this.Nodes.Add(key, new SpiritRealmNode(data2));
				}
			}
			this.FindStartNode();
		}

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06003DBC RID: 15804 RVA: 0x00150784 File Offset: 0x0014E984
		// (set) Token: 0x06003DBD RID: 15805 RVA: 0x0015078C File Offset: 0x0014E98C
		public string Id { get; private set; }

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06003DBE RID: 15806 RVA: 0x00150798 File Offset: 0x0014E998
		// (set) Token: 0x06003DBF RID: 15807 RVA: 0x001507A0 File Offset: 0x0014E9A0
		public string DisplayName { get; private set; }

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x06003DC0 RID: 15808 RVA: 0x001507AC File Offset: 0x0014E9AC
		// (set) Token: 0x06003DC1 RID: 15809 RVA: 0x001507B4 File Offset: 0x0014E9B4
		public string Region { get; private set; }

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x06003DC2 RID: 15810 RVA: 0x001507C0 File Offset: 0x0014E9C0
		// (set) Token: 0x06003DC3 RID: 15811 RVA: 0x001507C8 File Offset: 0x0014E9C8
		public List<Condition> UserConditions { get; private set; }

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x06003DC4 RID: 15812 RVA: 0x001507D4 File Offset: 0x0014E9D4
		// (set) Token: 0x06003DC5 RID: 15813 RVA: 0x001507DC File Offset: 0x0014E9DC
		public List<Condition> CharacterConditions { get; private set; }

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x06003DC6 RID: 15814 RVA: 0x001507E8 File Offset: 0x0014E9E8
		// (set) Token: 0x06003DC7 RID: 15815 RVA: 0x001507F0 File Offset: 0x0014E9F0
		public List<Condition> DateConditions { get; private set; }

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x06003DC8 RID: 15816 RVA: 0x001507FC File Offset: 0x0014E9FC
		// (set) Token: 0x06003DC9 RID: 15817 RVA: 0x00150804 File Offset: 0x0014EA04
		public Dictionary<string, SpiritRealmNode> Nodes { get; private set; }

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x06003DCA RID: 15818 RVA: 0x00150810 File Offset: 0x0014EA10
		// (set) Token: 0x06003DCB RID: 15819 RVA: 0x00150818 File Offset: 0x0014EA18
		public int Tier { get; private set; }

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x06003DCC RID: 15820 RVA: 0x00150824 File Offset: 0x0014EA24
		// (set) Token: 0x06003DCD RID: 15821 RVA: 0x0015082C File Offset: 0x0014EA2C
		public int TierDisplayOrder { get; private set; }

		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x06003DCE RID: 15822 RVA: 0x00150838 File Offset: 0x0014EA38
		// (set) Token: 0x06003DCF RID: 15823 RVA: 0x00150840 File Offset: 0x0014EA40
		public int RequiredMetapower { get; private set; }

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x06003DD0 RID: 15824 RVA: 0x0015084C File Offset: 0x0014EA4C
		// (set) Token: 0x06003DD1 RID: 15825 RVA: 0x00150854 File Offset: 0x0014EA54
		public string EventDisplayName { get; private set; }

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x06003DD2 RID: 15826 RVA: 0x00150860 File Offset: 0x0014EA60
		// (set) Token: 0x06003DD3 RID: 15827 RVA: 0x00150868 File Offset: 0x0014EA68
		public string EventStarSystem { get; private set; }

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x06003DD4 RID: 15828 RVA: 0x00150874 File Offset: 0x0014EA74
		// (set) Token: 0x06003DD5 RID: 15829 RVA: 0x0015087C File Offset: 0x0014EA7C
		public string EventBackground { get; private set; }

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x06003DD6 RID: 15830 RVA: 0x00150888 File Offset: 0x0014EA88
		public ShardModel ShardType
		{
			get
			{
				return ShardCatalog.Instance.GetModel(this._shardId);
			}
		}

		// Token: 0x06003DD7 RID: 15831 RVA: 0x0015089C File Offset: 0x0014EA9C
		public void FindStartNode()
		{
			HashSet<string> hashSet = new HashSet<string>();
			foreach (string key in this.Nodes.Keys)
			{
				foreach (string item in this.Nodes[key].Links)
				{
					hashSet.Add(item);
				}
			}
			foreach (string text in this.Nodes.Keys)
			{
				if (!hashSet.Contains(text) && this.Nodes[text].Links.Count > 0)
				{
					this.Nodes[text].IsStartNode = true;
				}
			}
		}

		// Token: 0x06003DD8 RID: 15832 RVA: 0x001509FC File Offset: 0x0014EBFC
		public int GetEndTime()
		{
			int num = 0;
			int result = 0;
			ConditionTests.GetStartAndEndTime(this.DateConditions, out num, out result);
			return result;
		}

		// Token: 0x0400467C RID: 18044
		private int _shardId;
	}
}
