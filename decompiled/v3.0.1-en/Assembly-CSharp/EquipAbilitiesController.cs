using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000741 RID: 1857
[Tutorial("Abilities Inventory", null, null, false, -1, null)]
public class EquipAbilitiesController : FusionDragDropInventory<AbilityInstance>
{
	// Token: 0x1700075C RID: 1884
	// (get) Token: 0x0600365E RID: 13918 RVA: 0x001321B0 File Offset: 0x001303B0
	protected override eGearDisplayMode MainDisplayMode
	{
		get
		{
			return eGearDisplayMode.EquipSpiritsListScreen;
		}
	}

	// Token: 0x0600365F RID: 13919 RVA: 0x001321B4 File Offset: 0x001303B4
	public override IEnumerator OnClosed()
	{
		base.OnClosed();
		this._abilityComponent.ClearNewAbilities(false);
		this._abilityComponent.SaveAbilities();
		UnityEngine.Object.Destroy(base.gameObject);
		yield break;
	}

	// Token: 0x06003660 RID: 13920 RVA: 0x001321D0 File Offset: 0x001303D0
	protected override FusionDragDropInventory.eSortType GetDefaultSortType()
	{
		return FusionDragDropInventory.eSortType.Name;
	}

	// Token: 0x06003661 RID: 13921 RVA: 0x001321D4 File Offset: 0x001303D4
	protected override List<AbilityInstance> GetGearInventory()
	{
		if (this._abilityComponent == null)
		{
			DebugSystem.LogError("AbilityComponent is null, unable to get abilities!");
			return new List<AbilityInstance>();
		}
		return this._abilityComponent.GetMutableAbilities();
	}

	// Token: 0x06003662 RID: 13922 RVA: 0x00132210 File Offset: 0x00130410
	protected override int GetGearInventoryCount(bool filtered = false)
	{
		if (filtered)
		{
			return this.GetGearInventory().FindAll(this.GetFilterPredicate()).Count;
		}
		return this._abilityComponent.GetAbilitiesCount();
	}

	// Token: 0x06003663 RID: 13923 RVA: 0x00132248 File Offset: 0x00130448
	protected override int GetMaxGearAmount()
	{
		return int.MaxValue;
	}

	// Token: 0x06003664 RID: 13924 RVA: 0x00132250 File Offset: 0x00130450
	protected override IComparer<AbilityInstance> GetComparer()
	{
		return new AbilityComparer(this);
	}

	// Token: 0x06003665 RID: 13925 RVA: 0x00132258 File Offset: 0x00130458
	protected override void OnFilterTypeChanged()
	{
		foreach (AbilitySlotController abilitySlotController in this.slotGroup.slots)
		{
			abilitySlotController.UpdateState();
		}
		base.CacheInventory();
		Coroutines.NextFrame(delegate
		{
			if (this == null)
			{
				return;
			}
			this._scrollView.ResetPosition();
		});
	}

	// Token: 0x04003EF2 RID: 16114
	public FusionDragDropInventory.eSortType defaultSortType = FusionDragDropInventory.eSortType.Name;

	// Token: 0x02000742 RID: 1858
	[Flags]
	public enum eFilterType
	{
		// Token: 0x04003EF4 RID: 16116
		All = 0,
		// Token: 0x04003EF5 RID: 16117
		SlotAutoAttack = 1,
		// Token: 0x04003EF6 RID: 16118
		SlotMobility = 2,
		// Token: 0x04003EF7 RID: 16119
		SlotCharge = 4,
		// Token: 0x04003EF8 RID: 16120
		SlotAOE = 8,
		// Token: 0x04003EF9 RID: 16121
		SlotUltimate = 16,
		// Token: 0x04003EFA RID: 16122
		SlotPassive = 32,
		// Token: 0x04003EFB RID: 16123
		SlotPassive2 = 64
	}
}
