using System;
using System.Collections.Generic;
using EB;
using Shared;
using UnityEngine;

// Token: 0x02000A67 RID: 2663
[Tutorial("CrewMemberInventory", null, null, false, -1, null)]
public class SpiritMissionDragDropInventoryUIComponent : FusionDragDropInventory<SpiritInstance>
{
	// Token: 0x060051A0 RID: 20896 RVA: 0x001A3B38 File Offset: 0x001A1D38
	public void InitCrewAbilityActiveVFX()
	{
		if (this.detailsController.mission == null)
		{
			return;
		}
		FusionMissionData spiritMissionData = SpiritMissionHelper.GetSpiritMissionData(this.detailsController.mission);
		eStatType? strongAgainstStat = this.detailsController.mission.Type.GetStrongAgainstStat();
		List<SpiritModel.eBackground> backgroundWeaknesses = this.detailsController.mission.BackgroundWeaknesses;
		List<SpiritModel.eGender> genderWeaknesses = this.detailsController.mission.GenderWeaknesses;
		List<SpiritModel.eType> typeWeaknesses = this.detailsController.mission.TypeWeaknesses;
		List<eElement> elementWeaknesses = this.detailsController.mission.ElementWeaknesses;
		for (int i = 0; i < this._infoList.Count; i++)
		{
			SpiritItemController spiritItemController = this._infoList[i].gearController as SpiritItemController;
			spiritItemController.showVFX = false;
			List<StatModifierModel> statModifiers = spiritItemController.GearInstance.Model.statModifiers;
			for (int j = 0; j < statModifiers.Count; j++)
			{
				if (statModifiers[j].affectedStat == strongAgainstStat || (statModifiers[j].affectedStat == eStatType.StrongOnFactionMissions && statModifiers[j].parameter == spiritMissionData.faction))
				{
					spiritItemController.showVFX = true;
					break;
				}
			}
			spiritItemController.showHighlight = false;
			if (backgroundWeaknesses.Contains(spiritItemController.GearInstance.Model.background) || genderWeaknesses.Contains(spiritItemController.GearInstance.Model.gender) || typeWeaknesses.Contains(spiritItemController.GearInstance.Model.spiritType) || elementWeaknesses.Contains(spiritItemController.GearInstance.Model.element))
			{
				spiritItemController.showHighlight = true;
			}
			spiritItemController.UpdateSpiritMatchMissionVFX();
		}
	}

	// Token: 0x060051A1 RID: 20897 RVA: 0x001A3D20 File Offset: 0x001A1F20
	public void ToggleToObserve()
	{
		this._currentDisplayMode = eGearDisplayMode.SpiritMissionViewScreen;
		this.UpdateInventory();
	}

	// Token: 0x060051A2 RID: 20898 RVA: 0x001A3D30 File Offset: 0x001A1F30
	public void ToggleToEdit()
	{
		this._currentDisplayMode = eGearDisplayMode.SpiritMissionListScreen;
		this.UpdateInventory();
	}

	// Token: 0x060051A3 RID: 20899 RVA: 0x001A3D40 File Offset: 0x001A1F40
	protected override void OnSortTypeChanged()
	{
		base.OnSortTypeChanged();
		SpiritMissionDragDropInventoryUIComponent.savedSortType = base.SortType;
		SpiritMissionDragDropInventoryUIComponent.savedSortUp = base.SortUp;
	}

	// Token: 0x060051A4 RID: 20900 RVA: 0x001A3D60 File Offset: 0x001A1F60
	protected override void Awake()
	{
		base.Awake();
		this._currentDisplayMode = eGearDisplayMode.SpiritMissionListScreen;
		this.dragLimit = 20;
		if (this._spiritInventoryComponent != null)
		{
			this._spiritInventoryComponent.SpiritInventoryChangedEvent += base.ForceUpdateInventory;
		}
		this._crewAbilityActiveVFXPrefab = Assets.Load<GameObject>("Bundles/VFX/FX_SWAT_UI/SW_FX_UI_Crew_Ability_Active");
	}

	// Token: 0x060051A5 RID: 20901 RVA: 0x001A3DBC File Offset: 0x001A1FBC
	protected override void Start()
	{
		base.Start();
		if (this._currentDisplayMode == eGearDisplayMode.SpiritMissionListScreen)
		{
			this.InitCrewAbilityActiveVFX();
		}
	}

	// Token: 0x060051A6 RID: 20902 RVA: 0x001A3DD8 File Offset: 0x001A1FD8
	protected override FusionDragDropInventory.eSortType GetDefaultSortType()
	{
		return SpiritMissionDragDropInventoryUIComponent.savedSortType;
	}

	// Token: 0x060051A7 RID: 20903 RVA: 0x001A3DE0 File Offset: 0x001A1FE0
	protected override bool ShouldSortUpByDefault()
	{
		return SpiritMissionDragDropInventoryUIComponent.savedSortUp;
	}

	// Token: 0x060051A8 RID: 20904 RVA: 0x001A3DE8 File Offset: 0x001A1FE8
	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (this._spiritInventoryComponent != null)
		{
			this._spiritInventoryComponent.SpiritInventoryChangedEvent -= base.ForceUpdateInventory;
		}
		Assets.Unload(this._crewAbilityActiveVFXPrefab);
	}

	// Token: 0x17000D11 RID: 3345
	// (get) Token: 0x060051A9 RID: 20905 RVA: 0x001A3E30 File Offset: 0x001A2030
	protected override eGearDisplayMode MainDisplayMode
	{
		get
		{
			return this._currentDisplayMode;
		}
	}

	// Token: 0x060051AA RID: 20906 RVA: 0x001A3E38 File Offset: 0x001A2038
	public override void ReturnToList(GearController controller)
	{
		this.detailsController.RemoveSpirit((controller as GearController<SpiritInstance>).GearInstance);
	}

	// Token: 0x060051AB RID: 20907 RVA: 0x001A3E50 File Offset: 0x001A2050
	public override void HandleAutoEquip(GearController<SpiritInstance> gear)
	{
		this.detailsController.ToggleSpirit(gear.GearInstance);
	}

	// Token: 0x060051AC RID: 20908 RVA: 0x001A3E64 File Offset: 0x001A2064
	protected override IComparer<SpiritInstance> GetComparer()
	{
		return new SpiritComparer(this);
	}

	// Token: 0x060051AD RID: 20909 RVA: 0x001A3E6C File Offset: 0x001A206C
	protected override List<SpiritInstance> GetGearInventory()
	{
		return this._spiritInventoryComponent.GetMutableSpiritInventory();
	}

	// Token: 0x060051AE RID: 20910 RVA: 0x001A3E7C File Offset: 0x001A207C
	protected override int GetGearInventoryCount(bool filtered = false)
	{
		return this._spiritInventoryComponent.GetSpiritInventoryCount();
	}

	// Token: 0x060051AF RID: 20911 RVA: 0x001A3E8C File Offset: 0x001A208C
	protected override int GetMaxGearAmount()
	{
		return this._spiritInventoryComponent.GetSpiritInventoryCount();
	}

	// Token: 0x060051B0 RID: 20912 RVA: 0x001A3E9C File Offset: 0x001A209C
	public override void UpdateInventory()
	{
		base.UpdateInventory();
		this.detailsController.RefreshSelectedSpirits();
		if (this._currentDisplayMode == eGearDisplayMode.SpiritMissionListScreen)
		{
			this.InitCrewAbilityActiveVFX();
		}
	}

	// Token: 0x04005620 RID: 22048
	public static FusionDragDropInventory.eSortType savedSortType = FusionDragDropInventory.eSortType.Status;

	// Token: 0x04005621 RID: 22049
	public static bool savedSortUp;

	// Token: 0x04005622 RID: 22050
	public SpiritMissionDetailsUIController detailsController;

	// Token: 0x04005623 RID: 22051
	private eGearDisplayMode _currentDisplayMode;

	// Token: 0x04005624 RID: 22052
	private GameObject _crewAbilityActiveVFXPrefab;
}
