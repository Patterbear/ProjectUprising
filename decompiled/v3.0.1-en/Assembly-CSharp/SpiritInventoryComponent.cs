using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000360 RID: 864
public class SpiritInventoryComponent : BaseComponent
{
	// Token: 0x14000047 RID: 71
	// (add) Token: 0x06001D98 RID: 7576 RVA: 0x000C4F10 File Offset: 0x000C3110
	// (remove) Token: 0x06001D99 RID: 7577 RVA: 0x000C4F2C File Offset: 0x000C312C
	public event Action<SpiritInstance, eSlotNumber> SpiritActivatedEvent;

	// Token: 0x14000048 RID: 72
	// (add) Token: 0x06001D9A RID: 7578 RVA: 0x000C4F48 File Offset: 0x000C3148
	// (remove) Token: 0x06001D9B RID: 7579 RVA: 0x000C4F64 File Offset: 0x000C3164
	public event Action<SpiritInstance> AutoAttackSpiritActivatedEvent;

	// Token: 0x14000049 RID: 73
	// (add) Token: 0x06001D9C RID: 7580 RVA: 0x000C4F80 File Offset: 0x000C3180
	// (remove) Token: 0x06001D9D RID: 7581 RVA: 0x000C4F9C File Offset: 0x000C319C
	public event Action<eSlotNumber> SpiritDeactivatedEvent;

	// Token: 0x1400004A RID: 74
	// (add) Token: 0x06001D9E RID: 7582 RVA: 0x000C4FB8 File Offset: 0x000C31B8
	// (remove) Token: 0x06001D9F RID: 7583 RVA: 0x000C4FD4 File Offset: 0x000C31D4
	public event Action AutoAttackSpiritDeactivatedEvent;

	// Token: 0x1400004B RID: 75
	// (add) Token: 0x06001DA0 RID: 7584 RVA: 0x000C4FF0 File Offset: 0x000C31F0
	// (remove) Token: 0x06001DA1 RID: 7585 RVA: 0x000C500C File Offset: 0x000C320C
	public event Action<SpiritInstance, SpiritInstance> SpiritPowerUpEvent;

	// Token: 0x1400004C RID: 76
	// (add) Token: 0x06001DA2 RID: 7586 RVA: 0x000C5028 File Offset: 0x000C3228
	// (remove) Token: 0x06001DA3 RID: 7587 RVA: 0x000C5044 File Offset: 0x000C3244
	public event Action<SpiritInstance> SpiritEvolveEvent;

	// Token: 0x1400004D RID: 77
	// (add) Token: 0x06001DA4 RID: 7588 RVA: 0x000C5060 File Offset: 0x000C3260
	// (remove) Token: 0x06001DA5 RID: 7589 RVA: 0x000C507C File Offset: 0x000C327C
	public event Action<SpiritInstance> SpiritLootedEvent;

	// Token: 0x1400004E RID: 78
	// (add) Token: 0x06001DA6 RID: 7590 RVA: 0x000C5098 File Offset: 0x000C3298
	// (remove) Token: 0x06001DA7 RID: 7591 RVA: 0x000C50B4 File Offset: 0x000C32B4
	public event Action<SpiritInstance> SpiritAddedToInventoryEvent;

	// Token: 0x1400004F RID: 79
	// (add) Token: 0x06001DA8 RID: 7592 RVA: 0x000C50D0 File Offset: 0x000C32D0
	// (remove) Token: 0x06001DA9 RID: 7593 RVA: 0x000C50EC File Offset: 0x000C32EC
	public event Action ResponseFailureEvent;

	// Token: 0x14000050 RID: 80
	// (add) Token: 0x06001DAA RID: 7594 RVA: 0x000C5108 File Offset: 0x000C3308
	// (remove) Token: 0x06001DAB RID: 7595 RVA: 0x000C5124 File Offset: 0x000C3324
	public event Action SpiritInventoryChangedEvent;

	// Token: 0x14000051 RID: 81
	// (add) Token: 0x06001DAC RID: 7596 RVA: 0x000C5140 File Offset: 0x000C3340
	// (remove) Token: 0x06001DAD RID: 7597 RVA: 0x000C515C File Offset: 0x000C335C
	public event Action SpiritSetSwitchedEvent;

	// Token: 0x17000405 RID: 1029
	// (get) Token: 0x06001DAE RID: 7598 RVA: 0x000C5178 File Offset: 0x000C3378
	// (set) Token: 0x06001DAF RID: 7599 RVA: 0x000C5180 File Offset: 0x000C3380
	public bool IsSelling { get; private set; }

	// Token: 0x17000406 RID: 1030
	// (get) Token: 0x06001DB0 RID: 7600 RVA: 0x000C518C File Offset: 0x000C338C
	public int TempSpiritInventoryCount
	{
		get
		{
			return (this._tempSpiritInventory == null) ? 0 : this._tempSpiritInventory.Count;
		}
	}

	// Token: 0x17000407 RID: 1031
	// (get) Token: 0x06001DB1 RID: 7601 RVA: 0x000C51AC File Offset: 0x000C33AC
	public List<SpiritInstance> TempSpiritInventory
	{
		get
		{
			return this._tempSpiritInventory;
		}
	}

	// Token: 0x17000408 RID: 1032
	// (get) Token: 0x06001DB2 RID: 7602 RVA: 0x000C51B4 File Offset: 0x000C33B4
	public bool IsSpiritInvFull
	{
		get
		{
			return this.GetSpiritInventoryCount() >= this.MaxSpirits;
		}
	}

	// Token: 0x17000409 RID: 1033
	// (get) Token: 0x06001DB3 RID: 7603 RVA: 0x000C51C8 File Offset: 0x000C33C8
	public int MaxSpirits
	{
		get
		{
			return this._characterRecord.SpiritsRecord.maxSpirits;
		}
	}

	// Token: 0x1700040A RID: 1034
	// (get) Token: 0x06001DB4 RID: 7604 RVA: 0x000C51DC File Offset: 0x000C33DC
	public int SpiritCount
	{
		get
		{
			return this._characterRecord.SpiritsRecord.spirits.Count;
		}
	}

	// Token: 0x1700040B RID: 1035
	// (get) Token: 0x06001DB5 RID: 7605 RVA: 0x000C51F4 File Offset: 0x000C33F4
	public bool AreSpiritsOverflowing
	{
		get
		{
			return this._characterRecord.SpiritsRecord.spirits.Count > this._characterRecord.SpiritsRecord.maxSpirits;
		}
	}

	// Token: 0x1700040C RID: 1036
	// (get) Token: 0x06001DB6 RID: 7606 RVA: 0x000C5228 File Offset: 0x000C3428
	public CharacterRecord CurrentCharacterRecord
	{
		get
		{
			return this._characterRecord;
		}
	}

	// Token: 0x1700040D RID: 1037
	// (get) Token: 0x06001DB7 RID: 7607 RVA: 0x000C5230 File Offset: 0x000C3430
	public eClass Class
	{
		get
		{
			return this._class;
		}
	}

	// Token: 0x06001DB8 RID: 7608 RVA: 0x000C5238 File Offset: 0x000C3438
	public void Awake()
	{
		this._viewRPC = base.FindReplicationViewForComponent<SpiritInventoryComponent>();
		this._spiritsAPI = new SpiritsAPI(Hub.Instance.ApiEndPoint);
	}

	// Token: 0x06001DB9 RID: 7609 RVA: 0x000C525C File Offset: 0x000C345C
	public void OnEnable()
	{
		if (this._characterRecord != null)
		{
			this._characterRecord.SpiritsRecord.LoadEvent -= this.OnSpiritsLoad;
			this._characterRecord.SpiritsRecord.LoadEvent += this.OnSpiritsLoad;
		}
	}

	// Token: 0x06001DBA RID: 7610 RVA: 0x000C52AC File Offset: 0x000C34AC
	public void OnDisable()
	{
		if (this._characterRecord != null)
		{
			this._characterRecord.SpiritsRecord.LoadEvent -= this.OnSpiritsLoad;
		}
	}

	// Token: 0x06001DBB RID: 7611 RVA: 0x000C52D8 File Offset: 0x000C34D8
	public void OnDestroy()
	{
		if (this._activeSpirits == null)
		{
			return;
		}
		if (this._activeSpirits.Length <= 0)
		{
			return;
		}
		foreach (SpiritInstance spiritInstance in this._activeSpirits)
		{
			if (spiritInstance != null)
			{
				spiritInstance.ClearBonuses();
			}
		}
	}

	// Token: 0x06001DBC RID: 7612 RVA: 0x000C532C File Offset: 0x000C352C
	public void Initialize(CharacterModel inCharacterModel, bool isUseCharacterRecord, CharacterRecord characterRecord, Hashtable playerAttributes)
	{
		if (isUseCharacterRecord)
		{
			this._characterRecord = characterRecord;
			if (this._characterRecord == null)
			{
				DebugSystem.Log("We can not find current character record", "Inventory", LogType.Error);
			}
			this._characterRecord.SpiritsRecord.Sanitize(this);
		}
		if (this._characterRecord == null)
		{
			this._class = (eClass)Convert.ToInt32(playerAttributes["class"]);
		}
		else
		{
			this._characterRecord.SpiritsRecord.LoadEvent += this.OnSpiritsLoad;
			this._class = this._characterRecord.GeneralRecord.Class;
			StatsComponent component = base.GetComponent<StatsComponent>();
			if (component != null)
			{
				component.ResetResources();
			}
		}
		this.InitializeSpirits();
	}

	// Token: 0x06001DBD RID: 7613 RVA: 0x000C53EC File Offset: 0x000C35EC
	public void OnWeaponChanged()
	{
		SpiritInstance spirit = this.GetSpirit(0, -1);
		if (spirit != null)
		{
			this.AutoAttackSpiritActivatedEvent(spirit);
		}
	}

	// Token: 0x06001DBE RID: 7614 RVA: 0x000C5414 File Offset: 0x000C3614
	public SpiritInstance FixStarterSpirit(SpiritModel starterSpiritModel)
	{
		SpiritInventoryComponent.<FixStarterSpirit>c__AnonStorey1D0 <FixStarterSpirit>c__AnonStorey1D = new SpiritInventoryComponent.<FixStarterSpirit>c__AnonStorey1D0();
		<FixStarterSpirit>c__AnonStorey1D.starterSpiritModel = starterSpiritModel;
		<FixStarterSpirit>c__AnonStorey1D.<>f__this = this;
		Debug.Log("FixStarterSpirit " + <FixStarterSpirit>c__AnonStorey1D.starterSpiritModel.GetName());
		<FixStarterSpirit>c__AnonStorey1D.oldSpirit = null;
		int i;
		for (i = 0; i < this._spiritSets.Length; i++)
		{
			this._spiritSets[i].Each(delegate(int index, SpiritInstance instance)
			{
				if (instance != null && instance.Model != null && <FixStarterSpirit>c__AnonStorey1D.starterSpiritModel.GetId() == instance.Model.GetId())
				{
					Debug.Log(string.Concat(new object[]
					{
						"Found a spirit in slot=",
						index,
						" set=",
						i
					}));
					this.RemoveSpiritInSlot(index, i);
					<FixStarterSpirit>c__AnonStorey1D.oldSpirit = instance;
				}
			});
		}
		if (<FixStarterSpirit>c__AnonStorey1D.oldSpirit != null)
		{
			return <FixStarterSpirit>c__AnonStorey1D.oldSpirit;
		}
		if (this._tempSpiritInventory != null)
		{
			foreach (SpiritInstance spiritInstance in this._tempSpiritInventory)
			{
				if (spiritInstance != null && spiritInstance.Model != null && <FixStarterSpirit>c__AnonStorey1D.starterSpiritModel.GetId() == spiritInstance.Model.GetId())
				{
					Debug.Log("Found a spirit in tempspiritinventory (Not an error)");
					<FixStarterSpirit>c__AnonStorey1D.oldSpirit = spiritInstance;
				}
			}
		}
		if (<FixStarterSpirit>c__AnonStorey1D.oldSpirit != null)
		{
			return <FixStarterSpirit>c__AnonStorey1D.oldSpirit;
		}
		foreach (SpiritInstance spiritInstance2 in this._characterRecord.SpiritsRecord.spirits)
		{
			if (spiritInstance2 != null && spiritInstance2.Model != null && <FixStarterSpirit>c__AnonStorey1D.starterSpiritModel.GetId() == spiritInstance2.Model.GetId())
			{
				Debug.Log("Found a spirit in inventory (Not an error)");
				<FixStarterSpirit>c__AnonStorey1D.oldSpirit = spiritInstance2;
			}
		}
		return <FixStarterSpirit>c__AnonStorey1D.oldSpirit;
	}

	// Token: 0x06001DBF RID: 7615 RVA: 0x000C5634 File Offset: 0x000C3834
	public SpiritInstance SetTemporaryStarterSpirit(SpiritModel starterSpiritModel)
	{
		if (this._starterSpiritInstance != null)
		{
			return null;
		}
		this._starterSpiritInstance = new SpiritInstance(starterSpiritModel);
		this.AddSpiritToInventory(this._starterSpiritInstance, true);
		return this._starterSpiritInstance;
	}

	// Token: 0x06001DC0 RID: 7616 RVA: 0x000C5670 File Offset: 0x000C3870
	public void CommitStarterSpirit(Action onCommitted)
	{
		if (this._starterSpiritInstance != null)
		{
			int starterSpiritEquipmentSlot = -1;
			this._spiritSets[this.CurrentSpiritSet].Each(delegate(int index, SpiritInstance instance)
			{
				if (instance == this._starterSpiritInstance)
				{
					starterSpiritEquipmentSlot = index;
					return;
				}
			});
			if (starterSpiritEquipmentSlot >= 0)
			{
				this.RemoveSpiritInSlot(starterSpiritEquipmentSlot, -1);
			}
			Hashtable hashtable = FusionTelemetry.CreateEventTable(CharacterManager.Instance.CurrentCharacter);
			hashtable["spirit_id"] = this._starterSpiritInstance.Model.GetId();
			hashtable["spirit_name"] = this._starterSpiritInstance.Model.GetName();
			FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.SPIRIT_ACQUISITION, 1, hashtable, false);
			CharacterManager.Instance.SetStarterSpirit(CharacterManager.Instance.CurrentCharacter, this._starterSpiritInstance.Model.GetId(), delegate(SpiritInstance spiritInstance)
			{
				if (spiritInstance == null)
				{
					DebugSystem.LogError("Could not validate starter spirit.");
					this.RemoveSpiritFromInventory(this._starterSpiritInstance);
					if (onCommitted != null)
					{
						onCommitted();
					}
				}
				else
				{
					if (starterSpiritEquipmentSlot >= 0)
					{
						this.SetSpirit(starterSpiritEquipmentSlot, spiritInstance, -1);
					}
					else
					{
						this.RemoveSpiritFromInventory(this._starterSpiritInstance);
					}
					if (onCommitted != null)
					{
						onCommitted();
					}
				}
				this._starterSpiritInstance = null;
			});
		}
		else if (onCommitted != null)
		{
			onCommitted();
		}
	}

	// Token: 0x06001DC1 RID: 7617 RVA: 0x000C5790 File Offset: 0x000C3990
	public void CommitItemsFromDungeon()
	{
		if (this._tempSpiritInventory == null)
		{
			return;
		}
		foreach (SpiritInstance spirit in this._tempSpiritInventory)
		{
			this.AddSpiritToInventory(spirit, true);
		}
		this._tempSpiritInventory = null;
	}

	// Token: 0x1700040E RID: 1038
	// (get) Token: 0x06001DC2 RID: 7618 RVA: 0x000C580C File Offset: 0x000C3A0C
	// (set) Token: 0x06001DC3 RID: 7619 RVA: 0x000C5814 File Offset: 0x000C3A14
	public int CurrentSpiritSet
	{
		get
		{
			return this._currentSpiritSet;
		}
		set
		{
			if (value != this._currentSpiritSet)
			{
				this.SwitchSpiritSet(value);
			}
		}
	}

	// Token: 0x1700040F RID: 1039
	// (get) Token: 0x06001DC4 RID: 7620 RVA: 0x000C582C File Offset: 0x000C3A2C
	public int SpiritCost
	{
		get
		{
			int spiritCost = 0;
			this.EachActiveSpirit(delegate(int i, SpiritInstance spirit)
			{
				if (spirit != null)
				{
					spiritCost += spirit.Model.cost;
				}
			});
			return spiritCost;
		}
	}

	// Token: 0x17000410 RID: 1040
	// (get) Token: 0x06001DC5 RID: 7621 RVA: 0x000C5860 File Offset: 0x000C3A60
	public int MaxSpiritCost
	{
		get
		{
			StatsComponent component = base.GetComponent<StatsComponent>();
			if (component == null)
			{
				return 0;
			}
			return Convert.ToInt32(component.Affinity.Value);
		}
	}

	// Token: 0x06001DC6 RID: 7622 RVA: 0x000C5894 File Offset: 0x000C3A94
	public SpiritInstance GetSpirit(int slotIndex, int setIndex = -1)
	{
		if (slotIndex < 0 || slotIndex >= SecureCharacterRecordEntrySpirits.NumSpiritSlots)
		{
			return null;
		}
		if (setIndex == -1)
		{
			setIndex = this.CurrentSpiritSet;
		}
		return this._spiritSets[setIndex][slotIndex];
	}

	// Token: 0x06001DC7 RID: 7623 RVA: 0x000C58C8 File Offset: 0x000C3AC8
	public bool SetSpirit(SpiritInstance spirit)
	{
		int desiredSlot = spirit.Model.GetDesiredSlot();
		return this.SetSpirit(desiredSlot, spirit, -1);
	}

	// Token: 0x06001DC8 RID: 7624 RVA: 0x000C58EC File Offset: 0x000C3AEC
	public bool SetSpirit(int slotIndex, SpiritInstance spirit, int setIndex = -1)
	{
		if ((slotIndex == 0 && !spirit.Model.equippableInAutoAttack) || (slotIndex != 0 && !spirit.Model.EquippableInSlot(SpiritInventoryComponent.AbilitySlotForSpiritSlot(slotIndex))))
		{
			return false;
		}
		if (setIndex == -1)
		{
			setIndex = this.CurrentSpiritSet;
		}
		if (!this._characterRecord.SpiritsRecord.IsSlotUnlocked(slotIndex))
		{
			return false;
		}
		EventManager.instance.Raise(new SpiritEquippedEvent(spirit, (eSpiritEquipSlotType)slotIndex));
		this._spiritSets[setIndex].Each(delegate(int i, SpiritInstance s)
		{
			if (spirit != null && spirit.IsEqual(s))
			{
				this.RemoveSpiritInSlot(i, setIndex);
			}
		});
		SpiritInstance spirit2 = this.GetSpirit(slotIndex, setIndex);
		int num = (spirit2 == null) ? 0 : spirit2.Model.cost;
		if (this.SpiritCostForSet(setIndex) - num + spirit.Model.cost > this.MaxSpiritCost)
		{
			return false;
		}
		if (spirit2 != null)
		{
			this.RemoveSpiritInSlot(slotIndex, setIndex);
		}
		this.SetSlotInSpiritSet(setIndex, slotIndex, spirit);
		if (setIndex == this.CurrentSpiritSet)
		{
			this.ActivateSpirit(slotIndex, spirit);
		}
		if (spirit != null)
		{
			this._characterRecord.ProgressFlagsRecord.abilitySlotsFilledFlags[slotIndex] = true;
		}
		return true;
	}

	// Token: 0x06001DC9 RID: 7625 RVA: 0x000C5A6C File Offset: 0x000C3C6C
	private void ActivateSpirit(int slotIndex, SpiritInstance spirit)
	{
		if (spirit == null)
		{
			this.DeactivateSpiritInSlot(slotIndex);
			return;
		}
		this.ActivateSpiritRPC(slotIndex, spirit);
		if (this._viewRPC != null)
		{
			this._viewRPC.RPC("ActivateSpiritRPC", RPCMode.Others, new object[]
			{
				slotIndex,
				spirit
			});
		}
		this._characterRecord.ProgressFlagsRecord.abilitySlotsFilledFlags[slotIndex] = true;
	}

	// Token: 0x06001DCA RID: 7626 RVA: 0x000C5AD8 File Offset: 0x000C3CD8
	[FusionRPC]
	private void ActivateSpiritRPC(int slotIndex, SpiritInstance spirit)
	{
		if (this._activeSpirits[slotIndex] != null)
		{
			this.DeactivateSpiritInSlotRPC(slotIndex);
		}
		spirit.ApplyBonuses(base.gameObject);
		this.spiritsInCurrentSet.Add(spirit.UID);
		this.spiritsInSet.Add(spirit.UID);
		this.SetActiveSpirit(slotIndex, spirit);
		this.OnSpiritActivated(spirit, slotIndex);
	}

	// Token: 0x06001DCB RID: 7627 RVA: 0x000C5B38 File Offset: 0x000C3D38
	public void EachActiveSpirit(Action<int, SpiritInstance> action)
	{
		SpiritInventoryComponent.EachActiveSpirit(this._activeSpirits, action);
	}

	// Token: 0x06001DCC RID: 7628 RVA: 0x000C5B48 File Offset: 0x000C3D48
	private static void EachActiveSpirit(SpiritInstance[] activeSpirits, Action<int, SpiritInstance> action)
	{
		int num = 0;
		foreach (SpiritInstance arg in activeSpirits)
		{
			action(num, arg);
			num++;
		}
	}

	// Token: 0x06001DCD RID: 7629 RVA: 0x000C5B80 File Offset: 0x000C3D80
	public SpiritInstance[] GetActiveSpirits()
	{
		return this._activeSpirits.Clone() as SpiritInstance[];
	}

	// Token: 0x06001DCE RID: 7630 RVA: 0x000C5B94 File Offset: 0x000C3D94
	public void RemoveSpiritFromAllSets(SpiritInstance spirit)
	{
		for (int i = 0; i < this._spiritSets.Length; i++)
		{
			this.RemoveSpirit(spirit, i);
		}
	}

	// Token: 0x06001DCF RID: 7631 RVA: 0x000C5BC4 File Offset: 0x000C3DC4
	public void RemoveSpirit(SpiritInstance spirit, int setIndex = -1)
	{
		if (spirit == null)
		{
			return;
		}
		if (setIndex == -1)
		{
			setIndex = this.CurrentSpiritSet;
		}
		SpiritInstance spiritInstance = this._spiritSets[setIndex].Remove(spirit);
		this._characterRecord.SpiritsRecord.UpdateSpiritSet(setIndex, this._spiritSets[setIndex]);
		this.UpdateSpiritInSetFlags();
		if (setIndex == this.CurrentSpiritSet && spiritInstance != null)
		{
			this.DeactivateSpirit(spiritInstance);
		}
	}

	// Token: 0x06001DD0 RID: 7632 RVA: 0x000C5C30 File Offset: 0x000C3E30
	private void DeactivateSpirit(SpiritInstance spirit)
	{
		this.DeactivateSpiritRPC(spirit);
		if (this._viewRPC != null)
		{
			this._viewRPC.RPC("DeactivateSpiritRPC", RPCMode.Others, new object[]
			{
				spirit
			});
		}
	}

	// Token: 0x06001DD1 RID: 7633 RVA: 0x000C5C70 File Offset: 0x000C3E70
	[FusionRPC]
	private void DeactivateSpiritRPC(SpiritInstance spirit)
	{
		for (int i = 0; i < SecureCharacterRecordEntrySpirits.NumSpiritSlots; i++)
		{
			if (this._activeSpirits[i] != null && this._activeSpirits[i].IsEqual(spirit))
			{
				this._activeSpirits[i].RemoveBonuses(base.gameObject);
				this.SetActiveSpirit(i, null);
				this.OnSpiritDeactivated(i);
			}
		}
	}

	// Token: 0x06001DD2 RID: 7634 RVA: 0x000C5CD8 File Offset: 0x000C3ED8
	public void RemoveSpiritInSlot(int slotIndex, int setIndex = -1)
	{
		if (setIndex == -1)
		{
			setIndex = this.CurrentSpiritSet;
		}
		this._spiritSets[setIndex][slotIndex] = null;
		this._characterRecord.SpiritsRecord.UpdateSpiritSet(setIndex, this._spiritSets[setIndex]);
		this.UpdateSpiritInSetFlags();
		if (setIndex == this.CurrentSpiritSet)
		{
			this.DeactivateSpiritInSlot(slotIndex);
		}
	}

	// Token: 0x06001DD3 RID: 7635 RVA: 0x000C5D38 File Offset: 0x000C3F38
	private void DeactivateSpiritInSlot(int slotIndex)
	{
		this.DeactivateSpiritInSlotRPC(slotIndex);
		if (this._viewRPC != null)
		{
			this._viewRPC.RPC("DeactivateSpiritInSlotRPC", RPCMode.Others, new object[]
			{
				slotIndex
			});
		}
	}

	// Token: 0x06001DD4 RID: 7636 RVA: 0x000C5D80 File Offset: 0x000C3F80
	[FusionRPC]
	private void DeactivateSpiritInSlotRPC(int slotIndex)
	{
		if (this._activeSpirits == null || slotIndex < 0 || slotIndex >= this._activeSpirits.Length)
		{
			return;
		}
		if (this._activeSpirits[slotIndex] != null)
		{
			this._activeSpirits[slotIndex].RemoveBonuses(base.gameObject);
			this.SetActiveSpirit(slotIndex, null);
			this.OnSpiritDeactivated(slotIndex);
		}
	}

	// Token: 0x06001DD5 RID: 7637 RVA: 0x000C5DE0 File Offset: 0x000C3FE0
	public int GetSpiritInventoryCount()
	{
		return (this._characterRecord != null) ? this._characterRecord.SpiritsRecord.spirits.Count : 0;
	}

	// Token: 0x06001DD6 RID: 7638 RVA: 0x000C5E14 File Offset: 0x000C4014
	private List<SpiritInstance> GetSpiritInventory()
	{
		return (this._characterRecord != null) ? this._characterRecord.SpiritsRecord.spirits : new List<SpiritInstance>();
	}

	// Token: 0x06001DD7 RID: 7639 RVA: 0x000C5E3C File Offset: 0x000C403C
	public SpiritInstance GetSpiritInstanceByUID(int uid)
	{
		foreach (SpiritInstance spiritInstance in this._characterRecord.SpiritsRecord.spirits)
		{
			if (spiritInstance.UID == uid)
			{
				return spiritInstance;
			}
		}
		return null;
	}

	// Token: 0x06001DD8 RID: 7640 RVA: 0x000C5EBC File Offset: 0x000C40BC
	public List<SpiritInstance> GetSpiritInstancesByModel(SpiritModel model)
	{
		List<SpiritInstance> list = new List<SpiritInstance>();
		foreach (SpiritInstance spiritInstance in this._characterRecord.SpiritsRecord.spirits)
		{
			if (spiritInstance.Model.id == model.id)
			{
				list.Add(spiritInstance);
			}
		}
		return list;
	}

	// Token: 0x06001DD9 RID: 7641 RVA: 0x000C5F4C File Offset: 0x000C414C
	public SpiritInstance GetMaxLevelSpiritOfModel(SpiritModel model)
	{
		SpiritInstance spiritInstance = null;
		int num = 0;
		for (int i = 0; i < this._characterRecord.SpiritsRecord.spirits.Count; i++)
		{
			SpiritInstance spiritInstance2 = this._characterRecord.SpiritsRecord.spirits[i];
			if (spiritInstance2.Model.id == model.id && spiritInstance2.Level < num)
			{
				spiritInstance = spiritInstance2;
				if (spiritInstance.Level == model.maxLevel)
				{
					break;
				}
			}
		}
		return spiritInstance;
	}

	// Token: 0x06001DDA RID: 7642 RVA: 0x000C5FD8 File Offset: 0x000C41D8
	public int GetTotalByModel(SpiritModel model)
	{
		int num = 0;
		foreach (SpiritInstance spiritInstance in this._characterRecord.SpiritsRecord.spirits)
		{
			if (spiritInstance.Model.id == model.id)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06001DDB RID: 7643 RVA: 0x000C6060 File Offset: 0x000C4260
	public SpiritInstance GetSpiritInstanceOfIndex(int index)
	{
		if (this._characterRecord != null && this._characterRecord.SpiritsRecord.spirits.Count > index)
		{
			return this._characterRecord.SpiritsRecord.spirits[index];
		}
		return null;
	}

	// Token: 0x06001DDC RID: 7644 RVA: 0x000C60AC File Offset: 0x000C42AC
	public int GetIndexOfSpiritInstance(SpiritInstance instance)
	{
		if (instance != null && this._characterRecord != null && this._characterRecord.SpiritsRecord.spirits.Count > 0)
		{
			List<SpiritInstance> spirits = this._characterRecord.SpiritsRecord.spirits;
			for (int i = 0; i < spirits.Count; i++)
			{
				if (instance.UID == spirits[i].UID)
				{
					return i;
				}
			}
		}
		return -1;
	}

	// Token: 0x06001DDD RID: 7645 RVA: 0x000C6128 File Offset: 0x000C4328
	public List<SpiritInstance> GetMutableSpiritInventory()
	{
		return (this._characterRecord != null) ? new List<SpiritInstance>(this._characterRecord.SpiritsRecord.spirits) : new List<SpiritInstance>();
	}

	// Token: 0x06001DDE RID: 7646 RVA: 0x000C6160 File Offset: 0x000C4360
	public List<SpiritInstance> GetCurrentSpiritInventory()
	{
		List<SpiritInstance> mutableSpiritInventory = this.GetMutableSpiritInventory();
		mutableSpiritInventory.RemoveAll(new Predicate<SpiritInstance>(this._spiritSets[this.CurrentSpiritSet].GetSpiritList().Contains));
		return mutableSpiritInventory;
	}

	// Token: 0x06001DDF RID: 7647 RVA: 0x000C619C File Offset: 0x000C439C
	public void AddSpiritToInventory(SpiritInstance spirit, bool isNew = true)
	{
		if (this._characterRecord != null)
		{
			this._characterRecord.SpiritsRecord.spirits.Add(spirit);
			this.MarkInventoryChanged();
			if (this.SpiritAddedToInventoryEvent != null)
			{
				this.SpiritAddedToInventoryEvent(spirit);
			}
			if (isNew)
			{
				this._characterRecord.SpiritsRecord.MarkSpiritAsNew(spirit);
			}
			this.MarkSpiritAsSeen(spirit.Model);
		}
	}

	// Token: 0x06001DE0 RID: 7648 RVA: 0x000C620C File Offset: 0x000C440C
	public bool RemoveSpiritFromInventory(SpiritInstance spirit)
	{
		bool result = false;
		if (this._characterRecord != null)
		{
			result = this._characterRecord.SpiritsRecord.spirits.Remove(spirit);
			this.MarkInventoryChanged();
		}
		return result;
	}

	// Token: 0x06001DE1 RID: 7649 RVA: 0x000C6244 File Offset: 0x000C4444
	public void MarkInventoryChanged()
	{
		if (this.SpiritInventoryChangedEvent != null)
		{
			this.SpiritInventoryChangedEvent();
		}
	}

	// Token: 0x06001DE2 RID: 7650 RVA: 0x000C625C File Offset: 0x000C445C
	public void AddSpiritToTemporaryInventory(SpiritInstance spirit)
	{
		if (this._tempSpiritInventory == null)
		{
			this._tempSpiritInventory = new List<SpiritInstance>();
		}
		this._tempSpiritInventory.Add(spirit);
		if (this.SpiritLootedEvent != null)
		{
			this.SpiritLootedEvent(spirit);
		}
	}

	// Token: 0x06001DE3 RID: 7651 RVA: 0x000C6298 File Offset: 0x000C4498
	public bool SpiritCanSwap(SpiritInstance spirit)
	{
		if (spirit == null)
		{
			return true;
		}
		for (int i = 0; i < SecureCharacterRecordEntrySpirits.NumSpiritSlots; i++)
		{
			if (this._activeSpirits[i] == spirit)
			{
				return this.SlotCanSwap(i);
			}
		}
		return true;
	}

	// Token: 0x06001DE4 RID: 7652 RVA: 0x000C62DC File Offset: 0x000C44DC
	public bool SlotCanSwap(int slotIndex)
	{
		if (this._activeSpirits == null || slotIndex < 0 || slotIndex >= this._activeSpirits.Length)
		{
			return true;
		}
		if (this._activeSpirits[slotIndex] != null)
		{
			AbilityComponent component = base.GetComponent<AbilityComponent>();
			eSlotNumber slot = SpiritInventoryComponent.AbilitySlotForSpiritSlot(slotIndex);
			if (component != null && component.AbilitySlotIsBusy(slot))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001DE5 RID: 7653 RVA: 0x000C6344 File Offset: 0x000C4544
	public void PowerUpSpirit(SpiritInstance spirit, IEnumerable<SpiritInstance> sacrifices)
	{
		this._spiritsAPI.PowerUp(CharacterManager.Instance.CurrentCharacter.Id, spirit, sacrifices, delegate(eResponseCode response, SpiritInstance newSpirit, SpiritInstance oldSpirit, long newGoldValue)
		{
			if (response.CheckAndShowModal(null))
			{
				Debug.LogWarning("AppRatingManager substitute needed!");
				EventManager.instance.Raise(new FuseOrPowerUpSpiritEvent());
				this.OnSpiritPowerUp(newSpirit, oldSpirit);
				this.UpdateSpiritInSetFlags();
			}
			else if (this.ResponseFailureEvent != null)
			{
				this.ResponseFailureEvent();
			}
		});
	}

	// Token: 0x06001DE6 RID: 7654 RVA: 0x000C637C File Offset: 0x000C457C
	public void EvolveSpirit(SpiritInstance spirit)
	{
		if (!spirit.CanEvolve)
		{
			DebugSystem.LogError("Attempting to evolve a spirit that can not be evolved!");
			return;
		}
		List<ItemInstance> items = this._characterRecord.EquipmentRecord.GetItems(spirit.Model.itemIngredients, null);
		List<SpiritInstance> spirits = this._characterRecord.SpiritsRecord.GetSpirits(spirit.Model.evolutionIngredients, new List<SpiritInstance>
		{
			spirit
		});
		this._spiritsAPI.Evolve(CharacterManager.Instance.CurrentCharacter.Id, spirit, spirits, items, delegate(eResponseCode response, SpiritInstance newSpirit, long newGoldValue)
		{
			if (response.CheckAndShowModal(null))
			{
				if (newSpirit != null)
				{
					Debug.LogWarning("AppRatingManager substitute needed!");
					EventManager.instance.Raise(new FuseOrPowerUpSpiritEvent());
					this.OnSpiritEvolve(newSpirit);
					this.UpdateSpiritInSetFlags();
				}
			}
			else if (this.ResponseFailureEvent != null)
			{
				this.ResponseFailureEvent();
			}
		});
	}

	// Token: 0x06001DE7 RID: 7655 RVA: 0x000C6410 File Offset: 0x000C4610
	public void SellSpirits(List<SpiritInstance> spirits, Action<bool> onComplete)
	{
		this.IsSelling = true;
		this._spiritsAPI.Sell(CharacterManager.Instance.CurrentCharacter.Id, spirits, delegate(eResponseCode response, long newGoldValue)
		{
			this.IsSelling = false;
			bool flag = response.CheckAndShowModal(null);
			if (flag)
			{
				EventManager.instance.Raise(new SellSpiritEvent());
				FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_Inventory_SellItem, true);
				this.UpdateSpiritInSetFlags();
				this.MarkInventoryChanged();
			}
			else if (this.ResponseFailureEvent != null)
			{
				this.ResponseFailureEvent();
			}
			if (onComplete != null)
			{
				onComplete(flag);
			}
		});
	}

	// Token: 0x06001DE8 RID: 7656 RVA: 0x000C6460 File Offset: 0x000C4660
	public void BuySpiritSlots(Action<eResponseCode, int, int> callback = null)
	{
		this._spiritsAPI.BuySlots(CharacterManager.Instance.CurrentCharacter.Id, delegate(eResponseCode responseCode, int maxItems, int hardCurrency)
		{
			DungeonTelemetryManager dungeonTelemetryManager = DungeonTelemetryManager.Current();
			if (dungeonTelemetryManager != null)
			{
				dungeonTelemetryManager.CountSpiritInventoryPurchase();
			}
			this.MarkInventoryChanged();
			callback(responseCode, maxItems, hardCurrency);
		});
	}

	// Token: 0x06001DE9 RID: 7657 RVA: 0x000C64A8 File Offset: 0x000C46A8
	public List<SpiritInstance> GetSpiritsForEvolution(SpiritInstance spirit)
	{
		List<SpiritInstance> list = new List<SpiritInstance>();
		foreach (SpiritModel model in spirit.Model.evolutionIngredients)
		{
			List<SpiritInstance> spiritsOfModel = this.GetSpiritsOfModel(model);
			foreach (SpiritInstance item in spiritsOfModel)
			{
				if (!list.Contains(item))
				{
					list.Add(item);
					break;
				}
			}
		}
		return list;
	}

	// Token: 0x06001DEA RID: 7658 RVA: 0x000C6584 File Offset: 0x000C4784
	public ItemInstance[] GetItemEvoIngredients(SpiritInstance spirit)
	{
		ItemInventoryComponent component = base.GetComponent<ItemInventoryComponent>();
		ItemInstance[] array = new ItemInstance[spirit.Model.itemIngredients.Count];
		for (int i = 0; i < array.Length; i++)
		{
			List<ItemInstance> itemsOfModel = component.GetItemsOfModel(spirit.Model.itemIngredients[i]);
			foreach (ItemInstance itemInstance in itemsOfModel)
			{
				if (Array.IndexOf<ItemInstance>(array, itemInstance) < 0)
				{
					array[i] = itemInstance;
					break;
				}
			}
		}
		return array;
	}

	// Token: 0x06001DEB RID: 7659 RVA: 0x000C6644 File Offset: 0x000C4844
	public bool HasSeenSpirit(SpiritModel spiritModel)
	{
		return this._characterRecord != null && this._characterRecord.SpiritsRecord.HasSeenSpirit(spiritModel);
	}

	// Token: 0x06001DEC RID: 7660 RVA: 0x000C6664 File Offset: 0x000C4864
	public void MarkSpiritAsSeen(SpiritModel spiritModel)
	{
		if (this._characterRecord == null)
		{
			return;
		}
		this._characterRecord.SpiritsRecord.MarkSpiritAsSeen(spiritModel);
	}

	// Token: 0x06001DED RID: 7661 RVA: 0x000C6684 File Offset: 0x000C4884
	public List<StatModifier> GetCombinedSpiritStatModifiers()
	{
		return SpiritInventoryComponent.GetCombinedSpiritStatModifiers(this._activeSpirits);
	}

	// Token: 0x06001DEE RID: 7662 RVA: 0x000C6694 File Offset: 0x000C4894
	public static List<StatModifier> GetCombinedSpiritStatModifiers(SpiritInstance[] activeSpirits)
	{
		List<StatModifier> combinedList = new List<StatModifier>();
		SpiritInventoryComponent.EachActiveSpirit(activeSpirits, delegate(int i, SpiritInstance spirit)
		{
			if (spirit == null)
			{
				return;
			}
			foreach (StatModifier statModifier in spirit.GetCurrentlyAppliedModifiers())
			{
				bool flag = false;
				foreach (StatModifier statModifier2 in combinedList)
				{
					if (statModifier2.AffectedStat == statModifier.AffectedStat && statModifier2.CombinationType == statModifier.CombinationType)
					{
						flag = true;
						statModifier2.BaseValue += statModifier.Value;
						break;
					}
				}
				if (!flag)
				{
					StatModifier item = new StatModifier(statModifier.Label, statModifier.AffectedStat, statModifier.Value, statModifier.CombinationType);
					combinedList.Add(item);
				}
			}
		});
		return combinedList;
	}

	// Token: 0x06001DEF RID: 7663 RVA: 0x000C66CC File Offset: 0x000C48CC
	private void DestroySpirit(SpiritInstance spirit)
	{
		int num = 0;
		foreach (SpiritSet spiritSet in this._spiritSets)
		{
			int num2 = 0;
			foreach (SpiritInstance spiritInstance in spiritSet)
			{
				if (spiritInstance == spirit)
				{
					this.RemoveSpiritInSlot(num2, num);
				}
				num2++;
			}
			num++;
		}
		this.RemoveSpiritFromInventory(spirit);
	}

	// Token: 0x06001DF0 RID: 7664 RVA: 0x000C6770 File Offset: 0x000C4970
	private void SwitchSpiritSet(int newSetIndex)
	{
		SpiritSet spiritSet = this._spiritSets[this._currentSpiritSet];
		SpiritSet spiritSet2 = this._spiritSets[newSetIndex];
		this._currentSpiritSet = newSetIndex;
		this._characterRecord.SpiritsRecord.SetCurrentSpiritSet(this._currentSpiritSet);
		spiritSet.Each(delegate(int slotIndex, SpiritInstance spirit)
		{
			if (spirit != null)
			{
				this.DeactivateSpirit(spirit);
			}
		});
		spiritSet2.Each(delegate(int slotIndex, SpiritInstance spirit)
		{
			this.ActivateSpirit(slotIndex, spirit);
		});
		this.UpdateSpiritInSetFlags();
		if (this.SpiritSetSwitchedEvent != null)
		{
			this.SpiritSetSwitchedEvent();
		}
	}

	// Token: 0x06001DF1 RID: 7665 RVA: 0x000C67F4 File Offset: 0x000C49F4
	public List<SpiritInstance> GetSpiritsOfModel(SpiritModel model)
	{
		return this.GetSpiritInventory().FindAll((SpiritInstance s) => s != null && s.Model != null && s.Model == model);
	}

	// Token: 0x06001DF2 RID: 7666 RVA: 0x000C6828 File Offset: 0x000C4A28
	private int SpiritCostForSet(int setIndex)
	{
		int num = 0;
		foreach (SpiritInstance spiritInstance in this._spiritSets[setIndex])
		{
			if (spiritInstance != null)
			{
				num += spiritInstance.Model.cost;
			}
		}
		return num;
	}

	// Token: 0x06001DF3 RID: 7667 RVA: 0x000C68A0 File Offset: 0x000C4AA0
	private void OnSpiritActivated(SpiritInstance newSpirit, int slotIndex)
	{
		if (slotIndex == 0 && this.AutoAttackSpiritActivatedEvent != null)
		{
			this.AutoAttackSpiritActivatedEvent(newSpirit);
		}
		eSlotNumber arg = SpiritInventoryComponent.AbilitySlotForSpiritSlot(slotIndex);
		if (this.SpiritActivatedEvent != null)
		{
			this.SpiritActivatedEvent(newSpirit, arg);
		}
	}

	// Token: 0x06001DF4 RID: 7668 RVA: 0x000C68EC File Offset: 0x000C4AEC
	private void OnSpiritDeactivated(int slotIndex)
	{
		if (slotIndex == 0 && this.AutoAttackSpiritDeactivatedEvent != null)
		{
			this.AutoAttackSpiritDeactivatedEvent();
		}
		eSlotNumber obj = SpiritInventoryComponent.AbilitySlotForSpiritSlot(slotIndex);
		if (this.SpiritDeactivatedEvent != null)
		{
			this.SpiritDeactivatedEvent(obj);
		}
	}

	// Token: 0x06001DF5 RID: 7669 RVA: 0x000C6934 File Offset: 0x000C4B34
	private void OnSpiritPowerUp(SpiritInstance newSpirit, SpiritInstance oldSpirit)
	{
		if (this.SpiritPowerUpEvent != null)
		{
			this.SpiritPowerUpEvent(newSpirit, oldSpirit);
		}
	}

	// Token: 0x06001DF6 RID: 7670 RVA: 0x000C6950 File Offset: 0x000C4B50
	private void OnSpiritEvolve(SpiritInstance newSpirit)
	{
		if (this.SpiritEvolveEvent != null)
		{
			this.SpiritEvolveEvent(newSpirit);
		}
	}

	// Token: 0x06001DF7 RID: 7671 RVA: 0x000C696C File Offset: 0x000C4B6C
	public static eSlotNumber AbilitySlotForSpiritSlot(int slotIndex)
	{
		switch (slotIndex)
		{
		case 0:
			return eSlotNumber.None;
		case 1:
			return eSlotNumber.Mobility;
		case 2:
			return eSlotNumber.Charge;
		case 3:
			return eSlotNumber.AOE;
		case 4:
			return eSlotNumber.Ultimate;
		default:
			return eSlotNumber.None;
		}
	}

	// Token: 0x06001DF8 RID: 7672 RVA: 0x000C69A8 File Offset: 0x000C4BA8
	private void OnSpiritsLoad()
	{
		DebugSystem.Log("Spirits loaded, re-initializing", LogType.Log);
		this.InitializeSpirits();
	}

	// Token: 0x06001DF9 RID: 7673 RVA: 0x000C69BC File Offset: 0x000C4BBC
	private void InitializeSpirits()
	{
		if (this._activeSpirits == null)
		{
			this._activeSpirits = new SpiritInstance[SecureCharacterRecordEntrySpirits.NumSpiritSlots];
		}
		if (this._spiritStates == null)
		{
			this._spiritStates = new Hashtable();
			this.ResetAllStates();
		}
		if (this._characterRecord == null)
		{
			return;
		}
		this._currentSpiritSet = this._characterRecord.SpiritsRecord.currentSpiritSet;
		this._spiritSets = new SpiritSet[this._characterRecord.SpiritsRecord.NumSpiritSets];
		for (int i = 0; i < this._characterRecord.SpiritsRecord.NumSpiritSets; i++)
		{
			this._spiritSets[i] = this._characterRecord.SpiritsRecord.GetSpiritSet(i);
		}
		this.SwitchSpiritSet(this.CurrentSpiritSet);
		this.UpdateSpiritInSetFlags();
		this.MarkInventoryChanged();
	}

	// Token: 0x06001DFA RID: 7674 RVA: 0x000C6A90 File Offset: 0x000C4C90
	public void ResetAllStates()
	{
		this.ResetStateList(SpiritInventoryComponent.eSpiritState.Missing);
		this.ResetStateList(SpiritInventoryComponent.eSpiritState.Dead);
		this.ResetStateList(SpiritInventoryComponent.eSpiritState.Found);
	}

	// Token: 0x06001DFB RID: 7675 RVA: 0x000C6AA8 File Offset: 0x000C4CA8
	public void ResetStateList(SpiritInventoryComponent.eSpiritState state)
	{
		this._spiritStates[state] = new List<SpiritInstance>();
	}

	// Token: 0x06001DFC RID: 7676 RVA: 0x000C6AC0 File Offset: 0x000C4CC0
	public void AddToStateList(SpiritInventoryComponent.eSpiritState state, SpiritInstance spirit)
	{
		if (state == SpiritInventoryComponent.eSpiritState.Missing || state == SpiritInventoryComponent.eSpiritState.Dead)
		{
			Leaderboards.ReportCrewLost();
		}
		List<SpiritInstance> list = this._spiritStates[state] as List<SpiritInstance>;
		list.Add(spirit);
	}

	// Token: 0x06001DFD RID: 7677 RVA: 0x000C6B00 File Offset: 0x000C4D00
	public void RemoveFromStateList(SpiritInventoryComponent.eSpiritState state, SpiritInstance spirit)
	{
		List<SpiritInstance> list = this._spiritStates[state] as List<SpiritInstance>;
		list.Remove(spirit);
	}

	// Token: 0x06001DFE RID: 7678 RVA: 0x000C6B2C File Offset: 0x000C4D2C
	public bool IsSpiritInState(SpiritInventoryComponent.eSpiritState state, SpiritInstance spirit)
	{
		List<SpiritInstance> list = (List<SpiritInstance>)this._spiritStates[state];
		foreach (SpiritInstance spiritInstance in list)
		{
			if (spiritInstance.Equals(spirit))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001DFF RID: 7679 RVA: 0x000C6BB4 File Offset: 0x000C4DB4
	public SpiritInventoryComponent.eSpiritState GetStateBySpirit(SpiritInstance spirit)
	{
		foreach (SpiritInventoryComponent.eSpiritState eSpiritState in new List<SpiritInventoryComponent.eSpiritState>
		{
			SpiritInventoryComponent.eSpiritState.Missing,
			SpiritInventoryComponent.eSpiritState.Found,
			SpiritInventoryComponent.eSpiritState.Dead
		})
		{
			if (this.IsSpiritInState(eSpiritState, spirit))
			{
				return eSpiritState;
			}
		}
		return SpiritInventoryComponent.eSpiritState.Invalid;
	}

	// Token: 0x06001E00 RID: 7680 RVA: 0x000C6C40 File Offset: 0x000C4E40
	public SpiritInstance GetSpiritByState(SpiritInventoryComponent.eSpiritState state)
	{
		List<SpiritInstance> list = this._spiritStates[state] as List<SpiritInstance>;
		if (list.Count > 0)
		{
			return list[0];
		}
		return null;
	}

	// Token: 0x06001E01 RID: 7681 RVA: 0x000C6C7C File Offset: 0x000C4E7C
	private void SetSlotInSpiritSet(int setIndex, int slotIndex, SpiritInstance spirit)
	{
		if (this._spiritSets != null && this._characterRecord != null)
		{
			this._spiritSets[setIndex].SetSpirit(slotIndex, spirit);
			this._characterRecord.SpiritsRecord.UpdateSpiritSet(setIndex, this._spiritSets[setIndex]);
			this.UpdateSpiritInSetFlags();
		}
	}

	// Token: 0x06001E02 RID: 7682 RVA: 0x000C6CD0 File Offset: 0x000C4ED0
	public bool IsInCurrentSet(SpiritInstance spirit)
	{
		return this.spiritsInCurrentSet.Contains(spirit.UID);
	}

	// Token: 0x06001E03 RID: 7683 RVA: 0x000C6CE4 File Offset: 0x000C4EE4
	public bool IsInSet(SpiritInstance spirit)
	{
		return this.spiritsInSet.Contains(spirit.UID);
	}

	// Token: 0x06001E04 RID: 7684 RVA: 0x000C6CF8 File Offset: 0x000C4EF8
	public void UpdateSpiritInSetFlags()
	{
		this.spiritsInSet.Clear();
		this.spiritsInCurrentSet.Clear();
		int num = 0;
		if (this._spiritSets != null)
		{
			foreach (SpiritSet spiritSet in this._spiritSets)
			{
				if (spiritSet != null)
				{
					foreach (SpiritInstance spiritInstance in spiritSet)
					{
						if (spiritInstance != null)
						{
							this.spiritsInSet.Add(spiritInstance.UID);
							if (num == this._currentSpiritSet)
							{
								this.spiritsInCurrentSet.Add(spiritInstance.UID);
							}
						}
					}
				}
				num++;
			}
		}
	}

	// Token: 0x06001E05 RID: 7685 RVA: 0x000C6DD8 File Offset: 0x000C4FD8
	private void SetActiveSpirit(int slotIndex, SpiritInstance spirit)
	{
		if (this._activeSpirits == null || slotIndex < 0 || slotIndex >= this._activeSpirits.Length)
		{
			return;
		}
		this._activeSpirits[slotIndex] = spirit;
	}

	// Token: 0x06001E06 RID: 7686 RVA: 0x000C6E10 File Offset: 0x000C5010
	public void ClearLootedSpirits()
	{
		this._tempSpiritInventory = new List<SpiritInstance>();
	}

	// Token: 0x04001730 RID: 5936
	private const int InvalidSlot = -1;

	// Token: 0x04001731 RID: 5937
	private const int AutoAttackSlot = 0;

	// Token: 0x04001732 RID: 5938
	private const int UseCurrentSpiritSet = -1;

	// Token: 0x04001733 RID: 5939
	public const int DefaultMaxSpirits = 20;

	// Token: 0x04001734 RID: 5940
	private ReplicationView _viewRPC;

	// Token: 0x04001735 RID: 5941
	private CharacterRecord _characterRecord;

	// Token: 0x04001736 RID: 5942
	private eClass _class;

	// Token: 0x04001737 RID: 5943
	private SpiritsAPI _spiritsAPI;

	// Token: 0x04001738 RID: 5944
	private SpiritInstance[] _activeSpirits;

	// Token: 0x04001739 RID: 5945
	private SpiritSet[] _spiritSets;

	// Token: 0x0400173A RID: 5946
	private List<SpiritInstance> _tempSpiritInventory;

	// Token: 0x0400173B RID: 5947
	private int _currentSpiritSet;

	// Token: 0x0400173C RID: 5948
	private Hashtable _spiritStates;

	// Token: 0x0400173D RID: 5949
	private SpiritInstance _starterSpiritInstance;

	// Token: 0x0400173E RID: 5950
	private List<int> spiritsInSet = new List<int>();

	// Token: 0x0400173F RID: 5951
	private List<int> spiritsInCurrentSet = new List<int>();

	// Token: 0x02000361 RID: 865
	public enum eSpiritState
	{
		// Token: 0x0400174D RID: 5965
		Invalid,
		// Token: 0x0400174E RID: 5966
		Missing,
		// Token: 0x0400174F RID: 5967
		Found,
		// Token: 0x04001750 RID: 5968
		Dead
	}
}
