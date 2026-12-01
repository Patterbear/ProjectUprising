using System;
using UnityEngine;

// Token: 0x02000AEE RID: 2798
public class UIEquipmentComponent : MonoBehaviour
{
	// Token: 0x17000DA8 RID: 3496
	// (get) Token: 0x06005592 RID: 21906 RVA: 0x001B8D00 File Offset: 0x001B6F00
	public EquipmentSwapSystem EquipmentSwapSystem
	{
		get
		{
			return this._equipmentSwapSystem;
		}
	}

	// Token: 0x06005593 RID: 21907 RVA: 0x001B8D08 File Offset: 0x001B6F08
	public void Initialize(CharacterModel inCharacterModel, eClass characterClass, eGender characterGender, CharacterRecord characterRecord, bool hideHelm)
	{
		this._equipmentSwapSystem = base.gameObject.GetComponentInChildren<EquipmentSwapSystem>();
		if (this._equipmentSwapSystem == null)
		{
			Debug.LogError("You need to put EquipmentSwapSystem in character model");
			return;
		}
		this._characterRecord = characterRecord;
		this._class = characterClass;
		this._gender = characterGender;
		eItemSlot[] array = new eItemSlot[]
		{
			eItemSlot.Helm,
			eItemSlot.Chest,
			eItemSlot.Glove,
			eItemSlot.Leg,
			eItemSlot.Weapon
		};
		foreach (eItemSlot eItemSlot in array)
		{
			this._newCharacterEquipNames[(int)eItemSlot] = this._class.GetDefaultEquipmentName(eItemSlot);
		}
		DyeModel model;
		DyeModel model2;
		DyeModel model3;
		if (this._characterRecord == null)
		{
			model = DyeCatalog.Instance.GetModel("Default Skin");
			model2 = DyeCatalog.Instance.GetModel("Default Hair");
			model3 = DyeCatalog.Instance.GetModel("Default Armor");
		}
		else
		{
			model = DyeCatalog.Instance.GetModel(this._characterRecord.CustomizationRecord.skinDyeID);
			model2 = DyeCatalog.Instance.GetModel(this._characterRecord.CustomizationRecord.hairDyeID);
			model3 = DyeCatalog.Instance.GetModel(this._characterRecord.CustomizationRecord.armorDyeID);
		}
		this._equipmentSwapSystem.InitBaseEquipment(this._gender, characterClass);
		this._equipmentSwapSystem.SetSkin(model);
		this._equipmentSwapSystem.SetHairDye(model2);
		if (CharacterConstants.CharactersHaveArmorDye)
		{
			this._equipmentSwapSystem.SetArmorDye(model3);
		}
		if (this._characterRecord != null)
		{
			if (this._characterRecord.CustomizationRecord.hairID != 0)
			{
				this.SetHair(this._characterRecord.CustomizationRecord.hairID, false);
			}
			if (this._characterRecord.CustomizationRecord.headID != 0)
			{
				this.SetEquipment(this._characterRecord.CustomizationRecord.headID, Equipment.eSlot.Head, false);
			}
			if (this._characterRecord.CustomizationRecord.faceID != 0)
			{
				this.SetFace(this._characterRecord.CustomizationRecord.faceID, false);
			}
			if (this._characterRecord.CustomizationRecord.tattooID != 0)
			{
				this.SetTattoo(this._characterRecord.CustomizationRecord.tattooID, false);
			}
			this.SetTattooDye(this._characterRecord.CustomizationRecord.tattooDye, false);
			if (this._characterRecord.CustomizationRecord.armorDyeID != 0)
			{
				this.SetTattooDye(this._characterRecord.CustomizationRecord.armorDyeID, false);
			}
			for (int j = 0; j < SecureCharacterRecordEntryEquipment.NumItemSlots; j++)
			{
				if (j != 3 || !hideHelm)
				{
					ItemInstance equippedItemBySlot = this._characterRecord.EquipmentRecord.GetEquippedItemBySlot((eItemSlot)j);
					if (equippedItemBySlot != null)
					{
						if (equippedItemBySlot.Model == null)
						{
							Debug.LogWarning("Inventory item has an invalid ItemModel");
						}
						else if (equippedItemBySlot.Model.itemArt == null)
						{
							Debug.LogError("Inventory item has no item art.");
						}
						else
						{
							this.SetEquipment(equippedItemBySlot.Model.itemArt.id, equippedItemBySlot.Model.itemArt.slot, false);
						}
					}
				}
			}
			this._equipmentSwapSystem.SetHideHelm(this._characterRecord.CustomizationRecord.GetHelmHidden());
			this._equipmentSwapSystem.SetHideBackpack(this._characterRecord.CustomizationRecord.GetHideBackpack());
		}
	}

	// Token: 0x06005594 RID: 21908 RVA: 0x001B9070 File Offset: 0x001B7270
	public bool SetEquipment(int inID, Equipment.eSlot inEquipmentSlot, bool inSaveRecord = false)
	{
		if (!this._equipmentSwapSystem)
		{
			return false;
		}
		EquipmentSwapSystem.eSwapResult eSwapResult = this._equipmentSwapSystem.SwapEquipment(inID, inEquipmentSlot);
		if (eSwapResult == EquipmentSwapSystem.eSwapResult.Success && this._characterRecord != null && inSaveRecord && inEquipmentSlot == Equipment.eSlot.Head)
		{
			this._characterRecord.CustomizationRecord.headID = inID;
		}
		return eSwapResult == EquipmentSwapSystem.eSwapResult.Success || eSwapResult == EquipmentSwapSystem.eSwapResult.RepeatedEquipment;
	}

	// Token: 0x06005595 RID: 21909 RVA: 0x001B90DC File Offset: 0x001B72DC
	public Equipment GetEquipment(Equipment.eSlot inEquipmentSlot)
	{
		return this._equipmentSwapSystem.GetEquipment(inEquipmentSlot);
	}

	// Token: 0x06005596 RID: 21910 RVA: 0x001B90EC File Offset: 0x001B72EC
	public bool SetHair(int inHair, bool inSaveRecord = false)
	{
		if (this._equipmentSwapSystem == null)
		{
			return false;
		}
		EquipmentSwapSystem.eSwapResult eSwapResult = this._equipmentSwapSystem.SwapHair(inHair);
		if (eSwapResult == EquipmentSwapSystem.eSwapResult.Success && this._characterRecord != null && inSaveRecord)
		{
			this._characterRecord.CustomizationRecord.hairID = inHair;
		}
		return eSwapResult == EquipmentSwapSystem.eSwapResult.Success || eSwapResult == EquipmentSwapSystem.eSwapResult.RepeatedEquipment;
	}

	// Token: 0x06005597 RID: 21911 RVA: 0x001B9150 File Offset: 0x001B7350
	public void UpdateEquipment(bool isEquip, ItemInstance item, eItemSlot inSlot)
	{
		if (isEquip)
		{
			if (item != null && item.Model.itemArt != null && this.SetEquipment(item.Model.itemArt.id, item.Model.itemArt.slot, false))
			{
				Equipment equipment = this._equipmentSwapSystem.GetEquipment(item.Model.itemArt.slot);
				if (equipment != null)
				{
					equipment.SetGameObjectLayer(GameEngine.Instance.inSceneUILayer);
				}
			}
		}
		else if (item.Model.itemArt != null)
		{
			this._equipmentSwapSystem.SwapEquipment(null, item.Model.itemArt.slot);
		}
	}

	// Token: 0x06005598 RID: 21912 RVA: 0x001B9218 File Offset: 0x001B7418
	public void SetSkin(DyeModel inSkin, bool inSaveRecord = false)
	{
		if (this._equipmentSwapSystem)
		{
			this._equipmentSwapSystem.SetSkin(inSkin);
			if (this._characterRecord != null && inSaveRecord)
			{
				this._characterRecord.CustomizationRecord.skinDyeID = inSkin.GetId();
			}
		}
	}

	// Token: 0x06005599 RID: 21913 RVA: 0x001B9268 File Offset: 0x001B7468
	public void SetHairDye(DyeModel inHairDye, bool inSaveRecord = false)
	{
		if (this._equipmentSwapSystem)
		{
			this._equipmentSwapSystem.SetHairDye(inHairDye);
			if (this._characterRecord != null && inSaveRecord)
			{
				this._characterRecord.CustomizationRecord.hairDyeID = inHairDye.GetId();
			}
		}
	}

	// Token: 0x0600559A RID: 21914 RVA: 0x001B92B8 File Offset: 0x001B74B8
	public void SetArmorDye(DyeModel inArmorDye, bool inSaveRecord = false)
	{
		if (this._equipmentSwapSystem && CharacterConstants.CharactersHaveArmorDye)
		{
			this._equipmentSwapSystem.SetArmorDye(inArmorDye);
			if (this._characterRecord != null && inSaveRecord)
			{
				this._characterRecord.CustomizationRecord.armorDyeID = inArmorDye.GetId();
			}
		}
	}

	// Token: 0x0600559B RID: 21915 RVA: 0x001B9314 File Offset: 0x001B7514
	public void SetTattooDye(Color inTattooDye, bool inSaveRecord = false)
	{
		if (this._equipmentSwapSystem)
		{
			this._equipmentSwapSystem.SetTattooDye(inTattooDye);
			if (this._characterRecord != null && inSaveRecord)
			{
				this._characterRecord.CustomizationRecord.tattooDye = inTattooDye;
			}
		}
	}

	// Token: 0x0600559C RID: 21916 RVA: 0x001B9360 File Offset: 0x001B7560
	public void SetTattooDye(int inTattooDyeId, bool inSaveRecord = false)
	{
		if (this._equipmentSwapSystem)
		{
			this._equipmentSwapSystem.SetTattooDye(inTattooDyeId);
			if (this._characterRecord != null && inSaveRecord)
			{
				this._characterRecord.CustomizationRecord.armorDyeID = inTattooDyeId;
			}
		}
	}

	// Token: 0x0600559D RID: 21917 RVA: 0x001B93AC File Offset: 0x001B75AC
	public void SetTattooDye(DyeModel inTattooDye, bool inSaveRecord = false)
	{
		if (this._equipmentSwapSystem)
		{
			this._equipmentSwapSystem.SetTattooDye(inTattooDye);
			if (this._characterRecord != null && inSaveRecord)
			{
				this._characterRecord.CustomizationRecord.armorDyeID = inTattooDye.GetId();
			}
		}
	}

	// Token: 0x0600559E RID: 21918 RVA: 0x001B93FC File Offset: 0x001B75FC
	public void SetFace(int inFaceID, bool inSaveRecord = false)
	{
		if (this._equipmentSwapSystem)
		{
			this._equipmentSwapSystem.SetFace(inFaceID);
			if (this._characterRecord != null && inSaveRecord)
			{
				this._characterRecord.CustomizationRecord.faceID = inFaceID;
			}
		}
	}

	// Token: 0x0600559F RID: 21919 RVA: 0x001B9448 File Offset: 0x001B7648
	public void SetTattoo(int inTattooId, bool inSaveRecord = false)
	{
		if (this._equipmentSwapSystem)
		{
			this._equipmentSwapSystem.SetTattoo(inTattooId);
			if (this._characterRecord != null && inSaveRecord)
			{
				this._characterRecord.CustomizationRecord.tattooID = inTattooId;
			}
		}
	}

	// Token: 0x060055A0 RID: 21920 RVA: 0x001B9494 File Offset: 0x001B7694
	public void SetNewCharacterEquips()
	{
		for (int i = 0; i < this._newCharacterEquipNames.Length; i++)
		{
			if (this._newCharacterEquipNames[i] != null)
			{
				EquipmentModel model = EquipmentCatalog.Instance.GetModel(this._newCharacterEquipNames[i]);
				if (model != null)
				{
					if (model.isHair)
					{
						this._equipmentSwapSystem.SwapHair(model.id);
					}
					else
					{
						this._equipmentSwapSystem.SwapEquipment(model.id, (Equipment.eSlot)i);
					}
				}
			}
		}
	}

	// Token: 0x04005A81 RID: 23169
	private EquipmentSwapSystem _equipmentSwapSystem;

	// Token: 0x04005A82 RID: 23170
	private eClass _class;

	// Token: 0x04005A83 RID: 23171
	private eGender _gender;

	// Token: 0x04005A84 RID: 23172
	private CharacterRecord _characterRecord;

	// Token: 0x04005A85 RID: 23173
	private string[] _newCharacterEquipNames = new string[7];
}
