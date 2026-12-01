using System;
using System.Collections;
using System.Collections.Generic;
using EB;

// Token: 0x020005F9 RID: 1529
public class SecureCharacterRecordEntryArmory : SecureCharacterRecordEntry
{
	// Token: 0x060030B4 RID: 12468 RVA: 0x00117578 File Offset: 0x00115778
	public SecureCharacterRecordEntryArmory(CharacterRecord record) : base(record)
	{
	}

	// Token: 0x14000080 RID: 128
	// (add) Token: 0x060030B5 RID: 12469 RVA: 0x001175B0 File Offset: 0x001157B0
	// (remove) Token: 0x060030B6 RID: 12470 RVA: 0x001175CC File Offset: 0x001157CC
	public event System.Action onItemCompleted;

	// Token: 0x14000081 RID: 129
	// (add) Token: 0x060030B7 RID: 12471 RVA: 0x001175E8 File Offset: 0x001157E8
	// (remove) Token: 0x060030B8 RID: 12472 RVA: 0x00117604 File Offset: 0x00115804
	public event System.Action onNotificationNumberChanged;

	// Token: 0x14000082 RID: 130
	// (add) Token: 0x060030B9 RID: 12473 RVA: 0x00117620 File Offset: 0x00115820
	// (remove) Token: 0x060030BA RID: 12474 RVA: 0x0011763C File Offset: 0x0011583C
	public event System.Action onLoad;

	// Token: 0x17000704 RID: 1796
	// (get) Token: 0x060030BB RID: 12475 RVA: 0x00117658 File Offset: 0x00115858
	// (set) Token: 0x060030BC RID: 12476 RVA: 0x00117660 File Offset: 0x00115860
	public int DiscoveredGearCount { get; private set; }

	// Token: 0x17000705 RID: 1797
	// (get) Token: 0x060030BD RID: 12477 RVA: 0x0011766C File Offset: 0x0011586C
	// (set) Token: 0x060030BE RID: 12478 RVA: 0x00117674 File Offset: 0x00115874
	public int CompletedGearCount { get; private set; }

	// Token: 0x17000706 RID: 1798
	// (get) Token: 0x060030BF RID: 12479 RVA: 0x00117680 File Offset: 0x00115880
	// (set) Token: 0x060030C0 RID: 12480 RVA: 0x00117688 File Offset: 0x00115888
	public int DiscoveredWeaponCount { get; private set; }

	// Token: 0x17000707 RID: 1799
	// (get) Token: 0x060030C1 RID: 12481 RVA: 0x00117694 File Offset: 0x00115894
	// (set) Token: 0x060030C2 RID: 12482 RVA: 0x0011769C File Offset: 0x0011589C
	public int CompletedWeaponCount { get; private set; }

	// Token: 0x17000708 RID: 1800
	// (get) Token: 0x060030C3 RID: 12483 RVA: 0x001176A8 File Offset: 0x001158A8
	// (set) Token: 0x060030C4 RID: 12484 RVA: 0x001176B0 File Offset: 0x001158B0
	public int DiscoveredCrewCount { get; private set; }

	// Token: 0x17000709 RID: 1801
	// (get) Token: 0x060030C5 RID: 12485 RVA: 0x001176BC File Offset: 0x001158BC
	// (set) Token: 0x060030C6 RID: 12486 RVA: 0x001176C4 File Offset: 0x001158C4
	public int CompletedCrewCount { get; private set; }

	// Token: 0x1700070A RID: 1802
	// (get) Token: 0x060030C7 RID: 12487 RVA: 0x001176D0 File Offset: 0x001158D0
	// (set) Token: 0x060030C8 RID: 12488 RVA: 0x001176D8 File Offset: 0x001158D8
	public int DiscoveredAbilityCount { get; private set; }

	// Token: 0x060030C9 RID: 12489 RVA: 0x001176E4 File Offset: 0x001158E4
	public override void Initialize()
	{
		this.Sets = new Dictionary<int, SecureCharacterRecordEntryArmory.ArmorySet>();
	}

	// Token: 0x060030CA RID: 12490 RVA: 0x001176F4 File Offset: 0x001158F4
	public override void Load(Hashtable record)
	{
		base.Load(record);
		CharacterRecord.ReadFromHashtable(this, record);
		Leaderboards.ReportArmoryStats();
	}

	// Token: 0x060030CB RID: 12491 RVA: 0x0011770C File Offset: 0x0011590C
	public override void PrepareData()
	{
	}

	// Token: 0x060030CC RID: 12492 RVA: 0x00117710 File Offset: 0x00115910
	public override void SaveUniqueData(Hashtable record)
	{
	}

	// Token: 0x060030CD RID: 12493 RVA: 0x00117714 File Offset: 0x00115914
	public override void LoadUniqueData(Hashtable record)
	{
		int notificationNumber = this.GetNotificationNumber();
		this.newlyCompletedGear.Clear();
		this.newlyDiscoveredGear.Clear();
		this.DiscoveredGearCount = 0;
		this.DiscoveredWeaponCount = 0;
		this.DiscoveredCrewCount = 0;
		this.DiscoveredAbilityCount = 0;
		this.CompletedGearCount = 0;
		this.CompletedWeaponCount = 0;
		this.CompletedCrewCount = 0;
		int maxTier = GlobalArmoryData.Instance.MaxTier;
		Hashtable hashtable = Dot.Object("sets", record, null);
		if (hashtable != null)
		{
			foreach (object obj in hashtable)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				int num = 0;
				if (int.TryParse((string)dictionaryEntry.Key, out num))
				{
					SecureCharacterRecordEntryArmory.eArmorySetStatus status = Dot.Enum<SecureCharacterRecordEntryArmory.eArmorySetStatus>("status", dictionaryEntry.Value, SecureCharacterRecordEntryArmory.eArmorySetStatus.Uncompleted);
					SecureCharacterRecordEntryArmory.ArmorySet armorySet;
					if (this.Sets.TryGetValue(num, out armorySet))
					{
						armorySet.Status = status;
					}
					else
					{
						ArmorySetModel model = ArmorySetCatalog.Instance.GetModel(num);
						if (model == null)
						{
							continue;
						}
						armorySet = new SecureCharacterRecordEntryArmory.ArmorySet(model, status, Dot.Bool("setCompletionRewarded", dictionaryEntry.Value, false));
						this.Sets.Add(num, armorySet);
					}
					Hashtable hashtable2 = Dot.Object("slots", dictionaryEntry.Value, null);
					if (hashtable2 != null)
					{
						ArmorySetModel armorySet2 = armorySet.armorySet;
						foreach (object obj2 in hashtable2)
						{
							DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
							int num2 = -1;
							if (int.TryParse((string)dictionaryEntry2.Key, out num2) && armorySet2.IsSlotValid(num2))
							{
								SecureCharacterRecordEntryArmory.ArmorySlot armorySlot = new SecureCharacterRecordEntryArmory.ArmorySlot(num, num2, dictionaryEntry2.Value as Hashtable);
								armorySet[num2] = armorySlot;
								if (armorySlot.Discovered)
								{
									if (armorySet2.Tier <= maxTier)
									{
										switch (armorySet2.type)
										{
										case ArmorySetModel.eArmorySetType.Armor:
											this.DiscoveredGearCount++;
											break;
										case ArmorySetModel.eArmorySetType.Weapon:
											this.DiscoveredWeaponCount++;
											break;
										case ArmorySetModel.eArmorySetType.Crew:
											this.DiscoveredCrewCount++;
											break;
										}
									}
									if (!armorySlot.DiscoveryRewarded && !this.newlyDiscoveredGear.Contains(armorySlot) && armorySet2.Type.HasSlotDiscoveryReward())
									{
										this.newlyDiscoveredGear.Add(armorySlot);
									}
								}
								if (armorySlot.Completed)
								{
									if (armorySet2.Tier <= maxTier)
									{
										switch (armorySet2.type)
										{
										case ArmorySetModel.eArmorySetType.Armor:
											this.CompletedGearCount++;
											break;
										case ArmorySetModel.eArmorySetType.Weapon:
											this.CompletedWeaponCount++;
											break;
										case ArmorySetModel.eArmorySetType.Crew:
											this.CompletedCrewCount++;
											break;
										}
									}
									if (!armorySlot.CompletionRewarded && !this.newlyCompletedGear.Contains(armorySlot) && armorySet2.Type.HasSlotCompletionReward())
									{
										this.newlyCompletedGear.Add(armorySlot);
										if (this.onItemCompleted != null)
										{
											this.onItemCompleted();
										}
									}
								}
							}
						}
						if (this.IsSetCompleted(armorySet2))
						{
							if (armorySet2.Type == ArmorySetModel.eArmorySetType.Ability)
							{
								this.DiscoveredAbilityCount++;
							}
							if (armorySet2.Type.HasSetCompletionReward() && !armorySet.completionRewarded && !this.newlyCompletedSets.Contains(armorySet2.GetId()))
							{
								this.newlyCompletedSets.Add(armorySet2.GetId());
							}
						}
					}
				}
			}
		}
		foreach (SecureCharacterRecordEntryArmory.ArmorySlot armorySlot2 in this.newlyCompletedGear)
		{
			if (!this.newlyCompletedSets.Contains(armorySlot2.slotSetId))
			{
				ArmorySetModel model2 = ArmorySetCatalog.Instance.GetModel(armorySlot2.slotSetId);
				if (model2 != null && (model2.Type == ArmorySetModel.eArmorySetType.Armor || model2.Type == ArmorySetModel.eArmorySetType.Weapon) && this.IsSetCompleted(model2))
				{
					this.newlyCompletedSets.Add(armorySlot2.slotSetId);
				}
			}
		}
		if (GameStateManager.Instance.State == eGameState.Overworld)
		{
			foreach (int id in this.newlyCompletedSets)
			{
				BlueprintModel blueprintForModel = GlobalArmoryData.Instance.GetBlueprintForModel(id);
				if (blueprintForModel != null && !this.newlyCompletedBlueprintIDs.Contains(blueprintForModel.GetId()) && !blueprintForModel.IsCompleteWithoutSets(this.newlyCompletedSets))
				{
					this.newlyCompletedBlueprintIDs.Add(blueprintForModel.GetId());
					if (this._dictionariesInitialized)
					{
						this.ShowBlueprintToast(blueprintForModel);
					}
				}
			}
		}
		if (notificationNumber != this.GetNotificationNumber() && this.onNotificationNumberChanged != null)
		{
			this.onNotificationNumberChanged();
		}
		if (!this._dictionariesInitialized)
		{
			this._dictionariesInitialized = true;
		}
		if (this.onLoad != null)
		{
			this.onLoad();
		}
	}

	// Token: 0x060030CE RID: 12494 RVA: 0x00117D10 File Offset: 0x00115F10
	public bool IsSetCompleted(ArmorySetModel set)
	{
		SecureCharacterRecordEntryArmory.ArmorySet armorySet;
		return !(set == null) && this.Sets.TryGetValue(set.GetId(), out armorySet) && armorySet.Status >= SecureCharacterRecordEntryArmory.eArmorySetStatus.Completed;
	}

	// Token: 0x060030CF RID: 12495 RVA: 0x00117D54 File Offset: 0x00115F54
	public bool IsSlotDiscovered(ArmorySetModel set, int slot)
	{
		SecureCharacterRecordEntryArmory.ArmorySet armorySet;
		return !(set == null) && (this.IsSetCompleted(set) || (this.Sets.TryGetValue(set.GetId(), out armorySet) && armorySet[slot].Discovered));
	}

	// Token: 0x060030D0 RID: 12496 RVA: 0x00117DA8 File Offset: 0x00115FA8
	public bool IsSlotCompleted(ArmorySetModel set, int slot)
	{
		SecureCharacterRecordEntryArmory.ArmorySet armorySet;
		return !(set == null) && this.Sets.TryGetValue(set.GetId(), out armorySet) && armorySet[slot].Completed;
	}

	// Token: 0x060030D1 RID: 12497 RVA: 0x00117DF0 File Offset: 0x00115FF0
	public int GetNotificationNumber()
	{
		return (!UIArmory.IsUnlocked) ? 0 : (this.newlyDiscoveredGear.Count + this.newlyCompletedGear.Count + this.newlyCompletedSets.Count);
	}

	// Token: 0x060030D2 RID: 12498 RVA: 0x00117E30 File Offset: 0x00116030
	public void ClearNewlyCompleted()
	{
		int count = this.newlyCompletedSets.Count;
		this.newlyCompletedSets.Clear();
		this.newlyCompletedBlueprintIDs.Clear();
		if (count > 0 && this.onNotificationNumberChanged != null)
		{
			this.onNotificationNumberChanged();
		}
	}

	// Token: 0x060030D3 RID: 12499 RVA: 0x00117E7C File Offset: 0x0011607C
	private void ShowBlueprintToast(BlueprintModel blueprint)
	{
		if (UIArmory.IsUnlocked)
		{
			UIModalModel.ShowNotification("ID_UI_Congratulations", string.Format(GlobalStringData.GetLocalizedString("ID_UI_TOAST_SET_COMPLETED_BODY", true), GlobalStringData.GetLocalizedString(blueprint.displayName, true)), 3f, true, false);
		}
	}

	// Token: 0x04003942 RID: 14658
	public Dictionary<int, SecureCharacterRecordEntryArmory.ArmorySet> Sets;

	// Token: 0x04003943 RID: 14659
	public List<int> newlyCompletedSets = new List<int>();

	// Token: 0x04003944 RID: 14660
	public List<SecureCharacterRecordEntryArmory.ArmorySlot> newlyCompletedGear = new List<SecureCharacterRecordEntryArmory.ArmorySlot>();

	// Token: 0x04003945 RID: 14661
	public List<SecureCharacterRecordEntryArmory.ArmorySlot> newlyDiscoveredGear = new List<SecureCharacterRecordEntryArmory.ArmorySlot>();

	// Token: 0x04003946 RID: 14662
	public HashSet<int> newlyCompletedBlueprintIDs = new HashSet<int>();

	// Token: 0x04003947 RID: 14663
	private bool _dictionariesInitialized;

	// Token: 0x020005FA RID: 1530
	public enum eArmorySetStatus
	{
		// Token: 0x04003953 RID: 14675
		Uncompleted,
		// Token: 0x04003954 RID: 14676
		Completed,
		// Token: 0x04003955 RID: 14677
		Rewarded
	}

	// Token: 0x020005FB RID: 1531
	public class ArmorySet
	{
		// Token: 0x060030D4 RID: 12500 RVA: 0x00117EC0 File Offset: 0x001160C0
		public ArmorySet(ArmorySetModel setModel, SecureCharacterRecordEntryArmory.eArmorySetStatus status, bool setCompletionRewarded)
		{
			this._armorySetId = setModel.GetId();
			this.Status = status;
			this.completionRewarded = setCompletionRewarded;
			int num = (setModel.Type != ArmorySetModel.eArmorySetType.Armor) ? ((setModel.Type != ArmorySetModel.eArmorySetType.Ability) ? 1 : setModel.models.Count) : 7;
			this.Slots = new SecureCharacterRecordEntryArmory.ArmorySlot[num];
			for (int i = 0; i < num; i++)
			{
				this.Slots[i].slotSetId = setModel.GetId();
				this.Slots[i].slotId = ((setModel.type != ArmorySetModel.eArmorySetType.Armor && setModel.type != ArmorySetModel.eArmorySetType.Ability) ? ((setModel.type != ArmorySetModel.eArmorySetType.Weapon) ? 0 : 5) : i);
			}
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x060030D5 RID: 12501 RVA: 0x00117F94 File Offset: 0x00116194
		public ArmorySetModel armorySet
		{
			get
			{
				if (this._armorySetId != 0)
				{
					return ArmorySetCatalog.Instance.GetModel(this._armorySetId);
				}
				return null;
			}
		}

		// Token: 0x1700070C RID: 1804
		public SecureCharacterRecordEntryArmory.ArmorySlot this[int index]
		{
			get
			{
				for (int i = 0; i < this.Slots.Length; i++)
				{
					if (this.Slots[i].slotId == index)
					{
						return this.Slots[i];
					}
				}
				return this.Slots[0];
			}
			set
			{
				bool flag = false;
				for (int i = 0; i < this.Slots.Length; i++)
				{
					if (this.Slots[i].slotId == index)
					{
						flag = true;
						this.Slots[i] = value;
						break;
					}
				}
				if (!flag)
				{
					this.Slots[0] = value;
				}
			}
		}

		// Token: 0x04003956 RID: 14678
		private int _armorySetId;

		// Token: 0x04003957 RID: 14679
		public SecureCharacterRecordEntryArmory.eArmorySetStatus Status;

		// Token: 0x04003958 RID: 14680
		public bool completionRewarded;

		// Token: 0x04003959 RID: 14681
		private SecureCharacterRecordEntryArmory.ArmorySlot[] Slots;
	}

	// Token: 0x020005FC RID: 1532
	public struct ArmorySlot : IEquatable<SecureCharacterRecordEntryArmory.ArmorySlot>
	{
		// Token: 0x060030D8 RID: 12504 RVA: 0x00118084 File Offset: 0x00116284
		public ArmorySlot(int armorySetId, int slot, Hashtable data)
		{
			this.slotSetId = armorySetId;
			this.slotId = slot;
			this.Discovered = Dot.Bool("discovered", data, false);
			this.Completed = Dot.Bool("completed", data, false);
			this.DiscoveryRewarded = Dot.Bool("discoveryRewarded", data, false);
			this.CompletionRewarded = Dot.Bool("completionRewarded", data, false);
		}

		// Token: 0x060030D9 RID: 12505 RVA: 0x001180E8 File Offset: 0x001162E8
		public GearModel GetGear()
		{
			return ArmorySetCatalog.Instance.GetModel(this.slotSetId).GetMainItemForSlot((eItemSlot)this.slotId);
		}

		// Token: 0x060030DA RID: 12506 RVA: 0x00118108 File Offset: 0x00116308
		public bool Equals(SecureCharacterRecordEntryArmory.ArmorySlot other)
		{
			return this.slotSetId == other.slotSetId && this.slotId == other.slotId;
		}

		// Token: 0x0400395A RID: 14682
		public int slotSetId;

		// Token: 0x0400395B RID: 14683
		public int slotId;

		// Token: 0x0400395C RID: 14684
		public bool Discovered;

		// Token: 0x0400395D RID: 14685
		public bool Completed;

		// Token: 0x0400395E RID: 14686
		public bool DiscoveryRewarded;

		// Token: 0x0400395F RID: 14687
		public bool CompletionRewarded;
	}
}
