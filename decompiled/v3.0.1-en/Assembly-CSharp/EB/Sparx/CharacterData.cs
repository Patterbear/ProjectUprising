using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020007FE RID: 2046
	public class CharacterData
	{
		// Token: 0x06003AEF RID: 15087 RVA: 0x0014A498 File Offset: 0x00148698
		public CharacterData(Hashtable data)
		{
			this.Id = Dot.Integer("characterId", data, -1);
			if (this.Id < 0)
			{
				return;
			}
			this.PortraitId = Dot.String("portraitId", data, null);
			if (string.Empty == this.PortraitId)
			{
				this.PortraitId = null;
			}
			this._stamina = 0;
			this.Inventory = new List<Hashtable>();
			this.Properties = new Hashtable();
			this.MaxStamina = 0;
			this.TreasureSpotTokens = new Dictionary<TreasureSpotData.eSpotType, TreasureSpotData>();
			this.FillInventory(data);
			this.FillProperties(data);
			this.FillStats(data);
			this.FillQuests(data);
			this.FillSpiritRealm(Dot.Object("spiritRealms", data, new Hashtable()));
			this.CreatedOn = Dot.Integer("createdOn", data, 0);
			this.LastDungeonCompleted = Dot.Integer("lastDungeonCompleted", data, 0);
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06003AF0 RID: 15088 RVA: 0x0014A580 File Offset: 0x00148780
		// (set) Token: 0x06003AF1 RID: 15089 RVA: 0x0014A588 File Offset: 0x00148788
		public int Id { get; private set; }

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06003AF2 RID: 15090 RVA: 0x0014A594 File Offset: 0x00148794
		// (set) Token: 0x06003AF3 RID: 15091 RVA: 0x0014A59C File Offset: 0x0014879C
		public string PortraitId { get; set; }

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x06003AF4 RID: 15092 RVA: 0x0014A5A8 File Offset: 0x001487A8
		// (set) Token: 0x06003AF5 RID: 15093 RVA: 0x0014A5B0 File Offset: 0x001487B0
		public List<Hashtable> Inventory { get; private set; }

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06003AF6 RID: 15094 RVA: 0x0014A5BC File Offset: 0x001487BC
		// (set) Token: 0x06003AF7 RID: 15095 RVA: 0x0014A5C4 File Offset: 0x001487C4
		public Hashtable Properties { get; private set; }

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06003AF8 RID: 15096 RVA: 0x0014A5D0 File Offset: 0x001487D0
		// (set) Token: 0x06003AF9 RID: 15097 RVA: 0x0014A5D8 File Offset: 0x001487D8
		public Hashtable Equipment { get; private set; }

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x06003AFA RID: 15098 RVA: 0x0014A5E4 File Offset: 0x001487E4
		// (set) Token: 0x06003AFB RID: 15099 RVA: 0x0014A5EC File Offset: 0x001487EC
		public Hashtable Spirits { get; private set; }

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06003AFC RID: 15100 RVA: 0x0014A5F8 File Offset: 0x001487F8
		// (set) Token: 0x06003AFD RID: 15101 RVA: 0x0014A600 File Offset: 0x00148800
		public Hashtable General { get; private set; }

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06003AFE RID: 15102 RVA: 0x0014A60C File Offset: 0x0014880C
		// (set) Token: 0x06003AFF RID: 15103 RVA: 0x0014A614 File Offset: 0x00148814
		public Hashtable Quests { get; private set; }

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06003B00 RID: 15104 RVA: 0x0014A620 File Offset: 0x00148820
		// (set) Token: 0x06003B01 RID: 15105 RVA: 0x0014A628 File Offset: 0x00148828
		public Hashtable Abilities { get; private set; }

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x06003B02 RID: 15106 RVA: 0x0014A634 File Offset: 0x00148834
		// (set) Token: 0x06003B03 RID: 15107 RVA: 0x0014A63C File Offset: 0x0014883C
		public Hashtable Currency { get; private set; }

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x06003B04 RID: 15108 RVA: 0x0014A648 File Offset: 0x00148848
		// (set) Token: 0x06003B05 RID: 15109 RVA: 0x0014A650 File Offset: 0x00148850
		public Hashtable FactionRep { get; private set; }

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x06003B06 RID: 15110 RVA: 0x0014A65C File Offset: 0x0014885C
		// (set) Token: 0x06003B07 RID: 15111 RVA: 0x0014A664 File Offset: 0x00148864
		public Hashtable Armory { get; private set; }

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06003B08 RID: 15112 RVA: 0x0014A670 File Offset: 0x00148870
		// (set) Token: 0x06003B09 RID: 15113 RVA: 0x0014A678 File Offset: 0x00148878
		public int MaxStamina { get; private set; }

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x06003B0A RID: 15114 RVA: 0x0014A684 File Offset: 0x00148884
		// (set) Token: 0x06003B0B RID: 15115 RVA: 0x0014A68C File Offset: 0x0014888C
		public SpiritRealmData SpiritRealmData { get; set; }

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x06003B0C RID: 15116 RVA: 0x0014A698 File Offset: 0x00148898
		// (set) Token: 0x06003B0D RID: 15117 RVA: 0x0014A6A0 File Offset: 0x001488A0
		public int CreatedOn { get; set; }

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06003B0E RID: 15118 RVA: 0x0014A6AC File Offset: 0x001488AC
		// (set) Token: 0x06003B0F RID: 15119 RVA: 0x0014A6B4 File Offset: 0x001488B4
		public int LastDungeonCompleted { get; set; }

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06003B10 RID: 15120 RVA: 0x0014A6C0 File Offset: 0x001488C0
		public long Gold
		{
			get
			{
				return this._gold;
			}
		}

		// Token: 0x06003B11 RID: 15121 RVA: 0x0014A6C8 File Offset: 0x001488C8
		public long ParseAndSetGold(Hashtable h)
		{
			if (h.ContainsKey("gold"))
			{
				long gold = Dot.Long("gold", h, this._gold);
				return this.SetGold(gold);
			}
			return this._gold;
		}

		// Token: 0x06003B12 RID: 15122 RVA: 0x0014A708 File Offset: 0x00148908
		public long SetGold(long newGoldValue)
		{
			this._gold = newGoldValue;
			EventManager.instance.Raise(new GoldChangedEvent(this._gold));
			return this._gold;
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06003B13 RID: 15123 RVA: 0x0014A738 File Offset: 0x00148938
		public int Stamina
		{
			get
			{
				this.CheckDayRollover();
				return this._stamina;
			}
		}

		// Token: 0x06003B14 RID: 15124 RVA: 0x0014A748 File Offset: 0x00148948
		public int SetStamina(int newStaminaValue)
		{
			this._stamina = newStaminaValue;
			return this._stamina;
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06003B15 RID: 15125 RVA: 0x0014A758 File Offset: 0x00148958
		public float NormalizedStamina
		{
			get
			{
				return (float)this.Stamina / (float)this.MaxStamina;
			}
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06003B16 RID: 15126 RVA: 0x0014A76C File Offset: 0x0014896C
		public int EndOfDay
		{
			get
			{
				this.CheckDayRollover();
				return this._startOfDay + 86400;
			}
		}

		// Token: 0x06003B17 RID: 15127 RVA: 0x0014A780 File Offset: 0x00148980
		public TreasureSpotData GetTreasureSpotData(TreasureSpotData.eSpotType spotType)
		{
			return this.TreasureSpotTokens[spotType];
		}

		// Token: 0x06003B18 RID: 15128 RVA: 0x0014A790 File Offset: 0x00148990
		public int GetTimeToNextStaminaUnit()
		{
			return this.EndOfDay - Time.Now;
		}

		// Token: 0x06003B19 RID: 15129 RVA: 0x0014A7A0 File Offset: 0x001489A0
		public int GetTimeToFullStaminaRefill()
		{
			return this.EndOfDay - Time.Now;
		}

		// Token: 0x06003B1A RID: 15130 RVA: 0x0014A7B0 File Offset: 0x001489B0
		public void InitWithNoID(Hashtable data)
		{
			this._stamina = 0;
			this.Inventory = new List<Hashtable>();
			this.Properties = new Hashtable();
			this.MaxStamina = 0;
			this.TreasureSpotTokens = new Dictionary<TreasureSpotData.eSpotType, TreasureSpotData>();
			this.FillInventory(data);
			this.FillProperties(data);
			this.FillStats(data);
			this.FillQuests(Dot.Object("quests", data, new Hashtable()));
			this.FillSpiritRealm(Dot.Object("spiritRealms", data, new Hashtable()));
			this.CreatedOn = Dot.Integer("createdOn", data, 0);
			this.LastDungeonCompleted = Dot.Integer("lastDungeonCompleted", data, 0);
		}

		// Token: 0x06003B1B RID: 15131 RVA: 0x0014A854 File Offset: 0x00148A54
		public void FillInventory(Hashtable data)
		{
			ArrayList arrayList = Dot.Array("inventory", data, null);
			if (arrayList == null)
			{
				return;
			}
			foreach (object obj in arrayList)
			{
				Hashtable item = (Hashtable)obj;
				this.Inventory.Add(item);
			}
		}

		// Token: 0x06003B1C RID: 15132 RVA: 0x0014A8D8 File Offset: 0x00148AD8
		public void FillProperties(Hashtable data)
		{
			Hashtable hashtable = Dot.Object("properties", data, null);
			if (hashtable == null)
			{
				return;
			}
			this.Properties = hashtable;
		}

		// Token: 0x06003B1D RID: 15133 RVA: 0x0014A900 File Offset: 0x00148B00
		public void FillStats(Hashtable data)
		{
			Hashtable hashtable = Dot.Object("stats", data, null);
			if (hashtable == null)
			{
				return;
			}
			Hashtable hashtable2 = Dot.Object("stamina", hashtable, null);
			if (hashtable2 != null)
			{
				this.MaxStamina = Dot.Integer("max", hashtable2, 0);
				this._stamina = Dot.Integer("current", hashtable2, 0);
				this._startOfDay = Dot.Integer("startOfDay", hashtable2, 0);
			}
			Hashtable hashtable3 = Dot.Object("treasureSpotTokens", hashtable, null);
			if (hashtable3 != null)
			{
				Hashtable hashtable4 = Dot.Object("digging", hashtable3, null);
				if (hashtable4 != null)
				{
					this.TreasureSpotTokens[TreasureSpotData.eSpotType.Digging] = new TreasureSpotData(hashtable4);
				}
			}
			this.ParseAndSetGold(hashtable);
			this.Equipment = Dot.Object("equipment", hashtable, new Hashtable());
			this.Spirits = Dot.Object("spirits", hashtable, new Hashtable());
			this.General = Dot.Object("general", hashtable, new Hashtable());
			this.Abilities = Dot.Object("abilities", hashtable, new Hashtable());
			this.Currency = Dot.Object("currency", hashtable, new Hashtable());
			this.FactionRep = Dot.Object("factionRep", hashtable, new Hashtable());
			this.Armory = Dot.Object("armory", hashtable, new Hashtable());
		}

		// Token: 0x06003B1E RID: 15134 RVA: 0x0014AA44 File Offset: 0x00148C44
		public void FillQuests(Hashtable data)
		{
			if (data.ContainsKey("quests"))
			{
				this.Quests = Dot.Object("quests", data, new Hashtable());
			}
			else
			{
				this.Quests = data;
			}
		}

		// Token: 0x06003B1F RID: 15135 RVA: 0x0014AA84 File Offset: 0x00148C84
		public void FillSpiritRealm(Hashtable data)
		{
			this.SpiritRealmData = new SpiritRealmData(data);
		}

		// Token: 0x06003B20 RID: 15136 RVA: 0x0014AA94 File Offset: 0x00148C94
		private void CheckDayRollover()
		{
			if (Time.Now > this._startOfDay + 86400)
			{
				this._startOfDay += 86400;
				this._stamina = this.MaxStamina;
			}
		}

		// Token: 0x040044AA RID: 17578
		public const string QuestHashTableEntry = "quests";

		// Token: 0x040044AB RID: 17579
		public const string SpiritRealmHashTableEntry = "spiritRealms";

		// Token: 0x040044AC RID: 17580
		private const int kOneDayInSeconds = 86400;

		// Token: 0x040044AD RID: 17581
		private int _stamina;

		// Token: 0x040044AE RID: 17582
		private int _startOfDay;

		// Token: 0x040044AF RID: 17583
		public Dictionary<TreasureSpotData.eSpotType, TreasureSpotData> TreasureSpotTokens;

		// Token: 0x040044B0 RID: 17584
		private long _gold;
	}
}
