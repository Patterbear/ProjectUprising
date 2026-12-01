using System;
using UnityEngine;

// Token: 0x020002ED RID: 749
public class DialogueParticipantEquipment
{
	// Token: 0x060018AE RID: 6318 RVA: 0x000AA424 File Offset: 0x000A8624
	public DialogueParticipantEquipment(AnimationController anim)
	{
		this._animControl = anim;
		ItemInventoryComponent component = this._animControl.gameObject.GetComponent<ItemInventoryComponent>();
		if (component != null)
		{
			this._equipmentSwapSystem = component.EquipmentSwapSystem;
		}
		else
		{
			this._equipmentSwapSystem = this._animControl.gameObject.GetComponentInChildren<EquipmentSwapSystem>();
		}
		this._equipmentModel = EquipmentCatalog.Instance.GetModel("Equipment/Communicator/00001");
	}

	// Token: 0x060018AF RID: 6319 RVA: 0x000AA498 File Offset: 0x000A8698
	public static void Preload()
	{
		EquipmentModel model = EquipmentCatalog.Instance.GetModel("Equipment/Communicator/00001");
		model.rightHandPrefabRef.Preload();
		model.leftHandPrefabRef.Preload();
	}

	// Token: 0x060018B0 RID: 6320 RVA: 0x000AA4CC File Offset: 0x000A86CC
	public void Equip()
	{
		if (!this._isEquipmentAttached)
		{
			this.SetEquipment(this._equipmentModel.GetId(), Equipment.eSlot.Weapon, true);
			this._isEquipmentAttached = true;
		}
	}

	// Token: 0x060018B1 RID: 6321 RVA: 0x000AA4F4 File Offset: 0x000A86F4
	public void UnEquip()
	{
		if (this._isEquipmentAttached)
		{
			this.SetEquipment(0, Equipment.eSlot.Weapon, false);
			this._isEquipmentAttached = false;
		}
	}

	// Token: 0x060018B2 RID: 6322 RVA: 0x000AA514 File Offset: 0x000A8714
	private void SetEquipment(int equipmentId, Equipment.eSlot inSlot, bool shouldScale)
	{
		if (this._equipmentSwapSystem != null)
		{
			this._equipmentSwapSystem.AddSuperficialEquipment(equipmentId, inSlot, shouldScale);
		}
		else
		{
			Debug.LogWarning("Trying to set equipment for " + this._animControl.gameObject.name + ", but it doesn't have an EquipmentSwapSystem component...aborting.");
		}
	}

	// Token: 0x040013EF RID: 5103
	private AnimationController _animControl;

	// Token: 0x040013F0 RID: 5104
	private EquipmentSwapSystem _equipmentSwapSystem;

	// Token: 0x040013F1 RID: 5105
	private bool _isEquipmentAttached;

	// Token: 0x040013F2 RID: 5106
	private EquipmentModel _equipmentModel;
}
