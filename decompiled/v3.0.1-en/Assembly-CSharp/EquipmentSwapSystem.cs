using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000572 RID: 1394
public class EquipmentSwapSystem : MonoBehaviour
{
	// Token: 0x14000070 RID: 112
	// (add) Token: 0x06002CEE RID: 11502 RVA: 0x00104C78 File Offset: 0x00102E78
	// (remove) Token: 0x06002CEF RID: 11503 RVA: 0x00104C94 File Offset: 0x00102E94
	public event EquipmentSwapSystem.OnWeaponChanged OnWeaponTypeChangedEvent;

	// Token: 0x14000071 RID: 113
	// (add) Token: 0x06002CF0 RID: 11504 RVA: 0x00104CB0 File Offset: 0x00102EB0
	// (remove) Token: 0x06002CF1 RID: 11505 RVA: 0x00104CCC File Offset: 0x00102ECC
	public event EquipmentSwapSystem.OnEquipmentChange onEquipmentChange;

	// Token: 0x14000072 RID: 114
	// (add) Token: 0x06002CF2 RID: 11506 RVA: 0x00104CE8 File Offset: 0x00102EE8
	// (remove) Token: 0x06002CF3 RID: 11507 RVA: 0x00104D04 File Offset: 0x00102F04
	public event EquipmentSwapSystem.OnEquipmentChange onHairChange;

	// Token: 0x1700063A RID: 1594
	// (get) Token: 0x06002CF4 RID: 11508 RVA: 0x00104D20 File Offset: 0x00102F20
	public Equipment[] SuperficialEquipment
	{
		get
		{
			return this._superficialEquipmentAdditions;
		}
	}

	// Token: 0x1700063B RID: 1595
	// (get) Token: 0x06002CF5 RID: 11509 RVA: 0x00104D28 File Offset: 0x00102F28
	public bool IsUsingCombinedMesh
	{
		get
		{
			if (!this._isUsingCombinedMesh)
			{
				this._isUsingCombinedMesh = base.transform.FindChild("Combined Player");
			}
			return this._isUsingCombinedMesh;
		}
	}

	// Token: 0x06002CF6 RID: 11510 RVA: 0x00104D64 File Offset: 0x00102F64
	public void InitBaseEquipment(eGender gender, eClass classId)
	{
		this._class = classId;
		this._gender = gender;
		this._weaponScale = CharacterConstants.GetWeaponScale(this._class, gender);
		foreach (EquipmentSwapSystem.BasePrefabList basePrefabList in this.basePrefabs)
		{
			if (basePrefabList.slot == Equipment.eSlot.Chest || basePrefabList.slot == Equipment.eSlot.Leg || basePrefabList.slot == Equipment.eSlot.Glove || basePrefabList.slot == Equipment.eSlot.Head)
			{
				this.VarifyRendererProperty(basePrefabList.prefabs, this._baseSkinRenderer, "_SkinGradient");
				this.VarifyRendererProperty(basePrefabList.prefabs, this._basePrimaryDyeRenderer, "_SkinGradient");
				this.VarifyRendererProperty(basePrefabList.prefabs, this._baseSkinRenderer, "_Tattoo");
				this.VarifyRendererProperty(basePrefabList.prefabs, this._baseSkinRenderer, "_TattooColor");
			}
			if (basePrefabList.slot == Equipment.eSlot.Helm)
			{
				this.VarifyRendererProperty(basePrefabList.prefabs, this._baseHairDyeRenderer, "_SkinGradient");
			}
		}
		this._animator = base.GetComponent<Animator>();
	}

	// Token: 0x06002CF7 RID: 11511 RVA: 0x00104EA0 File Offset: 0x001030A0
	public DyeModel GetSkinDye()
	{
		return this._currentSkin;
	}

	// Token: 0x06002CF8 RID: 11512 RVA: 0x00104EA8 File Offset: 0x001030A8
	public void SetSkin(int inID)
	{
		if (inID == 0 || (this._currentSkin != null && inID == this._currentSkin.id))
		{
			return;
		}
		DyeModel model = DyeCatalog.Instance.GetModel(inID);
		if (!model)
		{
			return;
		}
		this.SetSkin(model);
	}

	// Token: 0x06002CF9 RID: 11513 RVA: 0x00104F00 File Offset: 0x00103100
	public void SetSkin(DyeModel skin)
	{
		if (skin == null || skin.GradientMap == null || skin == this._currentSkin || skin.type != DyeModel.eType.Skin)
		{
			return;
		}
		this._currentSkin = skin;
		int count = this._baseSkinRenderer.Count;
		for (int i = 0; i < count; i++)
		{
			Renderer renderer = this._baseSkinRenderer[i];
			if (renderer)
			{
				renderer.material.SetTexture("_SkinGradient", skin.GradientMap);
				this.AddMaterialInstance(renderer.material);
			}
		}
		for (int j = 0; j < this._equipments.Length; j++)
		{
			if (this._equipments[j] != null && this._equipments[j].Slot != Equipment.eSlot.Weapon)
			{
				this._equipments[j].CurrentSkin = skin;
			}
		}
	}

	// Token: 0x06002CFA RID: 11514 RVA: 0x00104FF0 File Offset: 0x001031F0
	public void SetTattoo(int inID)
	{
		if (inID == 0 || (this._currentTattoo != null && inID == this._currentTattoo.id))
		{
			return;
		}
		TattooModel model = TattooCatalog.Instance.GetModel(inID);
		if (!model)
		{
			return;
		}
		this.SetTattoo(model);
	}

	// Token: 0x06002CFB RID: 11515 RVA: 0x00105048 File Offset: 0x00103248
	public void SetFace(int inID)
	{
		if (inID == 0 || (this._currentFace != null && inID == this._currentFace.id))
		{
			return;
		}
		FacialExpressionModel model = FacialExpressionCatalog.Instance.GetModel(inID);
		if (!model)
		{
			return;
		}
		this.SetFace(model);
	}

	// Token: 0x06002CFC RID: 11516 RVA: 0x001050A0 File Offset: 0x001032A0
	public void SetFace(FacialExpressionModel face)
	{
		if (face == null || face.facialExpressionRef == null || face == this._currentFace)
		{
			return;
		}
		this._currentFace = face;
		int count = this._baseSkinRenderer.Count;
		for (int i = 0; i < count; i++)
		{
			Renderer renderer = this._baseSkinRenderer[i];
			if (renderer)
			{
				renderer.material.SetTexture("_Tattoo", face.facialExpressionRef.Value as Texture2D);
				this.AddMaterialInstance(renderer.material);
			}
		}
		for (int j = 0; j < this._equipments.Length; j++)
		{
			if (this._equipments[j] != null && this._equipments[j].Slot != Equipment.eSlot.Weapon)
			{
				this._equipments[j].CurrentFace = face;
			}
		}
	}

	// Token: 0x06002CFD RID: 11517 RVA: 0x00105188 File Offset: 0x00103388
	public void SetTattoo(TattooModel tattoo)
	{
		if (tattoo == null || tattoo.TextureRef == null || tattoo == this._currentTattoo)
		{
			return;
		}
		this._currentTattoo = tattoo;
		int count = this._baseSkinRenderer.Count;
		for (int i = 0; i < count; i++)
		{
			Renderer renderer = this._baseSkinRenderer[i];
			if (renderer)
			{
				renderer.material.SetTexture("_Tattoo", tattoo.TextureRef);
				this.AddMaterialInstance(renderer.material);
			}
		}
		for (int j = 0; j < this._equipments.Length; j++)
		{
			if (this._equipments[j] != null && this._equipments[j].Slot != Equipment.eSlot.Weapon)
			{
				this._equipments[j].CurrentTattoo = tattoo;
			}
		}
	}

	// Token: 0x06002CFE RID: 11518 RVA: 0x0010526C File Offset: 0x0010346C
	public void SetTattooDye(Color tattooColor)
	{
		tattooColor.a = Mathf.Min(1f, tattooColor.a);
		if (tattooColor == this._currentTattooColor)
		{
			return;
		}
		this._currentTattooColor = tattooColor;
		int count = this._baseSkinRenderer.Count;
		for (int i = 0; i < count; i++)
		{
			Renderer renderer = this._baseSkinRenderer[i];
			if (renderer)
			{
				renderer.material.SetColor("_TattooColor", tattooColor);
				this.AddMaterialInstance(renderer.material);
			}
		}
		for (int j = 0; j < this._equipments.Length; j++)
		{
			if (this._equipments[j] != null && this._equipments[j].Slot != Equipment.eSlot.Weapon)
			{
				this._equipments[j].CurrentTattooColor = tattooColor;
			}
		}
	}

	// Token: 0x06002CFF RID: 11519 RVA: 0x00105344 File Offset: 0x00103544
	public DyeModel GetTattooDye()
	{
		return this._currentTattooDye;
	}

	// Token: 0x06002D00 RID: 11520 RVA: 0x0010534C File Offset: 0x0010354C
	public void SetTattooDye(int tattooDyeId)
	{
		if (tattooDyeId == 0 || (this._currentTattooDye != null && tattooDyeId == this._currentTattooDye.id))
		{
			return;
		}
		DyeModel model = DyeCatalog.Instance.GetModel(tattooDyeId);
		if (!model)
		{
			return;
		}
		this.SetTattooDye(model);
	}

	// Token: 0x06002D01 RID: 11521 RVA: 0x001053A4 File Offset: 0x001035A4
	public void SetTattooDye(DyeModel tattooDye)
	{
		if (tattooDye == null || tattooDye.GradientMap == null || (this._currentTattooDye != null && tattooDye.id == this._currentTattooDye.id))
		{
			DebugSystem.LogWarning("[EquipmentSwapSystem] Attempting to set a tattoo dye to an invalid dye model");
			return;
		}
		this._currentTattooDye = tattooDye;
		int count = this._baseHairDyeRenderer.Count;
		for (int i = 0; i < count; i++)
		{
			Renderer renderer = this._baseHairDyeRenderer[i];
			if (renderer)
			{
				renderer.material.SetTexture("_ClothingGradient", tattooDye.GradientMap);
				this.AddMaterialInstance(renderer.material);
			}
		}
		for (int j = 0; j < this._equipments.Length; j++)
		{
			if (this._equipments[j] != null && this._equipments[j].Slot == Equipment.eSlot.Helm && this._equipments[j].IsHair)
			{
				this._equipments[j].CurrentPrimary = tattooDye;
			}
		}
		if (this._hair != null)
		{
			this._hair.CurrentPrimary = tattooDye;
		}
	}

	// Token: 0x06002D02 RID: 11522 RVA: 0x001054D0 File Offset: 0x001036D0
	public DyeModel GetHairDye()
	{
		return this._currentHairDye;
	}

	// Token: 0x06002D03 RID: 11523 RVA: 0x001054D8 File Offset: 0x001036D8
	public void SetHairDye(int inID)
	{
		if (inID == 0 || (this._currentHairDye != null && inID == this._currentHairDye.id))
		{
			return;
		}
		DyeModel model = DyeCatalog.Instance.GetModel(inID);
		if (!model)
		{
			return;
		}
		this.SetHairDye(model);
	}

	// Token: 0x06002D04 RID: 11524 RVA: 0x00105530 File Offset: 0x00103730
	public void SetHairDye(DyeModel hairDye)
	{
		if (hairDye == null || hairDye.GradientMap == null || hairDye == this._currentHairDye || hairDye.type != DyeModel.eType.Hair)
		{
			return;
		}
		this._currentHairDye = hairDye;
		int count = this._baseHairDyeRenderer.Count;
		for (int i = 0; i < count; i++)
		{
			Renderer renderer = this._baseHairDyeRenderer[i];
			if (renderer)
			{
				renderer.material.SetTexture("_SkinGradient", hairDye.GradientMap);
				this.AddMaterialInstance(renderer.material);
			}
		}
		if (this._equipments[3] != null && this._equipments[3].IsHair)
		{
			this._equipments[3].CurrentSkin = hairDye;
		}
		if (this._hair != null)
		{
			this._hair.CurrentSkin = hairDye;
		}
	}

	// Token: 0x06002D05 RID: 11525 RVA: 0x0010561C File Offset: 0x0010381C
	public DyeModel GetArmorDye()
	{
		return this._currentArmorDye;
	}

	// Token: 0x06002D06 RID: 11526 RVA: 0x00105624 File Offset: 0x00103824
	public void SetArmorDye(int inID)
	{
		if (inID == 0 || (this._currentArmorDye != null && inID == this._currentArmorDye.id))
		{
			return;
		}
		DyeModel model = DyeCatalog.Instance.GetModel(inID);
		if (!model)
		{
			return;
		}
		this.SetArmorDye(model);
	}

	// Token: 0x06002D07 RID: 11527 RVA: 0x0010567C File Offset: 0x0010387C
	public void SetArmorDye(DyeModel armorDye)
	{
		if (armorDye == null || armorDye.GradientMap == null || armorDye == this._currentArmorDye || armorDye.type != DyeModel.eType.Armor)
		{
			return;
		}
		this._currentArmorDye = armorDye;
		int count = this._basePrimaryDyeRenderer.Count;
		for (int i = 0; i < count; i++)
		{
			Renderer renderer = this._basePrimaryDyeRenderer[i];
			if (renderer)
			{
				renderer.material.SetTexture("_ClothingGradient", armorDye.GradientMap);
				this.AddMaterialInstance(renderer.material);
			}
		}
		for (int j = 0; j < this._equipments.Length; j++)
		{
			if (this._equipments[j] != null && this._equipments[j].Slot != Equipment.eSlot.Weapon && !this._equipments[j].IsHair)
			{
				this._equipments[j].CurrentPrimary = armorDye;
			}
		}
	}

	// Token: 0x06002D08 RID: 11528 RVA: 0x0010577C File Offset: 0x0010397C
	public GlobalHolsteringData.HolsteredPosition GetHolsteredPosition(eGender gender)
	{
		if (this._equipments[5] != null && null != this._equipments[5].EquipmentModel)
		{
			return this._equipments[5].EquipmentModel.GetHolsteredPosition(gender);
		}
		return GlobalHolsteringData.Instance.GetHolsteredPosition(eWeaponVariety.Pistol, gender);
	}

	// Token: 0x06002D09 RID: 11529 RVA: 0x001057D0 File Offset: 0x001039D0
	public Equipment GetEquipment(Equipment.eSlot inSlot)
	{
		if (inSlot < Equipment.eSlot.Chest || inSlot >= Equipment.eSlot.CodeEnd)
		{
			return null;
		}
		return this._equipments[(int)inSlot];
	}

	// Token: 0x06002D0A RID: 11530 RVA: 0x001057EC File Offset: 0x001039EC
	public GameObject[] GetBaseEqupiment(Equipment.eSlot inSlot)
	{
		foreach (EquipmentSwapSystem.BasePrefabList basePrefabList in this.basePrefabs)
		{
			if (basePrefabList.slot == inSlot)
			{
				return basePrefabList.prefabs;
			}
		}
		return null;
	}

	// Token: 0x06002D0B RID: 11531 RVA: 0x00105868 File Offset: 0x00103A68
	public bool BaseEquipmentContains(Equipment.eSlot inSlot, GameObject test)
	{
		foreach (EquipmentSwapSystem.BasePrefabList basePrefabList in this.basePrefabs)
		{
			if (basePrefabList.slot == inSlot)
			{
				foreach (GameObject x in basePrefabList.prefabs)
				{
					if (x == test)
					{
						return true;
					}
				}
				break;
			}
		}
		return false;
	}

	// Token: 0x06002D0C RID: 11532 RVA: 0x00105914 File Offset: 0x00103B14
	public void SetBaseEqupiment(Equipment.eSlot inSlot, GameObject[] newEquip)
	{
		foreach (EquipmentSwapSystem.BasePrefabList basePrefabList in this.basePrefabs)
		{
			if (basePrefabList.slot == inSlot)
			{
				basePrefabList.prefabs = newEquip;
			}
		}
	}

	// Token: 0x06002D0D RID: 11533 RVA: 0x00105988 File Offset: 0x00103B88
	public void SetHideHelm(bool hide)
	{
		bool isUsingCombinedMesh = this.IsUsingCombinedMesh;
		this.hideHelm = hide;
		if (this.hideHelm)
		{
			if (this._equipments[3] != null && !this._equipments[3].IsHair)
			{
				GameObject[] gameObjects = this._equipments[3].GetGameObjects();
				for (int i = 0; i < gameObjects.Length; i++)
				{
					gameObjects[i].GetComponent<Renderer>().enabled = false;
				}
			}
			GameObject[] baseEqupiment = this.GetBaseEqupiment(Equipment.eSlot.Helm);
			if (baseEqupiment != null && baseEqupiment.Length > 0 && baseEqupiment[0] != null)
			{
				baseEqupiment[0].SetActive(!isUsingCombinedMesh);
			}
		}
		else if (this._equipments[3] != null)
		{
			if (this._equipments[3].EquipmentModel.ShowHairWithHelmet && !isUsingCombinedMesh)
			{
				this.ShowHairWithHelmet(true);
			}
			else
			{
				GameObject[] baseEqupiment2 = this.GetBaseEqupiment(Equipment.eSlot.Helm);
				if (baseEqupiment2 != null && baseEqupiment2.Length > 0 && null != baseEqupiment2[0])
				{
					baseEqupiment2[0].SetActive(false);
				}
			}
			GameObject[] gameObjects2 = this._equipments[3].GetGameObjects();
			for (int j = 0; j < gameObjects2.Length; j++)
			{
				gameObjects2[j].GetComponent<Renderer>().enabled = !isUsingCombinedMesh;
			}
		}
	}

	// Token: 0x06002D0E RID: 11534 RVA: 0x00105AD8 File Offset: 0x00103CD8
	public void SetHideBackpack(bool hide)
	{
		bool isUsingCombinedMesh = this.IsUsingCombinedMesh;
		this.hideBackpack = hide;
		if (this.hideBackpack)
		{
			if (this._equipments[6] != null)
			{
				GameObject[] gameObjects = this._equipments[6].GetGameObjects();
				for (int i = 0; i < gameObjects.Length; i++)
				{
					gameObjects[i].GetComponent<Renderer>().enabled = false;
				}
			}
			GameObject[] baseEqupiment = this.GetBaseEqupiment(Equipment.eSlot.Backpack);
			if (baseEqupiment != null && baseEqupiment.Length > 0 && baseEqupiment[0] != null)
			{
				baseEqupiment[0].SetActive(!isUsingCombinedMesh);
			}
		}
		else if (this._equipments[6] != null)
		{
			GameObject[] baseEqupiment2 = this.GetBaseEqupiment(Equipment.eSlot.Backpack);
			if (baseEqupiment2 != null && baseEqupiment2.Length > 0 && null != baseEqupiment2[0])
			{
				baseEqupiment2[0].SetActive(false);
			}
			GameObject[] gameObjects2 = this._equipments[6].GetGameObjects();
			for (int j = 0; j < gameObjects2.Length; j++)
			{
				gameObjects2[j].GetComponent<Renderer>().enabled = !isUsingCombinedMesh;
			}
		}
	}

	// Token: 0x06002D0F RID: 11535 RVA: 0x00105BEC File Offset: 0x00103DEC
	public void ForceReparentWeapon(Transform parentBone, Vector3 localPosition, Quaternion quatRot)
	{
		Equipment equipment = this._equipments[5];
		if (equipment != null)
		{
			bool isVisible = this.ShouldRenderBaseOrOverrideEquipment(Equipment.eSlot.Weapon);
			equipment.Attach(base.transform, parentBone, parentBone, isVisible, localPosition, quatRot);
		}
		this.ReparentBaseWeapons(parentBone, localPosition, quatRot);
	}

	// Token: 0x06002D10 RID: 11536 RVA: 0x00105C2C File Offset: 0x00103E2C
	public void ForceReparentWeaponDefault()
	{
		Equipment equipment = this._equipments[5];
		if (equipment != null)
		{
			equipment.Attach(base.transform, this.rightHand, this.leftHand, this.ShouldRenderBaseOrOverrideEquipment(Equipment.eSlot.Weapon));
		}
		Transform setParent = base.transform.Find(eSkeletonBone.Weapon.SkeletonPath());
		this.ReparentBaseWeapons(setParent, Vector3.zero, Quaternion.identity);
	}

	// Token: 0x06002D11 RID: 11537 RVA: 0x00105C8C File Offset: 0x00103E8C
	public EquipmentSwapSystem.eSwapResult SwapEquipment(int inEquipment, Equipment.eSlot inSlot)
	{
		if (inSlot < Equipment.eSlot.Chest || inSlot >= Equipment.eSlot.CodeEnd)
		{
			return EquipmentSwapSystem.eSwapResult.InvalidSlot;
		}
		if (this._equipments[(int)inSlot] != null && this._equipments[(int)inSlot].EquipmentModel.id == inEquipment)
		{
			return EquipmentSwapSystem.eSwapResult.RepeatedEquipment;
		}
		if (this._equipments[(int)inSlot] == null && inEquipment == 0)
		{
			return EquipmentSwapSystem.eSwapResult.InvalidEquipment;
		}
		EquipmentModel equipmentModel = null;
		if (inEquipment != 0)
		{
			equipmentModel = EquipmentCatalog.Instance.GetModel(inEquipment);
			if (equipmentModel == null || equipmentModel.isHair)
			{
				return EquipmentSwapSystem.eSwapResult.InvalidSlot;
			}
		}
		Equipment inEquipment2;
		if (inEquipment == 0)
		{
			inEquipment2 = null;
		}
		else
		{
			inEquipment2 = this.GetEquipmentInst(equipmentModel);
		}
		return this.SwapEquipment(inEquipment2, inSlot);
	}

	// Token: 0x06002D12 RID: 11538 RVA: 0x00105D30 File Offset: 0x00103F30
	public EquipmentSwapSystem.eSwapResult SwapEquipment(Equipment inEquipment, Equipment.eSlot inSlot)
	{
		if (inSlot < Equipment.eSlot.Chest || inSlot >= Equipment.eSlot.CodeEnd)
		{
			return EquipmentSwapSystem.eSwapResult.InvalidSlot;
		}
		if (this._equipments[(int)inSlot] == inEquipment || (this._equipments[(int)inSlot] != null && this._equipments[(int)inSlot].IsEqual(inEquipment)) || (inEquipment != null && inEquipment.IsEqual(this._equipments[(int)inSlot])))
		{
			return EquipmentSwapSystem.eSwapResult.RepeatedEquipment;
		}
		if (this._equipments[(int)inSlot] != null)
		{
			this._equipments[(int)inSlot].Attach(base.transform, base.transform, base.transform, false);
		}
		if (inSlot == Equipment.eSlot.Weapon)
		{
			this._equipments[(int)inSlot] = inEquipment;
		}
		else
		{
			this._equipments[(int)inSlot] = inEquipment;
		}
		GameObject[] baseEqupiment = this.GetBaseEqupiment(inSlot);
		if (baseEqupiment == null)
		{
			return EquipmentSwapSystem.eSwapResult.InvalidBaseEquipment;
		}
		if (inSlot == Equipment.eSlot.Weapon)
		{
			eWeaponVariety weaponVariety;
			if (inEquipment != null)
			{
				inEquipment.Scale = this._weaponScale;
				weaponVariety = inEquipment.EquipmentModel.weaponVariety;
			}
			else
			{
				weaponVariety = GlobalItemData.Instance.defaultBarbarianWeapon.itemArt.weaponVariety;
			}
			this._animator.SetFloat("WeaponVariety", (float)weaponVariety);
			if (this.OnWeaponTypeChangedEvent != null)
			{
				this.OnWeaponTypeChangedEvent(weaponVariety);
			}
		}
		bool flag = false;
		if (inEquipment != null)
		{
			if (this.rootBone == null)
			{
				this.rootBone = base.transform;
			}
			flag = inEquipment.AssignBones(this.rootBone);
			if (flag)
			{
				inEquipment.Attach(base.transform, this.rightHand, this.leftHand, this.ShouldRenderBaseOrOverrideEquipment(inSlot));
				if (inSlot != Equipment.eSlot.Weapon)
				{
					inEquipment.CurrentSkin = this._currentSkin;
					inEquipment.CurrentPrimary = ((!inEquipment.IsHair) ? this._currentArmorDye : this._currentTattooDye);
				}
			}
			else
			{
				string name = inEquipment.EquipmentModel.GetName();
				if (!name.ToLower().Contains("none"))
				{
					Debug.LogWarning("Failed to assign bones for equipment - " + inEquipment.EquipmentModel.GetName());
				}
			}
		}
		for (int i = 0; i < baseEqupiment.Length; i++)
		{
			if (baseEqupiment[i])
			{
				baseEqupiment[i].SetActive(!flag && this.ShouldRenderBaseOrOverrideEquipment(inSlot));
			}
		}
		if (inSlot == Equipment.eSlot.Helm && inEquipment != null && !inEquipment.IsHair)
		{
			this.ShowHairWithHelmet(inEquipment.EquipmentModel.ShowHairWithHelmet);
		}
		if (inEquipment != null)
		{
			this.HideItem(inEquipment.EquipmentModel.HideOnCharacter && !this.shouldShowHiddenEquipment, (int)inSlot);
		}
		if (this._animator)
		{
			AnimatorCullingMode cullingMode = this._animator.cullingMode;
			this._animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			this._animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
			this._animator.cullingMode = cullingMode;
		}
		this.SetHideHelm(this.hideHelm);
		this.SetHideBackpack(this.hideBackpack);
		if (this.onEquipmentChange != null)
		{
			this.onEquipmentChange(inEquipment, inSlot);
		}
		EventManager.instance.Raise(new EquipmentChangedEvent(inEquipment != null, inSlot));
		return EquipmentSwapSystem.eSwapResult.Success;
	}

	// Token: 0x06002D13 RID: 11539 RVA: 0x00106044 File Offset: 0x00104244
	public void AddSuperficialEquipment(int equipmentId, Equipment.eSlot inSlot, bool shouldScale)
	{
		if (inSlot < Equipment.eSlot.Chest || inSlot >= Equipment.eSlot.CodeEnd)
		{
			return;
		}
		if (this._superficialEquipmentAdditions[(int)inSlot] != null && this._superficialEquipmentAdditions[(int)inSlot].EquipmentModel.id == equipmentId)
		{
			return;
		}
		if (this._superficialEquipmentAdditions[(int)inSlot] == null && equipmentId == 0)
		{
			return;
		}
		EquipmentModel equipmentModel = null;
		if (equipmentId != 0)
		{
			equipmentModel = EquipmentCatalog.Instance.GetModel(equipmentId);
			if (equipmentModel == null || equipmentModel.isHair)
			{
				return;
			}
		}
		Equipment inEquipment;
		if (equipmentId == 0)
		{
			inEquipment = null;
		}
		else
		{
			inEquipment = this.GetEquipmentInst(equipmentModel);
		}
		this.AddSuperficialEquipment(inEquipment, inSlot, shouldScale);
	}

	// Token: 0x06002D14 RID: 11540 RVA: 0x001060E4 File Offset: 0x001042E4
	public void AddSuperficialEquipment(Equipment inEquipment, Equipment.eSlot inSlot, bool shouldScale)
	{
		if (inSlot < Equipment.eSlot.Chest || inSlot >= Equipment.eSlot.CodeEnd)
		{
			return;
		}
		if (this._superficialEquipmentAdditions[(int)inSlot] == inEquipment)
		{
			return;
		}
		if (this._superficialEquipmentAdditions[(int)inSlot] != null)
		{
			this._superficialEquipmentAdditions[(int)inSlot].Attach(base.transform, base.transform, base.transform, false);
		}
		this._superficialEquipmentAdditions[(int)inSlot] = inEquipment;
		if (inEquipment != null)
		{
			if (this.rootBone == null)
			{
				this.rootBone = base.transform;
			}
			if (inSlot == Equipment.eSlot.Weapon && shouldScale)
			{
				inEquipment.Scale = this._weaponScale;
			}
			bool flag = inEquipment.AssignBones(this.rootBone);
			if (flag)
			{
				inEquipment.Attach(base.transform, this.rightHand, this.leftHand, true);
				if (inSlot != Equipment.eSlot.Weapon)
				{
					inEquipment.CurrentSkin = this._currentSkin;
					inEquipment.CurrentPrimary = ((!inEquipment.IsHair) ? this._currentArmorDye : this._currentHairDye);
				}
			}
			else
			{
				Debug.LogWarning("Failed to assign bones for equipment - " + inEquipment.EquipmentModel.GetName());
			}
		}
		if (this._animator)
		{
			AnimatorCullingMode cullingMode = this._animator.cullingMode;
			this._animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			this._animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
			this._animator.cullingMode = cullingMode;
		}
	}

	// Token: 0x06002D15 RID: 11541 RVA: 0x00106244 File Offset: 0x00104444
	public bool IsEquipmentSuperficial(GameObject go)
	{
		for (int i = 0; i < this._superficialEquipmentAdditions.Length; i++)
		{
			Equipment equipment = this._superficialEquipmentAdditions[i];
			if (equipment != null && equipment.HasMeshInstance(go))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002D16 RID: 11542 RVA: 0x00106288 File Offset: 0x00104488
	public void RenderBaseOrOverrideEquipment(Equipment.eSlot inSlot, bool doRender)
	{
		if (inSlot < Equipment.eSlot.Chest || inSlot >= Equipment.eSlot.CodeEnd)
		{
			return;
		}
		this.CheckInstantiateEquipmentRenderArray();
		this._baseOrOverrideEquipmentRender[(int)inSlot] = doRender;
		if (this._equipments[(int)inSlot] != null)
		{
			this._equipments[(int)inSlot].Attach(base.transform, this.rightHand, this.leftHand, doRender);
		}
		else
		{
			GameObject[] baseEqupiment = this.GetBaseEqupiment(inSlot);
			if (baseEqupiment != null)
			{
				for (int i = 0; i < baseEqupiment.Length; i++)
				{
					if (baseEqupiment[i])
					{
						baseEqupiment[i].SetActive(doRender);
					}
				}
			}
		}
	}

	// Token: 0x06002D17 RID: 11543 RVA: 0x00106320 File Offset: 0x00104520
	public EquipmentSwapSystem.eSwapResult SwapHair(int inHair, NPCPrefabRecipeModel model)
	{
		EquipmentSwapSystem.eSwapResult result = this.SwapHair(inHair);
		if (model != null)
		{
			ResourcesReference materialTextureForSlot = model.GetMaterialTextureForSlot(Equipment.eSlot.Helm, "_SkinGradient");
			if (this._hair != null && materialTextureForSlot != null)
			{
				DyeModel dyeModel = ScriptableObject.CreateInstance<DyeModel>();
				dyeModel.gradientMapRef = materialTextureForSlot;
				this._hair.SetDye(dyeModel, "_SkinGradient");
			}
		}
		return result;
	}

	// Token: 0x06002D18 RID: 11544 RVA: 0x00106380 File Offset: 0x00104580
	public EquipmentSwapSystem.eSwapResult SwapHair(int inHair)
	{
		if (this._hair != null && this._hair.EquipmentModel.id == inHair)
		{
			return EquipmentSwapSystem.eSwapResult.RepeatedEquipment;
		}
		if (this._hair == null && inHair == 0)
		{
			return EquipmentSwapSystem.eSwapResult.InvalidEquipment;
		}
		EquipmentModel equipmentModel = null;
		if (inHair != 0)
		{
			equipmentModel = EquipmentCatalog.Instance.GetModel(inHair);
			if (equipmentModel == null || !equipmentModel.isHair)
			{
				return EquipmentSwapSystem.eSwapResult.InvalidSlot;
			}
		}
		Equipment inHair2;
		if (inHair == 0)
		{
			inHair2 = null;
		}
		else
		{
			inHair2 = this.GetEquipmentInst(equipmentModel);
		}
		return this.SwapHair(inHair2);
	}

	// Token: 0x06002D19 RID: 11545 RVA: 0x0010640C File Offset: 0x0010460C
	public EquipmentSwapSystem.eSwapResult SwapHair(Equipment inHair)
	{
		if (this._hair == inHair)
		{
			return EquipmentSwapSystem.eSwapResult.RepeatedEquipment;
		}
		if (this._hair != null)
		{
			this._hair.Attach(base.transform, base.transform, base.transform, false);
		}
		this._hair = inHair;
		GameObject[] baseEqupiment = this.GetBaseEqupiment(Equipment.eSlot.Helm);
		if (this._hair != null)
		{
			if (this.rootBone == null)
			{
				this.rootBone = base.transform;
			}
			bool flag = inHair.AssignBones(this.rootBone);
			if (flag)
			{
				if (baseEqupiment != null)
				{
					for (int i = 0; i < baseEqupiment.Length; i++)
					{
						if (baseEqupiment[i] != null)
						{
							baseEqupiment[i].SetActive(false);
						}
					}
				}
				this._hair.Attach(base.transform, this.rightHand, this.leftHand, true);
				this.SetBaseEqupiment(Equipment.eSlot.Helm, this._hair.GetGameObjects());
			}
			this._hair.CurrentSkin = this._currentHairDye;
			if (this._currentTattooDye != null)
			{
				this._hair.CurrentPrimary = this._currentTattooDye;
			}
		}
		else if (baseEqupiment != null)
		{
			for (int j = 0; j < baseEqupiment.Length; j++)
			{
				if (baseEqupiment[j] != null)
				{
					baseEqupiment[j].SetActive(true);
				}
			}
		}
		if (this._animator)
		{
			AnimatorCullingMode cullingMode = this._animator.cullingMode;
			this._animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			this._animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
			this._animator.cullingMode = cullingMode;
		}
		if (this.onHairChange != null)
		{
			this.onHairChange(inHair, Equipment.eSlot.Helm);
		}
		return EquipmentSwapSystem.eSwapResult.Success;
	}

	// Token: 0x06002D1A RID: 11546 RVA: 0x001065C4 File Offset: 0x001047C4
	public Equipment GetHair()
	{
		return this._hair;
	}

	// Token: 0x06002D1B RID: 11547 RVA: 0x001065CC File Offset: 0x001047CC
	private void ReparentBaseWeapons(Transform setParent, Vector3 localPostion, Quaternion localRotation)
	{
		GameObject[] baseEqupiment = this.GetBaseEqupiment(Equipment.eSlot.Weapon);
		if (baseEqupiment != null && baseEqupiment.Length > 0 && null != setParent)
		{
			for (int i = 0; i < baseEqupiment.Length; i++)
			{
				if (null != baseEqupiment[i])
				{
					baseEqupiment[i].transform.parent = setParent;
					baseEqupiment[i].transform.localPosition = localPostion;
					baseEqupiment[i].transform.localRotation = localRotation;
				}
			}
		}
	}

	// Token: 0x06002D1C RID: 11548 RVA: 0x00106648 File Offset: 0x00104848
	private void ShowHairWithHelmet(bool show)
	{
		GameObject[] baseEqupiment = this.GetBaseEqupiment(Equipment.eSlot.Helm);
		if (baseEqupiment != null)
		{
			for (int i = 0; i < baseEqupiment.Length; i++)
			{
				if (!(null == baseEqupiment[i]))
				{
					baseEqupiment[i].SetActive(show);
				}
			}
		}
	}

	// Token: 0x06002D1D RID: 11549 RVA: 0x00106694 File Offset: 0x00104894
	private void HideItem(bool hide, int inSlot)
	{
		if (hide)
		{
			GameObject[] gameObjects = this._equipments[inSlot].GetGameObjects();
			for (int i = 0; i < gameObjects.Length; i++)
			{
				if (gameObjects[i] != null)
				{
					gameObjects[i].SetActive(false);
				}
			}
		}
	}

	// Token: 0x06002D1E RID: 11550 RVA: 0x001066E0 File Offset: 0x001048E0
	public Equipment GetHead()
	{
		return this._equipments[4];
	}

	// Token: 0x06002D1F RID: 11551 RVA: 0x001066EC File Offset: 0x001048EC
	public void HighlightSlot(Equipment.eSlot slot)
	{
		if (this._highlightedSlot == slot)
		{
			return;
		}
		this.ResetHighlightedSlot();
		this._highlightedSlot = slot;
		if (this._highlightedSlot != Equipment.eSlot.Invalid)
		{
			for (int i = 0; i < this._equipments.Length; i++)
			{
				if (this._equipments[i] != null && i != (int)slot)
				{
					this._equipments[i].DiffuseColor = Color.black;
				}
			}
			foreach (EquipmentSwapSystem.BasePrefabList basePrefabList in this.basePrefabs)
			{
				if (basePrefabList.slot != slot)
				{
					foreach (GameObject gameObject in basePrefabList.prefabs)
					{
						Renderer component = gameObject.GetComponent<Renderer>();
						if (component != null && component.sharedMaterial != null)
						{
							component.material.color = Color.black;
							this.AddMaterialInstance(component.material);
						}
					}
				}
			}
		}
	}

	// Token: 0x06002D20 RID: 11552 RVA: 0x0010682C File Offset: 0x00104A2C
	public void ResetHighlightedSlot()
	{
		this._highlightedSlot = Equipment.eSlot.Invalid;
		for (int i = 0; i < this._equipments.Length; i++)
		{
			if (this._equipments[i] != null)
			{
				this._equipments[i].DiffuseColor = Color.white;
			}
		}
		foreach (EquipmentSwapSystem.BasePrefabList basePrefabList in this.basePrefabs)
		{
			foreach (GameObject gameObject in basePrefabList.prefabs)
			{
				Renderer component = gameObject.GetComponent<Renderer>();
				if (component != null && component.sharedMaterial != null)
				{
					component.material.color = Color.white;
					this.AddMaterialInstance(component.material);
				}
			}
		}
	}

	// Token: 0x06002D21 RID: 11553 RVA: 0x0010693C File Offset: 0x00104B3C
	public bool ShouldRenderBaseOrOverrideEquipment(Equipment.eSlot inSlot)
	{
		this.CheckInstantiateEquipmentRenderArray();
		return this._baseOrOverrideEquipmentRender[(int)inSlot];
	}

	// Token: 0x06002D22 RID: 11554 RVA: 0x0010694C File Offset: 0x00104B4C
	private void VarifyRendererProperty(GameObject[] inBase, List<Renderer> inList, string inProperty)
	{
		if (inBase == null)
		{
			return;
		}
		for (int i = 0; i < inBase.Length; i++)
		{
			if (!(null == inBase[i]))
			{
				Renderer component = inBase[i].GetComponent<Renderer>();
				if (component && component.sharedMaterial && component.sharedMaterial.HasProperty(inProperty))
				{
					inList.Add(component);
				}
			}
		}
	}

	// Token: 0x06002D23 RID: 11555 RVA: 0x001069C4 File Offset: 0x00104BC4
	private void OnDestroy()
	{
		for (int i = 0; i < this._equipments.Length; i++)
		{
			if (this._equipments[i] != null)
			{
				this._equipments[i].Destroy();
			}
		}
		for (int j = 0; j < this._superficialEquipmentAdditions.Length; j++)
		{
			if (this._superficialEquipmentAdditions[j] != null)
			{
				this._superficialEquipmentAdditions[j].Destroy();
			}
		}
		for (int k = 0; k < this._materialInstances.Count; k++)
		{
			if (this._materialInstances[k] != null)
			{
				UnityEngine.Object.Destroy(this._materialInstances[k]);
				this._materialInstances[k] = null;
			}
		}
	}

	// Token: 0x06002D24 RID: 11556 RVA: 0x00106A88 File Offset: 0x00104C88
	private Equipment GetEquipmentInst(EquipmentModel inData)
	{
		if (inData == null)
		{
			return null;
		}
		Equipment equipment = null;
		if (this._equipmentInst.TryGetValue(inData.id, out equipment) && Application.isPlaying)
		{
			return equipment;
		}
		equipment = Equipment.CreateEquipment(base.transform, inData, this._gender);
		if (Application.isPlaying)
		{
			this._equipmentInst.Add(inData.id, equipment);
		}
		return equipment;
	}

	// Token: 0x06002D25 RID: 11557 RVA: 0x00106AFC File Offset: 0x00104CFC
	private Equipment GetEquipmentInst(int inID)
	{
		if (inID == 0)
		{
			return null;
		}
		Equipment equipment = null;
		if (this._equipmentInst.TryGetValue(inID, out equipment) && Application.isPlaying)
		{
			return equipment;
		}
		EquipmentModel model = EquipmentCatalog.Instance.GetModel(inID);
		if (model != null)
		{
			equipment = Equipment.CreateEquipment(base.transform, model, this._gender);
		}
		else
		{
			equipment = null;
		}
		if (Application.isPlaying)
		{
			this._equipmentInst.Add(inID, equipment);
		}
		return equipment;
	}

	// Token: 0x06002D26 RID: 11558 RVA: 0x00106B7C File Offset: 0x00104D7C
	private void AddMaterialInstance(Material material)
	{
		if (!this._materialInstances.Contains(material))
		{
			this._materialInstances.Add(material);
		}
	}

	// Token: 0x06002D27 RID: 11559 RVA: 0x00106B9C File Offset: 0x00104D9C
	private void CheckInstantiateEquipmentRenderArray()
	{
		if (this._baseOrOverrideEquipmentRender == null)
		{
			this._baseOrOverrideEquipmentRender = new bool[7];
			for (int i = 0; i < 7; i++)
			{
				this._baseOrOverrideEquipmentRender[i] = true;
			}
		}
	}

	// Token: 0x06002D28 RID: 11560 RVA: 0x00106BDC File Offset: 0x00104DDC
	public List<GameObject> GetGameObjectsForSlot(Equipment.eSlot slot)
	{
		List<GameObject> list = new List<GameObject>();
		if (this._equipments[(int)slot] != null && (slot != Equipment.eSlot.Helm || !this.hideHelm))
		{
			GameObject[] gameObjects = this._equipments[(int)slot].GetGameObjects();
			for (int i = 0; i < gameObjects.Length; i++)
			{
				list.Add(gameObjects[i]);
			}
		}
		if (list.Count == 0)
		{
			GameObject[] baseEqupiment = this.GetBaseEqupiment(slot);
			if (baseEqupiment != null && baseEqupiment.Length > 0)
			{
				list.Add(this.GetBaseEqupiment(slot)[0]);
			}
		}
		return list;
	}

	// Token: 0x040035CA RID: 13770
	public const eWeaponVariety DefaultWeaponVariety = eWeaponVariety.Pistol;

	// Token: 0x040035CB RID: 13771
	public const string SkinProperty = "_SkinGradient";

	// Token: 0x040035CC RID: 13772
	public const string PrimaryDyeProperty = "_ClothingGradient";

	// Token: 0x040035CD RID: 13773
	public const string TattooProperty = "_Tattoo";

	// Token: 0x040035CE RID: 13774
	public const string TattooColorProperty = "_TattooColor";

	// Token: 0x040035CF RID: 13775
	public const string DyeMaskMapProperty = "_DyeMaskMap";

	// Token: 0x040035D0 RID: 13776
	public const string PrimaryGradientProperty = "_PrimaryGradientMap";

	// Token: 0x040035D1 RID: 13777
	public const string FaceTextureProperty = "_FaceTex";

	// Token: 0x040035D2 RID: 13778
	public Transform rootBone;

	// Token: 0x040035D3 RID: 13779
	public Transform leftHand;

	// Token: 0x040035D4 RID: 13780
	public Transform rightHand;

	// Token: 0x040035D5 RID: 13781
	public bool hideHelm;

	// Token: 0x040035D6 RID: 13782
	public bool hideBackpack;

	// Token: 0x040035D7 RID: 13783
	public List<EquipmentSwapSystem.BasePrefabList> basePrefabs = new List<EquipmentSwapSystem.BasePrefabList>();

	// Token: 0x040035D8 RID: 13784
	private List<Renderer> _baseSkinRenderer = new List<Renderer>();

	// Token: 0x040035D9 RID: 13785
	private List<Renderer> _baseHairDyeRenderer = new List<Renderer>();

	// Token: 0x040035DA RID: 13786
	private List<Renderer> _basePrimaryDyeRenderer = new List<Renderer>();

	// Token: 0x040035DB RID: 13787
	private DyeModel _currentSkin;

	// Token: 0x040035DC RID: 13788
	private DyeModel _currentHairDye;

	// Token: 0x040035DD RID: 13789
	private DyeModel _currentArmorDye;

	// Token: 0x040035DE RID: 13790
	private TattooModel _currentTattoo;

	// Token: 0x040035DF RID: 13791
	private FacialExpressionModel _currentFace;

	// Token: 0x040035E0 RID: 13792
	private Color _currentTattooColor = Color.white;

	// Token: 0x040035E1 RID: 13793
	private DyeModel _currentTattooDye;

	// Token: 0x040035E2 RID: 13794
	private eGender _gender;

	// Token: 0x040035E3 RID: 13795
	private eClass _class;

	// Token: 0x040035E4 RID: 13796
	private Dictionary<int, Equipment> _equipmentInst = new Dictionary<int, Equipment>();

	// Token: 0x040035E5 RID: 13797
	private Equipment[] _equipments = new Equipment[7];

	// Token: 0x040035E6 RID: 13798
	private bool[] _baseOrOverrideEquipmentRender;

	// Token: 0x040035E7 RID: 13799
	private Equipment[] _superficialEquipmentAdditions = new Equipment[7];

	// Token: 0x040035E8 RID: 13800
	private Equipment _hair;

	// Token: 0x040035E9 RID: 13801
	private Animator _animator;

	// Token: 0x040035EA RID: 13802
	private float _weaponScale = 1f;

	// Token: 0x040035EB RID: 13803
	private List<Material> _materialInstances = new List<Material>();

	// Token: 0x040035EC RID: 13804
	private bool _isUsingCombinedMesh;

	// Token: 0x040035ED RID: 13805
	public bool shouldShowHiddenEquipment;

	// Token: 0x040035EE RID: 13806
	private Equipment.eSlot _highlightedSlot = Equipment.eSlot.Invalid;

	// Token: 0x02000573 RID: 1395
	public enum eSwapResult
	{
		// Token: 0x040035F3 RID: 13811
		InvalidSlot = 1,
		// Token: 0x040035F4 RID: 13812
		RepeatedEquipment,
		// Token: 0x040035F5 RID: 13813
		InvalidEquipment,
		// Token: 0x040035F6 RID: 13814
		InvalidBaseEquipment,
		// Token: 0x040035F7 RID: 13815
		Success,
		// Token: 0x040035F8 RID: 13816
		CodeEnd,
		// Token: 0x040035F9 RID: 13817
		Invalid = 2147483647
	}

	// Token: 0x02000574 RID: 1396
	[Serializable]
	public class BasePrefabList
	{
		// Token: 0x040035FA RID: 13818
		public Equipment.eSlot slot;

		// Token: 0x040035FB RID: 13819
		public GameObject[] prefabs;
	}

	// Token: 0x02000B86 RID: 2950
	// (Invoke) Token: 0x06005954 RID: 22868
	public delegate void OnWeaponChanged(eWeaponVariety newWeaponType);

	// Token: 0x02000B87 RID: 2951
	// (Invoke) Token: 0x06005958 RID: 22872
	public delegate void OnEquipmentChange(Equipment inNewEquipment, Equipment.eSlot inEquipmentSlot);
}
