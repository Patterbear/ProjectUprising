using System;
using UnityEngine;

// Token: 0x0200073E RID: 1854
public class AbilitySlotGroupController : SlotGroupController<AbilityInstance>
{
	// Token: 0x0600364D RID: 13901 RVA: 0x00131D4C File Offset: 0x0012FF4C
	protected override AbilityInstance[] GetSlotContents()
	{
		return (!(this._abilityComponent != null)) ? null : this._abilityComponent.ActiveAbilities;
	}

	// Token: 0x0600364E RID: 13902 RVA: 0x00131D7C File Offset: 0x0012FF7C
	protected override void UnequipGearOnSlot(AbilityInstance instance, int slot)
	{
		if (instance != null)
		{
			this._abilityComponent.UnequipAbility(instance.Model.slotNumber);
		}
		else
		{
			Debug.LogError("AbilityInstance passed is null!");
		}
	}

	// Token: 0x0600364F RID: 13903 RVA: 0x00131DAC File Offset: 0x0012FFAC
	protected override void EquipGearOnSlot(AbilityInstance instance, int slot)
	{
		if (instance != null)
		{
			this._abilityComponent.EquipAbility(instance, instance.Model.slotNumber);
		}
		else
		{
			Debug.LogError("AbilityInstance passed is null!");
		}
	}

	// Token: 0x06003650 RID: 13904 RVA: 0x00131DE8 File Offset: 0x0012FFE8
	public override void OnDragDropStart(AbilityInstance gear)
	{
		base.OnDragDropStart(gear);
		this.FadeSlots(gear.Model.slotNumber);
	}

	// Token: 0x06003651 RID: 13905 RVA: 0x00131E04 File Offset: 0x00130004
	public override void OnDragDropEnd()
	{
		base.OnDragDropEnd();
		this.ShowSlots();
	}

	// Token: 0x06003652 RID: 13906 RVA: 0x00131E14 File Offset: 0x00130014
	private void ShowSlots()
	{
		foreach (SlotController<AbilityInstance> slotController in this.slots)
		{
			AbilitySlotController abilitySlotController = slotController as AbilitySlotController;
			abilitySlotController.container.alpha = 1f;
			abilitySlotController.UpdateState();
		}
	}

	// Token: 0x06003653 RID: 13907 RVA: 0x00131E60 File Offset: 0x00130060
	private void FadeSlots(eSlotNumber slotToCheck)
	{
		foreach (SlotController<AbilityInstance> slotController in this.slots)
		{
			AbilitySlotController abilitySlotController = slotController as AbilitySlotController;
			bool flag = slotController.SlotNumber == (int)slotToCheck;
			abilitySlotController.container.alpha = ((!flag) ? 0.5f : 1f);
			if (flag && slotController.GearInstance == null)
			{
				abilitySlotController.feedbackLabel.text = "ID_UI_DROPTOSELECT";
			}
		}
	}
}
