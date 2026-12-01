using System;
using System.Collections.Generic;
using EB.Replication;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200088F RID: 2191
	public class SocketData : ISerializable
	{
		// Token: 0x06004093 RID: 16531 RVA: 0x00156D04 File Offset: 0x00154F04
		public SocketData(float positionX, float positionZ, List<string> tags, string selectedZone, int interactionSetIndex)
		{
			this.PositionX = positionX;
			this.PositionZ = positionZ;
			this.Tags = tags;
			this.SelectedZone = selectedZone;
			this.InteractionSetIndex = interactionSetIndex;
		}

		// Token: 0x06004094 RID: 16532 RVA: 0x00156D3C File Offset: 0x00154F3C
		public SocketData() : this(0f, 0f, new List<string>(), string.Empty, 0)
		{
		}

		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x06004095 RID: 16533 RVA: 0x00156D5C File Offset: 0x00154F5C
		// (set) Token: 0x06004096 RID: 16534 RVA: 0x00156D64 File Offset: 0x00154F64
		public float PositionX
		{
			get
			{
				return this._posX;
			}
			set
			{
				this._posX = value;
			}
		}

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x06004097 RID: 16535 RVA: 0x00156D70 File Offset: 0x00154F70
		// (set) Token: 0x06004098 RID: 16536 RVA: 0x00156D78 File Offset: 0x00154F78
		public float PositionZ
		{
			get
			{
				return this._posZ;
			}
			set
			{
				this._posZ = value;
			}
		}

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x06004099 RID: 16537 RVA: 0x00156D84 File Offset: 0x00154F84
		// (set) Token: 0x0600409A RID: 16538 RVA: 0x00156D8C File Offset: 0x00154F8C
		public string SelectedZone
		{
			get
			{
				return this._selectedZone;
			}
			set
			{
				this._selectedZone = value;
			}
		}

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x0600409B RID: 16539 RVA: 0x00156D98 File Offset: 0x00154F98
		// (set) Token: 0x0600409C RID: 16540 RVA: 0x00156DA0 File Offset: 0x00154FA0
		public int InteractionSetIndex
		{
			get
			{
				return this._interactionSetIndex;
			}
			set
			{
				this._interactionSetIndex = value;
			}
		}

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x0600409D RID: 16541 RVA: 0x00156DAC File Offset: 0x00154FAC
		// (set) Token: 0x0600409E RID: 16542 RVA: 0x00156DB4 File Offset: 0x00154FB4
		public string LayoutName
		{
			get
			{
				return this._layoutName;
			}
			set
			{
				this._layoutName = value;
			}
		}

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x0600409F RID: 16543 RVA: 0x00156DC0 File Offset: 0x00154FC0
		// (set) Token: 0x060040A0 RID: 16544 RVA: 0x00156DC8 File Offset: 0x00154FC8
		public List<string> Tags { get; set; }

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x060040A1 RID: 16545 RVA: 0x00156DD4 File Offset: 0x00154FD4
		// (set) Token: 0x060040A2 RID: 16546 RVA: 0x00156DDC File Offset: 0x00154FDC
		public List<SocketData.SpawnerData> Spawners { get; set; }

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x060040A3 RID: 16547 RVA: 0x00156DE8 File Offset: 0x00154FE8
		// (set) Token: 0x060040A4 RID: 16548 RVA: 0x00156DF0 File Offset: 0x00154FF0
		public List<SocketData.LootableData> Lootables { get; set; }

		// Token: 0x060040A5 RID: 16549 RVA: 0x00156DFC File Offset: 0x00154FFC
		public void Serialize(BitStream bs)
		{
			bs.Serialize(ref this._posX);
			bs.Serialize(ref this._posZ);
			bs.Serialize(ref this._selectedZone);
			bs.Serialize(ref this._interactionSetIndex);
			bs.Serialize(ref this._layoutName);
			if (bs.isWriting)
			{
				int count = this.Tags.Count;
				bs.Serialize(ref count);
				foreach (string text in this.Tags)
				{
					string text2 = text;
					bs.Serialize(ref text2);
				}
				int count2 = this.Spawners.Count;
				bs.Serialize(ref count2);
				foreach (SocketData.SpawnerData spawnerData in this.Spawners)
				{
					spawnerData.Serialize(bs);
				}
				int count3 = this.Lootables.Count;
				bs.Serialize(ref count3);
				foreach (SocketData.LootableData lootableData in this.Lootables)
				{
					lootableData.Serialize(bs);
				}
			}
			else
			{
				int num = 0;
				bs.Serialize(ref num);
				this.Tags = new List<string>();
				for (int i = 0; i < num; i++)
				{
					string empty = string.Empty;
					bs.Serialize(ref empty);
					this.Tags.Add(empty);
				}
				int num2 = 0;
				bs.Serialize(ref num2);
				this.Spawners = new List<SocketData.SpawnerData>();
				for (int j = 0; j < num2; j++)
				{
					SocketData.SpawnerData spawnerData2 = new SocketData.SpawnerData();
					spawnerData2.Serialize(bs);
					this.Spawners.Add(spawnerData2);
				}
				int num3 = 0;
				bs.Serialize(ref num3);
				this.Lootables = new List<SocketData.LootableData>();
				for (int k = 0; k < num3; k++)
				{
					SocketData.LootableData lootableData2 = new SocketData.LootableData();
					lootableData2.Serialize(bs);
					this.Lootables.Add(lootableData2);
				}
			}
		}

		// Token: 0x04004830 RID: 18480
		private float _posX;

		// Token: 0x04004831 RID: 18481
		private float _posZ;

		// Token: 0x04004832 RID: 18482
		private string _selectedZone;

		// Token: 0x04004833 RID: 18483
		private int _interactionSetIndex;

		// Token: 0x04004834 RID: 18484
		private string _layoutName;

		// Token: 0x02000890 RID: 2192
		public class SpawnerData : ISerializable
		{
			// Token: 0x060040A6 RID: 16550 RVA: 0x0015707C File Offset: 0x0015527C
			public SpawnerData()
			{
				this.SpawnedCharacters = new List<SocketData.CharacterData>();
			}

			// Token: 0x17000A35 RID: 2613
			// (get) Token: 0x060040A7 RID: 16551 RVA: 0x00157090 File Offset: 0x00155290
			// (set) Token: 0x060040A8 RID: 16552 RVA: 0x00157098 File Offset: 0x00155298
			public int SpawnerIndex
			{
				get
				{
					return this._spawnerIndex;
				}
				set
				{
					this._spawnerIndex = value;
				}
			}

			// Token: 0x17000A36 RID: 2614
			// (get) Token: 0x060040A9 RID: 16553 RVA: 0x001570A4 File Offset: 0x001552A4
			// (set) Token: 0x060040AA RID: 16554 RVA: 0x001570AC File Offset: 0x001552AC
			public List<SocketData.CharacterData> SpawnedCharacters { get; set; }

			// Token: 0x060040AB RID: 16555 RVA: 0x001570B8 File Offset: 0x001552B8
			public void Serialize(BitStream bs)
			{
				bs.Serialize(ref this._spawnerIndex);
				if (bs.isWriting)
				{
					int count = this.SpawnedCharacters.Count;
					bs.Serialize(ref count);
					foreach (SocketData.CharacterData characterData in this.SpawnedCharacters)
					{
						characterData.Serialize(bs);
					}
				}
				else
				{
					int num = 0;
					bs.Serialize(ref num);
					this.SpawnedCharacters.Clear();
					for (int i = 0; i < num; i++)
					{
						SocketData.CharacterData characterData2 = new SocketData.CharacterData();
						characterData2.Serialize(bs);
						this.SpawnedCharacters.Add(characterData2);
					}
				}
			}

			// Token: 0x04004838 RID: 18488
			private int _spawnerIndex;
		}

		// Token: 0x02000891 RID: 2193
		public class LootableData : ISerializable
		{
			// Token: 0x17000A37 RID: 2615
			// (get) Token: 0x060040AD RID: 16557 RVA: 0x001571A0 File Offset: 0x001553A0
			// (set) Token: 0x060040AE RID: 16558 RVA: 0x001571A8 File Offset: 0x001553A8
			public int LootableIndex
			{
				get
				{
					return this._lootableIndex;
				}
				set
				{
					this._lootableIndex = value;
				}
			}

			// Token: 0x17000A38 RID: 2616
			// (get) Token: 0x060040AF RID: 16559 RVA: 0x001571B4 File Offset: 0x001553B4
			// (set) Token: 0x060040B0 RID: 16560 RVA: 0x001571BC File Offset: 0x001553BC
			public SocketData.DropGroupData DropGroup { get; set; }

			// Token: 0x060040B1 RID: 16561 RVA: 0x001571C8 File Offset: 0x001553C8
			public List<SocketData.DropData> GetDropsForPlayer(string playerId)
			{
				if (this.DropGroup.Drops.ContainsKey(playerId))
				{
					return this.DropGroup.Drops[playerId];
				}
				return new List<SocketData.DropData>();
			}

			// Token: 0x060040B2 RID: 16562 RVA: 0x00157204 File Offset: 0x00155404
			public void Serialize(BitStream bs)
			{
				bs.Serialize(ref this._lootableIndex);
				if (bs.isReading)
				{
					this.DropGroup = new SocketData.DropGroupData();
				}
				this.DropGroup.Serialize(bs);
			}

			// Token: 0x0400483A RID: 18490
			private int _lootableIndex;
		}

		// Token: 0x02000892 RID: 2194
		public class CharacterData : ISerializable
		{
			// Token: 0x17000A39 RID: 2617
			// (get) Token: 0x060040B4 RID: 16564 RVA: 0x00157248 File Offset: 0x00155448
			// (set) Token: 0x060040B5 RID: 16565 RVA: 0x00157250 File Offset: 0x00155450
			public int CharacterId
			{
				get
				{
					return this._characterId;
				}
				set
				{
					this._characterId = value;
				}
			}

			// Token: 0x17000A3A RID: 2618
			// (get) Token: 0x060040B6 RID: 16566 RVA: 0x0015725C File Offset: 0x0015545C
			// (set) Token: 0x060040B7 RID: 16567 RVA: 0x00157264 File Offset: 0x00155464
			public SocketData.DropGroupData DropGroup { get; set; }

			// Token: 0x17000A3B RID: 2619
			// (get) Token: 0x060040B8 RID: 16568 RVA: 0x00157270 File Offset: 0x00155470
			// (set) Token: 0x060040B9 RID: 16569 RVA: 0x00157278 File Offset: 0x00155478
			public int XP
			{
				get
				{
					return this._xp;
				}
				set
				{
					this._xp = value;
				}
			}

			// Token: 0x17000A3C RID: 2620
			// (get) Token: 0x060040BA RID: 16570 RVA: 0x00157284 File Offset: 0x00155484
			// (set) Token: 0x060040BB RID: 16571 RVA: 0x0015728C File Offset: 0x0015548C
			public int Wave
			{
				get
				{
					return this._wave;
				}
				set
				{
					this._wave = value;
				}
			}

			// Token: 0x060040BC RID: 16572 RVA: 0x00157298 File Offset: 0x00155498
			public List<SocketData.DropData> GetDropsForPlayer(string playerId)
			{
				if (this.DropGroup.Drops.ContainsKey(playerId))
				{
					return this.DropGroup.Drops[playerId];
				}
				return new List<SocketData.DropData>();
			}

			// Token: 0x060040BD RID: 16573 RVA: 0x001572D4 File Offset: 0x001554D4
			public List<SocketData.CharacterData> SplitNWays(int n)
			{
				List<SocketData.CharacterData> list = new List<SocketData.CharacterData>();
				for (int i = 0; i < n; i++)
				{
					list.Add(new SocketData.CharacterData
					{
						DropGroup = new SocketData.DropGroupData(),
						XP = (int)Mathf.Floor((float)this.XP / (float)n),
						Wave = this.Wave
					});
				}
				foreach (string key in this.DropGroup.Drops.Keys)
				{
					List<SocketData.DropData> list2;
					if (this.DropGroup.Drops.ContainsKey(key))
					{
						list2 = this.DropGroup.Drops[key];
					}
					else
					{
						list2 = new List<SocketData.DropData>();
					}
					for (int j = 0; j < list2.Count; j++)
					{
						Dictionary<string, List<SocketData.DropData>> drops = list[j % n].DropGroup.Drops;
						List<SocketData.DropData> list3 = (!drops.ContainsKey(key)) ? new List<SocketData.DropData>() : drops[key];
						if (list3 == null)
						{
							list3 = new List<SocketData.DropData>();
						}
						list3.Add(list2[j]);
						drops[key] = list3;
					}
				}
				return list;
			}

			// Token: 0x060040BE RID: 16574 RVA: 0x00157448 File Offset: 0x00155648
			public void Serialize(BitStream bs)
			{
				bs.Serialize(ref this._characterId);
				bs.Serialize(ref this._xp);
				bs.Serialize(ref this._wave);
				if (bs.isReading)
				{
					this.DropGroup = new SocketData.DropGroupData();
				}
				this.DropGroup.Serialize(bs);
			}

			// Token: 0x0400483C RID: 18492
			private int _characterId;

			// Token: 0x0400483D RID: 18493
			private int _xp;

			// Token: 0x0400483E RID: 18494
			private int _wave;
		}

		// Token: 0x02000893 RID: 2195
		public class DropGroupData : ISerializable
		{
			// Token: 0x060040BF RID: 16575 RVA: 0x0015749C File Offset: 0x0015569C
			public DropGroupData()
			{
				this.Drops = new Dictionary<string, List<SocketData.DropData>>();
			}

			// Token: 0x17000A3D RID: 2621
			// (get) Token: 0x060040C0 RID: 16576 RVA: 0x001574B0 File Offset: 0x001556B0
			// (set) Token: 0x060040C1 RID: 16577 RVA: 0x001574B8 File Offset: 0x001556B8
			public Dictionary<string, List<SocketData.DropData>> Drops { get; set; }

			// Token: 0x17000A3E RID: 2622
			// (get) Token: 0x060040C2 RID: 16578 RVA: 0x001574C4 File Offset: 0x001556C4
			// (set) Token: 0x060040C3 RID: 16579 RVA: 0x001574CC File Offset: 0x001556CC
			public bool DropHealth { get; set; }

			// Token: 0x17000A3F RID: 2623
			// (get) Token: 0x060040C4 RID: 16580 RVA: 0x001574D8 File Offset: 0x001556D8
			// (set) Token: 0x060040C5 RID: 16581 RVA: 0x001574E0 File Offset: 0x001556E0
			public bool DropMana { get; set; }

			// Token: 0x060040C6 RID: 16582 RVA: 0x001574EC File Offset: 0x001556EC
			public void Serialize(BitStream bs)
			{
				if (bs.isWriting)
				{
					int count = this.Drops.Count;
					bs.Serialize(ref count);
					foreach (KeyValuePair<string, List<SocketData.DropData>> keyValuePair in this.Drops)
					{
						int count2 = keyValuePair.Value.Count;
						bs.Serialize(ref count2);
						string key = keyValuePair.Key;
						bs.Serialize(ref key);
						foreach (SocketData.DropData dropData in keyValuePair.Value)
						{
							dropData.Serialize(bs);
						}
					}
				}
				else
				{
					int num = 0;
					bs.Serialize(ref num);
					this.Drops = new Dictionary<string, List<SocketData.DropData>>();
					for (int i = 0; i < num; i++)
					{
						int num2 = 0;
						bs.Serialize(ref num2);
						string empty = string.Empty;
						bs.Serialize(ref empty);
						List<SocketData.DropData> list = new List<SocketData.DropData>();
						for (int j = 0; j < num2; j++)
						{
							SocketData.DropData dropData2 = new SocketData.DropData();
							dropData2.Serialize(bs);
							list.Add(dropData2);
						}
						this.Drops[empty] = list;
					}
				}
				bool dropHealth = this.DropHealth;
				bs.Serialize(ref dropHealth);
				this.DropHealth = dropHealth;
				bool dropMana = this.DropMana;
				bs.Serialize(ref dropMana);
				this.DropMana = dropMana;
			}
		}

		// Token: 0x02000894 RID: 2196
		public class DropData : ISerializable
		{
			// Token: 0x17000A40 RID: 2624
			// (get) Token: 0x060040C8 RID: 16584 RVA: 0x001576B4 File Offset: 0x001558B4
			// (set) Token: 0x060040C9 RID: 16585 RVA: 0x001576BC File Offset: 0x001558BC
			public int ItemId
			{
				get
				{
					return this._itemId;
				}
				set
				{
					this._itemId = value;
				}
			}

			// Token: 0x17000A41 RID: 2625
			// (get) Token: 0x060040CA RID: 16586 RVA: 0x001576C8 File Offset: 0x001558C8
			// (set) Token: 0x060040CB RID: 16587 RVA: 0x001576D0 File Offset: 0x001558D0
			public int Rarity
			{
				get
				{
					return this._rarity;
				}
				set
				{
					this._rarity = value;
				}
			}

			// Token: 0x17000A42 RID: 2626
			// (get) Token: 0x060040CC RID: 16588 RVA: 0x001576DC File Offset: 0x001558DC
			// (set) Token: 0x060040CD RID: 16589 RVA: 0x001576E4 File Offset: 0x001558E4
			public int SpiritId
			{
				get
				{
					return this._spiritId;
				}
				set
				{
					this._spiritId = value;
				}
			}

			// Token: 0x17000A43 RID: 2627
			// (get) Token: 0x060040CE RID: 16590 RVA: 0x001576F0 File Offset: 0x001558F0
			// (set) Token: 0x060040CF RID: 16591 RVA: 0x001576F8 File Offset: 0x001558F8
			public int Gold
			{
				get
				{
					return this._gold;
				}
				set
				{
					this._gold = value;
				}
			}

			// Token: 0x17000A44 RID: 2628
			// (get) Token: 0x060040D0 RID: 16592 RVA: 0x00157704 File Offset: 0x00155904
			// (set) Token: 0x060040D1 RID: 16593 RVA: 0x0015770C File Offset: 0x0015590C
			public int Level
			{
				get
				{
					return this._level;
				}
				set
				{
					this._level = value;
				}
			}

			// Token: 0x17000A45 RID: 2629
			// (get) Token: 0x060040D2 RID: 16594 RVA: 0x00157718 File Offset: 0x00155918
			// (set) Token: 0x060040D3 RID: 16595 RVA: 0x00157720 File Offset: 0x00155920
			public int PowerUpLevel
			{
				get
				{
					return this._powerUpLevel;
				}
				set
				{
					this._powerUpLevel = value;
				}
			}

			// Token: 0x17000A46 RID: 2630
			// (get) Token: 0x060040D4 RID: 16596 RVA: 0x0015772C File Offset: 0x0015592C
			// (set) Token: 0x060040D5 RID: 16597 RVA: 0x00157734 File Offset: 0x00155934
			public List<int> AffixIds { get; set; }

			// Token: 0x17000A47 RID: 2631
			// (get) Token: 0x060040D6 RID: 16598 RVA: 0x00157740 File Offset: 0x00155940
			// (set) Token: 0x060040D7 RID: 16599 RVA: 0x00157748 File Offset: 0x00155948
			public int Uid
			{
				get
				{
					return this._uid;
				}
				set
				{
					this._uid = value;
				}
			}

			// Token: 0x060040D8 RID: 16600 RVA: 0x00157754 File Offset: 0x00155954
			public void Serialize(BitStream bs)
			{
				bs.Serialize(ref this._itemId);
				bs.Serialize(ref this._level);
				bs.Serialize(ref this._powerUpLevel);
				bs.Serialize(ref this._rarity);
				bs.Serialize(ref this._spiritId);
				bs.Serialize(ref this._gold);
				bs.Serialize(ref this._uid);
				if (bs.isWriting)
				{
					int count = this.AffixIds.Count;
					bs.Serialize(ref count);
					foreach (int num in this.AffixIds)
					{
						int num2 = num;
						bs.Serialize(ref num2);
					}
				}
				else
				{
					int num3 = 0;
					bs.Serialize(ref num3);
					this.AffixIds = new List<int>();
					for (int i = 0; i < num3; i++)
					{
						int item = 0;
						bs.Serialize(ref item);
						this.AffixIds.Add(item);
					}
				}
			}

			// Token: 0x04004843 RID: 18499
			private int _itemId;

			// Token: 0x04004844 RID: 18500
			private int _rarity;

			// Token: 0x04004845 RID: 18501
			private int _spiritId;

			// Token: 0x04004846 RID: 18502
			private int _gold;

			// Token: 0x04004847 RID: 18503
			private int _level;

			// Token: 0x04004848 RID: 18504
			private int _powerUpLevel;

			// Token: 0x04004849 RID: 18505
			private int _uid;
		}
	}
}
