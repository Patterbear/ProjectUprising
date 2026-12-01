using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200056D RID: 1389
public class Equipment
{
	// Token: 0x17000625 RID: 1573
	// (get) Token: 0x06002CAC RID: 11436 RVA: 0x00102C68 File Offset: 0x00100E68
	public EquipmentModel EquipmentModel
	{
		get
		{
			return this._equipmentModel;
		}
	}

	// Token: 0x17000626 RID: 1574
	// (get) Token: 0x06002CAD RID: 11437 RVA: 0x00102C70 File Offset: 0x00100E70
	public string IconName
	{
		get
		{
			return this.EquipmentModel.GetIconNameForGender(this._gender);
		}
	}

	// Token: 0x17000627 RID: 1575
	// (get) Token: 0x06002CAE RID: 11438 RVA: 0x00102C84 File Offset: 0x00100E84
	// (set) Token: 0x06002CAF RID: 11439 RVA: 0x00102C8C File Offset: 0x00100E8C
	public float Scale
	{
		get
		{
			return this._equipmentScale;
		}
		set
		{
			this._equipmentScale = value;
		}
	}

	// Token: 0x06002CB0 RID: 11440 RVA: 0x00102C98 File Offset: 0x00100E98
	public static Equipment CreateEquipment(Transform inParent, EquipmentModel inEquipmentModel, eGender inGender)
	{
		Equipment result;
		if (inEquipmentModel.IsWeapon)
		{
			result = Equipment.CreateWeapon(inParent, inEquipmentModel);
		}
		else
		{
			result = Equipment.CreateArmor(inParent, inEquipmentModel, inGender);
		}
		return result;
	}

	// Token: 0x06002CB1 RID: 11441 RVA: 0x00102CCC File Offset: 0x00100ECC
	public static Equipment CreateArmor(Transform inParent, string inDataName, eGender inGender)
	{
		EquipmentModel model = EquipmentCatalog.Instance.GetModel(inDataName);
		if (model)
		{
			return Equipment.CreateArmor(inParent, model, inGender);
		}
		return null;
	}

	// Token: 0x06002CB2 RID: 11442 RVA: 0x00102CFC File Offset: 0x00100EFC
	public static Equipment CreateArmor(Transform inParent, EquipmentModel inEquipmentModel, eGender inGender)
	{
		if (inEquipmentModel == null)
		{
			return null;
		}
		return new Equipment
		{
			_equipmentModel = inEquipmentModel,
			_parent = inParent,
			_gender = inGender
		};
	}

	// Token: 0x06002CB3 RID: 11443 RVA: 0x00102D34 File Offset: 0x00100F34
	public static Equipment CreateWeapon(Transform inParent, EquipmentModel inWeaponModel)
	{
		if (inWeaponModel == null)
		{
			return null;
		}
		return new Equipment
		{
			_equipmentModel = inWeaponModel,
			_parent = inParent
		};
	}

	// Token: 0x06002CB4 RID: 11444 RVA: 0x00102D64 File Offset: 0x00100F64
	public bool IsEqual(Equipment other)
	{
		return other != null && (other._equipmentModel == this._equipmentModel && other._gender == this._gender) && other._parent == this._parent;
	}

	// Token: 0x06002CB5 RID: 11445 RVA: 0x00102DB8 File Offset: 0x00100FB8
	private void InstantiateModel()
	{
		if (this._instantiateModel || this._equipmentModel == null)
		{
			return;
		}
		if (this._equipmentModel.IsWeapon)
		{
			GameObject rightHandPrefab = this._equipmentModel.RightHandPrefab;
			if (rightHandPrefab != null)
			{
				this.InstantiateModel(rightHandPrefab, out this._modelInstances, false);
			}
			GameObject leftHandPrefab = this._equipmentModel.LeftHandPrefab;
			if (leftHandPrefab != null)
			{
				this.InstantiateModel(leftHandPrefab, out this._leftModelInstance, true);
			}
		}
		else
		{
			GameObject prefabForGender = this._equipmentModel.GetPrefabForGender(this._gender);
			if (prefabForGender != null)
			{
				this.InstantiateModel(prefabForGender, out this._modelInstances, false);
			}
		}
		this._instantiateModel = true;
	}

	// Token: 0x06002CB6 RID: 11446 RVA: 0x00102E78 File Offset: 0x00101078
	private void InstantiateModel(GameObject newItem, out Equipment.MeshDetail[] outDetail, bool leftHand = false)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(newItem);
		this.LoadEquipmentMaterials(gameObject, this._equipmentModel, this._gender, leftHand);
		if (Equipment.InitMeshDetail(this._parent, gameObject, out outDetail))
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	// Token: 0x17000628 RID: 1576
	// (get) Token: 0x06002CB7 RID: 11447 RVA: 0x00102EB8 File Offset: 0x001010B8
	// (set) Token: 0x06002CB8 RID: 11448 RVA: 0x00102EC0 File Offset: 0x001010C0
	public DyeModel CurrentSkin
	{
		get
		{
			return this._currentSkin;
		}
		set
		{
			if (this._currentSkin == value)
			{
				return;
			}
			this._currentSkin = value;
			this.SetDye(this._currentSkin, "_SkinGradient");
		}
	}

	// Token: 0x06002CB9 RID: 11449 RVA: 0x00102EF8 File Offset: 0x001010F8
	public void SetDye(DyeModel dye, string property)
	{
		if (dye != null && dye.GradientMap != null)
		{
			if (this._modelInstances != null)
			{
				for (int i = 0; i < this._modelInstances.Length; i++)
				{
					Renderer renderer = this._modelInstances[i].renderer;
					if (renderer && renderer.sharedMaterial && renderer.sharedMaterial.HasProperty(property))
					{
						renderer.material.SetTexture(property, dye.GradientMap);
						this.AddMaterialInstance(renderer.material);
					}
				}
			}
			if (this._leftModelInstance != null)
			{
				for (int j = 0; j < this._leftModelInstance.Length; j++)
				{
					Renderer renderer2 = this._leftModelInstance[j].renderer;
					if (renderer2 && renderer2.sharedMaterial && renderer2.sharedMaterial.HasProperty(property))
					{
						renderer2.material.SetTexture(property, dye.GradientMap);
						this.AddMaterialInstance(renderer2.material);
					}
				}
			}
		}
	}

	// Token: 0x17000629 RID: 1577
	// (get) Token: 0x06002CBA RID: 11450 RVA: 0x0010301C File Offset: 0x0010121C
	// (set) Token: 0x06002CBB RID: 11451 RVA: 0x00103024 File Offset: 0x00101224
	public FacialExpressionModel CurrentFace
	{
		get
		{
			return this._currentFace;
		}
		set
		{
			if (this._currentFace == value)
			{
				return;
			}
			this._currentFace = value;
			if (this._currentFace && this._currentFace.facialExpressionRef.Value)
			{
				if (this._modelInstances != null)
				{
					for (int i = 0; i < this._modelInstances.Length; i++)
					{
						Renderer renderer = this._modelInstances[i].renderer;
						if (renderer && renderer.sharedMaterial && renderer.sharedMaterial.HasProperty("_FaceTex"))
						{
							renderer.material.SetTexture("_FaceTex", this._currentFace.facialExpressionRef.Value as Texture2D);
							this.AddMaterialInstance(renderer.material);
						}
					}
				}
				if (this._leftModelInstance != null)
				{
					for (int j = 0; j < this._leftModelInstance.Length; j++)
					{
						Renderer renderer2 = this._leftModelInstance[j].renderer;
						if (renderer2 && renderer2.sharedMaterial && renderer2.sharedMaterial.HasProperty("_FaceTex"))
						{
							renderer2.material.SetTexture("_FaceTex", this._currentFace.facialExpressionRef.Value as Texture2D);
							this.AddMaterialInstance(renderer2.material);
						}
					}
				}
			}
		}
	}

	// Token: 0x1700062A RID: 1578
	// (get) Token: 0x06002CBC RID: 11452 RVA: 0x0010319C File Offset: 0x0010139C
	// (set) Token: 0x06002CBD RID: 11453 RVA: 0x001031A4 File Offset: 0x001013A4
	public TattooModel CurrentTattoo
	{
		get
		{
			return this._currentTattoo;
		}
		set
		{
			if (this._currentTattoo == value)
			{
				return;
			}
			this._currentTattoo = value;
			if (this._currentTattoo && this._currentTattoo.TextureRef)
			{
				if (this._modelInstances != null)
				{
					for (int i = 0; i < this._modelInstances.Length; i++)
					{
						Renderer renderer = this._modelInstances[i].renderer;
						if (renderer && renderer.sharedMaterial && renderer.sharedMaterial.HasProperty("_Tattoo"))
						{
							renderer.material.SetTexture("_Tattoo", this._currentTattoo.TextureRef);
							this.AddMaterialInstance(renderer.material);
						}
					}
				}
				if (this._leftModelInstance != null)
				{
					for (int j = 0; j < this._leftModelInstance.Length; j++)
					{
						Renderer renderer2 = this._leftModelInstance[j].renderer;
						if (renderer2 && renderer2.sharedMaterial && renderer2.sharedMaterial.HasProperty("_Tattoo"))
						{
							renderer2.material.SetTexture("_Tattoo", this._currentTattoo.TextureRef);
							this.AddMaterialInstance(renderer2.material);
						}
					}
				}
			}
		}
	}

	// Token: 0x1700062B RID: 1579
	// (get) Token: 0x06002CBE RID: 11454 RVA: 0x00103304 File Offset: 0x00101504
	// (set) Token: 0x06002CBF RID: 11455 RVA: 0x0010330C File Offset: 0x0010150C
	public Color CurrentTattooColor
	{
		get
		{
			return this._currentTattooColor;
		}
		set
		{
			if (this._currentTattooColor.r == value.r && this._currentTattooColor.g == value.g && this._currentTattooColor.b == value.b)
			{
				return;
			}
			this._currentTattooColor = value;
			if (this._modelInstances != null)
			{
				for (int i = 0; i < this._modelInstances.Length; i++)
				{
					Renderer renderer = this._modelInstances[i].renderer;
					if (renderer && renderer.sharedMaterial && renderer.sharedMaterial.HasProperty("_TattooColor"))
					{
						renderer.material.SetColor("_TattooColor", this._currentTattooColor);
						this.AddMaterialInstance(renderer.material);
					}
				}
			}
			if (this._leftModelInstance != null)
			{
				for (int j = 0; j < this._leftModelInstance.Length; j++)
				{
					Renderer renderer2 = this._leftModelInstance[j].renderer;
					if (renderer2 && renderer2.sharedMaterial && renderer2.sharedMaterial.HasProperty("_TattooColor"))
					{
						renderer2.material.SetColor("_TattooColor", this._currentTattooColor);
						this.AddMaterialInstance(renderer2.material);
					}
				}
			}
		}
	}

	// Token: 0x1700062C RID: 1580
	// (get) Token: 0x06002CC0 RID: 11456 RVA: 0x00103470 File Offset: 0x00101670
	// (set) Token: 0x06002CC1 RID: 11457 RVA: 0x00103478 File Offset: 0x00101678
	public DyeModel CurrentPrimary
	{
		get
		{
			return this._currentPrimary;
		}
		set
		{
			if (this._currentPrimary == value)
			{
				return;
			}
			this._currentPrimary = value;
			if (this._currentPrimary && this._currentPrimary.GradientMap)
			{
				if (this._modelInstances != null)
				{
					for (int i = 0; i < this._modelInstances.Length; i++)
					{
						Renderer renderer = this._modelInstances[i].renderer;
						if (renderer && renderer.sharedMaterial && renderer.sharedMaterial.HasProperty("_ClothingGradient"))
						{
							renderer.material.SetTexture("_ClothingGradient", this._currentPrimary.GradientMap);
							this.AddMaterialInstance(renderer.material);
						}
					}
				}
				if (this._leftModelInstance != null)
				{
					for (int j = 0; j < this._leftModelInstance.Length; j++)
					{
						Renderer renderer2 = this._leftModelInstance[j].renderer;
						if (renderer2 && renderer2.sharedMaterial && renderer2.sharedMaterial.HasProperty("_ClothingGradient"))
						{
							renderer2.material.SetTexture("_ClothingGradient", this._currentPrimary.GradientMap);
							this.AddMaterialInstance(renderer2.material);
						}
					}
				}
			}
		}
	}

	// Token: 0x1700062D RID: 1581
	// (get) Token: 0x06002CC2 RID: 11458 RVA: 0x001035D8 File Offset: 0x001017D8
	// (set) Token: 0x06002CC3 RID: 11459 RVA: 0x001035E0 File Offset: 0x001017E0
	public Color DiffuseColor
	{
		get
		{
			return this._diffuseColor;
		}
		set
		{
			if (this._diffuseColor == value)
			{
				return;
			}
			this._diffuseColor = value;
			if (this._modelInstances != null)
			{
				for (int i = 0; i < this._modelInstances.Length; i++)
				{
					Renderer renderer = this._modelInstances[i].renderer;
					if (renderer != null && renderer.sharedMaterial != null)
					{
						renderer.material.color = this._diffuseColor;
						this.AddMaterialInstance(renderer.material);
					}
				}
			}
		}
	}

	// Token: 0x06002CC4 RID: 11460 RVA: 0x00103674 File Offset: 0x00101874
	public void Destroy()
	{
		if (this._modelInstances != null)
		{
			for (int i = 0; i < this._modelInstances.Length; i++)
			{
				this._modelInstances[i].Destroy();
			}
			this._modelInstances = null;
		}
		if (this._leftModelInstance != null)
		{
			for (int j = 0; j < this._leftModelInstance.Length; j++)
			{
				this._leftModelInstance[j].Destroy();
			}
			this._leftModelInstance = null;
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

	// Token: 0x1700062E RID: 1582
	// (get) Token: 0x06002CC5 RID: 11461 RVA: 0x00103744 File Offset: 0x00101944
	public Equipment.eSlot Slot
	{
		get
		{
			return (!this._equipmentModel) ? Equipment.eSlot.Invalid : this._equipmentModel.slot;
		}
	}

	// Token: 0x1700062F RID: 1583
	// (get) Token: 0x06002CC6 RID: 11462 RVA: 0x0010376C File Offset: 0x0010196C
	public bool Visible
	{
		get
		{
			return this._visible;
		}
	}

	// Token: 0x17000630 RID: 1584
	// (get) Token: 0x06002CC7 RID: 11463 RVA: 0x00103774 File Offset: 0x00101974
	public bool IsHair
	{
		get
		{
			EquipmentModel equipmentModel = this._equipmentModel;
			return equipmentModel && equipmentModel.isHair;
		}
	}

	// Token: 0x06002CC8 RID: 11464 RVA: 0x001037A4 File Offset: 0x001019A4
	public bool AssignBones(Transform inRoot)
	{
		if (inRoot == null)
		{
			return false;
		}
		if (this._boneRoot == inRoot && this._assignBonesSucceed)
		{
			return true;
		}
		this.InstantiateModel();
		this._assignBonesSucceed = false;
		this._boneRoot = inRoot;
		if (this._modelInstances != null)
		{
			for (int i = 0; i < this._modelInstances.Length; i++)
			{
				this._assignBonesSucceed = this._modelInstances[i].AssignBones(this._boneRoot);
				if (!this._assignBonesSucceed)
				{
					return this._assignBonesSucceed;
				}
			}
		}
		if (this._leftModelInstance != null)
		{
			for (int j = 0; j < this._leftModelInstance.Length; j++)
			{
				this._assignBonesSucceed = this._leftModelInstance[j].AssignBones(this._boneRoot);
				if (!this._assignBonesSucceed)
				{
					return this._assignBonesSucceed;
				}
			}
		}
		if ((this._modelInstances == null || this._modelInstances.Length == 0) && (this._leftModelInstance == null || this._leftModelInstance.Length == 0))
		{
			this._assignBonesSucceed = true;
		}
		return this._assignBonesSucceed;
	}

	// Token: 0x06002CC9 RID: 11465 RVA: 0x001038CC File Offset: 0x00101ACC
	public void Attach(Transform inParent, Transform inRightHand, Transform inLeftHand, bool isVisible)
	{
		this.Attach(inParent, inRightHand, inLeftHand, isVisible, Vector3.zero, Quaternion.identity);
	}

	// Token: 0x06002CCA RID: 11466 RVA: 0x001038F0 File Offset: 0x00101AF0
	public void Attach(Transform inParent, Transform inRightHand, Transform inLeftHand, bool isVisible, Vector3 localPosition, Quaternion localRotation)
	{
		this._visible = isVisible;
		if (this._modelInstances != null)
		{
			Transform inParent2 = (this._equipmentModel.slot != Equipment.eSlot.Weapon) ? inParent : inRightHand;
			for (int i = 0; i < this._modelInstances.Length; i++)
			{
				this._modelInstances[i].Attach(inParent2, this._visible, this._equipmentScale, localPosition, localRotation);
			}
		}
		if (this._leftModelInstance != null && inLeftHand != null)
		{
			for (int j = 0; j < this._leftModelInstance.Length; j++)
			{
				this._leftModelInstance[j].Attach(inLeftHand, this._visible, this._equipmentScale, localPosition, localRotation);
			}
		}
		else if (this._leftModelInstance != null)
		{
			DebugSystem.LogWarning("Attempting to equip a left handed weapon on a skeleton which does not have a left hand bone");
		}
	}

	// Token: 0x06002CCB RID: 11467 RVA: 0x001039C8 File Offset: 0x00101BC8
	public GameObject[] GetGameObjects()
	{
		int num = 0;
		if (this._modelInstances != null)
		{
			for (int i = 0; i < this._modelInstances.Length; i++)
			{
				if (this._modelInstances[i].skinInstance != null)
				{
					num++;
				}
				else if (this._modelInstances[i].staticInstance != null)
				{
					num++;
				}
			}
		}
		if (this._leftModelInstance != null)
		{
			for (int j = 0; j < this._leftModelInstance.Length; j++)
			{
				if (this._leftModelInstance[j].skinInstance != null)
				{
					num++;
				}
				else if (this._leftModelInstance[j].staticInstance != null)
				{
					num++;
				}
			}
		}
		GameObject[] array = new GameObject[num];
		int num2 = 0;
		if (this._modelInstances != null)
		{
			for (int k = 0; k < this._modelInstances.Length; k++)
			{
				if (this._modelInstances[k].skinInstance != null)
				{
					array[num2++] = this._modelInstances[k].skinInstance.gameObject;
				}
				else if (this._modelInstances[k].staticInstance != null)
				{
					array[num2++] = this._modelInstances[k].staticInstance.gameObject;
				}
			}
		}
		if (this._leftModelInstance != null)
		{
			for (int l = 0; l < this._leftModelInstance.Length; l++)
			{
				if (this._leftModelInstance[l].skinInstance != null)
				{
					array[num2++] = this._leftModelInstance[l].skinInstance.gameObject;
				}
				else if (this._leftModelInstance[l].staticInstance != null)
				{
					array[num2++] = this._leftModelInstance[l].staticInstance.gameObject;
				}
			}
		}
		return array;
	}

	// Token: 0x06002CCC RID: 11468 RVA: 0x00103BD4 File Offset: 0x00101DD4
	public void LoadEquipmentMaterials(GameObject inInstance, EquipmentModel model, eGender gender, bool leftHand = false)
	{
		SkinnedMeshRenderer[] componentsInChildren = inInstance.GetComponentsInChildren<SkinnedMeshRenderer>();
		MeshFilter[] componentsInChildren2 = inInstance.GetComponentsInChildren<MeshFilter>();
		if (componentsInChildren.Length + componentsInChildren2.Length <= 0)
		{
			return;
		}
		Material[] materialsForEquipment = this.GetMaterialsForEquipment(model, gender, leftHand);
		if (materialsForEquipment != null)
		{
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].name.Contains("Pauldrons"))
				{
					if (materialsForEquipment[1] != null)
					{
						componentsInChildren[i].material = materialsForEquipment[1];
					}
				}
				else if (materialsForEquipment[0] != null)
				{
					componentsInChildren[i].material = materialsForEquipment[0];
				}
			}
			for (int j = 0; j < componentsInChildren2.Length; j++)
			{
				if (materialsForEquipment[j] != null)
				{
					inInstance.GetComponent<Renderer>().material = materialsForEquipment[j];
				}
			}
		}
	}

	// Token: 0x06002CCD RID: 11469 RVA: 0x00103CA8 File Offset: 0x00101EA8
	public Material[] GetMaterialsForEquipment(EquipmentModel model, eGender _gender, bool leftHand = false)
	{
		Material[] array = new Material[(model.slot != Equipment.eSlot.Chest) ? 1 : 2];
		if (model.slot == Equipment.eSlot.Weapon)
		{
			if ((leftHand && (model.leftWeaponShaderRef == null || model.leftWeaponShaderRef.Value == null)) || (!leftHand && (model.rightWeaponShaderRef == null || model.rightWeaponShaderRef.Value == null)))
			{
				return array;
			}
			array[0] = new Material(((!leftHand) ? model.rightWeaponShaderRef.Value : model.leftWeaponShaderRef.Value) as Shader);
			array[0].SetTexture("_MainTex", ((!leftHand) ? model.rightWeaponDiffuseTextureRef.Value : model.leftWeaponDiffuseTextureRef.Value) as Texture2D);
		}
		else
		{
			bool flag = _gender == eGender.Male;
			if ((flag && (model.maleShaderRef == null || model.maleShaderRef.Value == null)) || (!flag && (model.femaleShaderRef == null || model.femaleShaderRef.Value == null)))
			{
				return null;
			}
			int num = 1;
			int num2 = 0;
			Texture2D texture2D = ((!flag) ? model.femaleDiffuseTextureRef.Value : model.maleDiffuseTextureRef.Value) as Texture2D;
			if (texture2D == null)
			{
				num2++;
			}
			array[0] = new Material(((!flag) ? model.femaleShaderRef.Value : model.maleShaderRef.Value) as Shader);
			array[0].SetTexture("_MainTex", texture2D);
			if (array[0].HasProperty("_DyeMaskMap"))
			{
				num++;
				Texture2D texture2D2 = ((!flag) ? model.femaleDyeMaskRef.Value : model.maleDyeMaskRef.Value) as Texture2D;
				array[0].SetTexture("_DyeMaskMap", texture2D2);
				if (texture2D2 == null)
				{
					num2++;
				}
			}
			if (array[0].HasProperty("_ClothingGradient"))
			{
				num++;
				Texture2D texture2D3 = ((!flag) ? model.femaleEquipmentDyeRef.Value : model.maleEquipmentDyeRef.Value) as Texture2D;
				array[0].SetTexture("_ClothingGradient", texture2D3);
				if (texture2D3 == null)
				{
					num2++;
				}
			}
			if (model.slot == Equipment.eSlot.Head)
			{
				if (array[0].HasProperty("_FaceTex"))
				{
					num++;
					Texture2D texture = ((!flag) ? model.femaleFaceTextureRef.Value : model.maleFaceTextureRef.Value) as Texture2D;
					array[0].SetTexture("_FaceTex", texture);
				}
				if (array[0].HasProperty("_Tattoo"))
				{
					num++;
					Texture2D texture2D4 = ((!flag) ? model.femaleTattooRef.Value : model.maleTattooRef.Value) as Texture2D;
					array[0].SetTexture("_Tattoo", texture2D4);
					if (texture2D4 == null)
					{
						num2++;
					}
				}
			}
			if (model.slot == Equipment.eSlot.Chest)
			{
				num++;
				Texture2D texture2D5 = ((!flag) ? model.femalePauldronTextureRef.Value : model.malePauldronTextureRef.Value) as Texture2D;
				array[1] = new Material(((!flag) ? model.femaleShaderRef.Value : model.maleShaderRef.Value) as Shader);
				array[1].SetTexture("_MainTex", texture2D5);
				if (texture2D5 == null)
				{
					num2++;
				}
				if (array[1].HasProperty("_DyeMaskMap"))
				{
					num++;
					Texture2D texture2D6 = ((!flag) ? model.femalePauldronDyeMaskRef.Value : model.malePauldronDyeMaskRef.Value) as Texture2D;
					array[1].SetTexture("_DyeMaskMap", texture2D6);
					if (texture2D6 == null)
					{
						num2++;
					}
				}
				if (array[1].HasProperty("_ClothingGradient"))
				{
					num++;
					Texture2D texture2D7 = ((!flag) ? model.maleEquipmentDyeRef.Value : model.maleEquipmentDyeRef.Value) as Texture2D;
					array[1].SetTexture("_ClothingGradient", texture2D7);
					if (texture2D7 == null)
					{
						num2++;
					}
				}
			}
			if (num == num2)
			{
				return null;
			}
		}
		return array;
	}

	// Token: 0x06002CCE RID: 11470 RVA: 0x0010411C File Offset: 0x0010231C
	public void SetGameObjectLayer(int inLayer)
	{
		if (this._modelInstances != null)
		{
			for (int i = 0; i < this._modelInstances.Length; i++)
			{
				if (this._modelInstances[i].skinInstance != null)
				{
					this._modelInstances[i].skinInstance.gameObject.layer = inLayer;
				}
				if (this._modelInstances[i].staticInstance != null)
				{
					this._modelInstances[i].staticInstance.gameObject.layer = inLayer;
				}
			}
		}
		if (this._leftModelInstance != null)
		{
			for (int j = 0; j < this._leftModelInstance.Length; j++)
			{
				if (this._leftModelInstance[j].skinInstance != null)
				{
					this._leftModelInstance[j].skinInstance.gameObject.layer = inLayer;
				}
				if (this._leftModelInstance[j].staticInstance != null)
				{
					this._leftModelInstance[j].staticInstance.gameObject.layer = inLayer;
				}
			}
		}
	}

	// Token: 0x06002CCF RID: 11471 RVA: 0x00104234 File Offset: 0x00102434
	private void AddMaterialInstance(Material material)
	{
		if (!this._materialInstances.Contains(material))
		{
			this._materialInstances.Add(material);
		}
	}

	// Token: 0x06002CD0 RID: 11472 RVA: 0x00104254 File Offset: 0x00102454
	public static bool InitMeshDetail(Transform inParent, GameObject inInstance, out Equipment.MeshDetail[] outDetail)
	{
		outDetail = null;
		SkinnedMeshRenderer[] componentsInChildren = inInstance.GetComponentsInChildren<SkinnedMeshRenderer>();
		MeshFilter[] componentsInChildren2 = inInstance.GetComponentsInChildren<MeshFilter>();
		bool inController = inInstance.GetComponentInChildren<EquipmentController>();
		if (componentsInChildren.Length + componentsInChildren2.Length <= 0)
		{
			return true;
		}
		bool result = true;
		outDetail = new Equipment.MeshDetail[componentsInChildren.Length + componentsInChildren2.Length];
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			outDetail[i] = new Equipment.MeshDetail(inParent, componentsInChildren[i], inController);
			if (outDetail[i].skinInstance && outDetail[i].skinInstance.gameObject == inInstance)
			{
				result = false;
			}
		}
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			int num = j + componentsInChildren.Length;
			outDetail[num] = new Equipment.MeshDetail(inParent, componentsInChildren2[j], inController);
			if (outDetail[num].staticInstance && outDetail[num].staticInstance.gameObject == inInstance)
			{
				result = false;
			}
		}
		return result;
	}

	// Token: 0x06002CD1 RID: 11473 RVA: 0x00104358 File Offset: 0x00102558
	public bool HasMeshInstance(GameObject go)
	{
		if (this._leftModelInstance != null)
		{
			for (int i = 0; i < this._leftModelInstance.Length; i++)
			{
				Equipment.MeshDetail meshDetail = this._leftModelInstance[i];
				if (meshDetail.skinInstance != null && meshDetail.skinInstance.gameObject == go)
				{
					return true;
				}
				if (meshDetail.staticInstance != null && meshDetail.staticInstance.gameObject == go)
				{
					return true;
				}
			}
		}
		if (this._modelInstances != null)
		{
			for (int j = 0; j < this._modelInstances.Length; j++)
			{
				Equipment.MeshDetail meshDetail2 = this._modelInstances[j];
				if (meshDetail2.skinInstance != null && meshDetail2.skinInstance.gameObject == go)
				{
					return true;
				}
				if (meshDetail2.staticInstance != null && meshDetail2.staticInstance.gameObject == go)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0400357E RID: 13694
	private EquipmentModel _equipmentModel;

	// Token: 0x0400357F RID: 13695
	private Equipment.MeshDetail[] _modelInstances;

	// Token: 0x04003580 RID: 13696
	private Equipment.MeshDetail[] _leftModelInstance;

	// Token: 0x04003581 RID: 13697
	private bool _visible;

	// Token: 0x04003582 RID: 13698
	private Transform _parent;

	// Token: 0x04003583 RID: 13699
	private float _equipmentScale = 1f;

	// Token: 0x04003584 RID: 13700
	private Transform _boneRoot;

	// Token: 0x04003585 RID: 13701
	private bool _instantiateModel;

	// Token: 0x04003586 RID: 13702
	private bool _assignBonesSucceed;

	// Token: 0x04003587 RID: 13703
	private DyeModel _currentSkin;

	// Token: 0x04003588 RID: 13704
	private DyeModel _currentPrimary;

	// Token: 0x04003589 RID: 13705
	private TattooModel _currentTattoo;

	// Token: 0x0400358A RID: 13706
	private FacialExpressionModel _currentFace;

	// Token: 0x0400358B RID: 13707
	private Color _currentTattooColor = Color.white;

	// Token: 0x0400358C RID: 13708
	private eGender _gender;

	// Token: 0x0400358D RID: 13709
	private List<Material> _materialInstances = new List<Material>();

	// Token: 0x0400358E RID: 13710
	private Color _diffuseColor;

	// Token: 0x0200056E RID: 1390
	public class MeshDetail
	{
		// Token: 0x06002CD2 RID: 11474 RVA: 0x00104464 File Offset: 0x00102664
		public MeshDetail(Transform inParent, SkinnedMeshRenderer inSkin, bool inController = false)
		{
			this.skinInstance = inSkin;
			if (this.skinInstance)
			{
				this.skinInstance.transform.parent = inParent;
				this.skinInstance.transform.localPosition = Vector3.zero;
				this.skinInstance.transform.localRotation = Quaternion.identity;
				this.skinInstance.transform.localScale = Vector3.one;
				if (this.skinInstance.rootBone != null)
				{
					this.rootBoneName = "h_male_rr";
				}
				if (this.skinInstance.bones.Length > 0)
				{
					this.boneNames = new string[this.skinInstance.bones.Length];
					for (int i = 0; i < this.boneNames.Length; i++)
					{
						this.boneNames[i] = this.skinInstance.bones[i].name;
					}
				}
				this.skinInstance.gameObject.SetActive(false);
				this.renderer = this.skinInstance;
			}
			this.hasController = inController;
		}

		// Token: 0x06002CD3 RID: 11475 RVA: 0x0010458C File Offset: 0x0010278C
		public MeshDetail(Transform inParent, MeshFilter inMeshFilter, bool inController = false)
		{
			this.staticInstance = inMeshFilter;
			if (this.staticInstance)
			{
				this.staticInstance.transform.parent = inParent;
				this.staticInstance.transform.localPosition = Vector3.zero;
				this.staticInstance.transform.localRotation = Quaternion.identity;
				this.staticInstance.transform.localScale = Vector3.one;
				this.staticInstance.gameObject.SetActive(false);
				this.renderer = this.staticInstance.GetComponent<Renderer>();
			}
			this.hasController = inController;
		}

		// Token: 0x06002CD4 RID: 11476 RVA: 0x0010463C File Offset: 0x0010283C
		public void Destroy()
		{
			if (this.skinInstance)
			{
				UnityEngine.Object.Destroy(this.skinInstance.gameObject);
			}
			else if (this.staticInstance)
			{
				UnityEngine.Object.Destroy(this.staticInstance.gameObject);
			}
		}

		// Token: 0x06002CD5 RID: 11477 RVA: 0x00104690 File Offset: 0x00102890
		public bool AssignBones(Transform inRoot)
		{
			if (this.skinInstance == null || this.hasController)
			{
				return true;
			}
			if (inRoot == null)
			{
				return false;
			}
			Transform transform = (this.rootBoneName.Length <= 0) ? inRoot : GameUtils.SearchHierarchyForBone(inRoot, this.rootBoneName, false, false);
			if (transform == null)
			{
				Debug.LogError(string.Concat(new string[]
				{
					"Object: ",
					this.skinInstance.name,
					" can not find the root bone: ",
					this.rootBoneName,
					" in hierarchy: ",
					inRoot.name
				}));
				return false;
			}
			Transform[] array = new Transform[this.boneNames.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = GameUtils.SearchHierarchyForBone(transform, this.boneNames[i], false, false);
				if (array[i] == null)
				{
					Debug.LogError(string.Concat(new string[]
					{
						"Object: ",
						this.skinInstance.name,
						" can not find the bone: ",
						this.boneNames[i],
						" in hierarchy: ",
						transform.name
					}));
					return false;
				}
			}
			this.skinInstance.rootBone = transform;
			this.skinInstance.bones = array;
			return true;
		}

		// Token: 0x06002CD6 RID: 11478 RVA: 0x001047F0 File Offset: 0x001029F0
		public void Attach(Transform inParent, bool isVisible, float inScale, Vector3 localPosition, Quaternion localRotation)
		{
			if (!isVisible && !Application.isPlaying)
			{
				if (this.skinInstance != null && this.skinInstance.gameObject != null)
				{
					UnityEngine.Object.Destroy(this.skinInstance.gameObject);
				}
				else if (this.staticInstance != null && this.staticInstance.gameObject != null)
				{
					UnityEngine.Object.Destroy(this.staticInstance.gameObject);
				}
				return;
			}
			if (this.skinInstance)
			{
				this.skinInstance.gameObject.SetActive(isVisible);
				this.skinInstance.transform.parent = inParent;
				this.skinInstance.transform.localPosition = localPosition;
				this.skinInstance.transform.localRotation = localRotation;
				this.skinInstance.transform.localScale = new Vector3(inScale, inScale, inScale);
				GameUtils.SetLayerRecursive(this.skinInstance.gameObject, inParent.gameObject.layer, new int[]
				{
					LayerMask.NameToLayer("Lightsaber")
				});
			}
			if (this.staticInstance)
			{
				this.staticInstance.gameObject.SetActive(isVisible);
				this.staticInstance.transform.parent = inParent;
				this.staticInstance.transform.localPosition = localPosition;
				this.staticInstance.transform.localRotation = localRotation;
				this.staticInstance.transform.localScale = new Vector3(inScale, inScale, inScale);
				GameUtils.SetLayerRecursive(this.staticInstance.gameObject, inParent.gameObject.layer, new int[]
				{
					LayerMask.NameToLayer("Lightsaber")
				});
			}
		}

		// Token: 0x0400358F RID: 13711
		public SkinnedMeshRenderer skinInstance;

		// Token: 0x04003590 RID: 13712
		public MeshFilter staticInstance;

		// Token: 0x04003591 RID: 13713
		public Renderer renderer;

		// Token: 0x04003592 RID: 13714
		public string rootBoneName = string.Empty;

		// Token: 0x04003593 RID: 13715
		public string[] boneNames;

		// Token: 0x04003594 RID: 13716
		public bool hasController;
	}

	// Token: 0x0200056F RID: 1391
	public enum eSlot
	{
		// Token: 0x04003596 RID: 13718
		Chest,
		// Token: 0x04003597 RID: 13719
		Leg,
		// Token: 0x04003598 RID: 13720
		Glove,
		// Token: 0x04003599 RID: 13721
		Helm,
		// Token: 0x0400359A RID: 13722
		Head,
		// Token: 0x0400359B RID: 13723
		Weapon,
		// Token: 0x0400359C RID: 13724
		Backpack,
		// Token: 0x0400359D RID: 13725
		CodeEnd,
		// Token: 0x0400359E RID: 13726
		Invalid = 2147483647
	}
}
