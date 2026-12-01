using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000A71 RID: 2673
public class SpiritPortraitUIController : MonoBehaviour
{
	// Token: 0x17000D1A RID: 3354
	// (get) Token: 0x0600520D RID: 21005 RVA: 0x001A64C4 File Offset: 0x001A46C4
	public GameObject GearFullPortrait
	{
		get
		{
			return this._prefab;
		}
	}

	// Token: 0x17000D1B RID: 3355
	// (get) Token: 0x0600520E RID: 21006 RVA: 0x001A64CC File Offset: 0x001A46CC
	// (set) Token: 0x0600520F RID: 21007 RVA: 0x001A64D4 File Offset: 0x001A46D4
	public GearModel Gear
	{
		get
		{
			return this._gear;
		}
		set
		{
			if (value is SpiritModel)
			{
				this.SetSpirit(value as SpiritModel);
			}
			else if (value is ItemModel)
			{
				this.SetItem(value as ItemModel);
			}
			else if (value == null)
			{
				this._gear = null;
			}
		}
	}

	// Token: 0x06005210 RID: 21008 RVA: 0x001A652C File Offset: 0x001A472C
	public void Awake()
	{
		if (this._gear == null && this.meshRenderer != null)
		{
			this.meshRenderer.enabled = false;
		}
	}

	// Token: 0x06005211 RID: 21009 RVA: 0x001A6568 File Offset: 0x001A4768
	protected void SetSpirit(SpiritModel spirit)
	{
		if (this._gear == spirit)
		{
			return;
		}
		this._gear = spirit;
		if (spirit != null)
		{
			this.LoadMainTexture(spirit.PortraitImagePath);
			this.LoadPrefab(spirit.FullPortraitRef);
			if (this._prefab != null)
			{
				if (this.specialShader != null)
				{
					Dictionary<Shader, Shader> dictionary = new Dictionary<Shader, Shader>();
					foreach (Renderer renderer in this._prefab.GetComponentsInChildren<Renderer>())
					{
						Shader shader = null;
						if (renderer.sharedMaterial != null && renderer.sharedMaterial.shader.name.Contains("Fusion"))
						{
							if (!dictionary.TryGetValue(renderer.sharedMaterial.shader, out shader))
							{
								shader = Shader.Find("Fusion/FX/Crew Hologram/" + renderer.sharedMaterial.shader.name.Split(new char[]
								{
									'/'
								})[2]);
								dictionary[renderer.sharedMaterial.shader] = shader;
							}
							Material material = new Material(renderer.sharedMaterial);
							material.shader = shader;
							renderer.sharedMaterial = material;
							this._mats.Add(material);
						}
					}
				}
				Animator component = this._prefab.GetComponent<Animator>();
				if (component != null && (component.runtimeAnimatorController.name.StartsWith("Player_") || component.runtimeAnimatorController.name.StartsWith("Crew_")))
				{
					eWeaponVariety eWeaponVariety = eWeaponVariety.None;
					NPCRuntimeAssembler component2 = this._prefab.GetComponent<NPCRuntimeAssembler>();
					if (component2 != null && component2.NPCPrefabRecipeModel != null)
					{
						NPCPrefabRecipeModel npcprefabRecipeModel = component2.NPCPrefabRecipeModel;
						for (int j = 0; j < npcprefabRecipeModel.equipmentNames.Count; j++)
						{
							NPCPrefabRecipeModel.EquipmentNameEntry equipmentNameEntry = npcprefabRecipeModel.equipmentNames[j];
							if (equipmentNameEntry.slot == Equipment.eSlot.Weapon)
							{
								EquipmentModel model = EquipmentCatalog.Instance.GetModel(equipmentNameEntry.name);
								eWeaponVariety = model.weaponVariety;
								break;
							}
						}
					}
					if (eWeaponVariety == eWeaponVariety.None)
					{
						if (component.runtimeAnimatorController.name.Contains("1H_Ranged"))
						{
							eWeaponVariety = eWeaponVariety.Pistol;
						}
						else if (component.runtimeAnimatorController.name.Contains("Melee"))
						{
							eWeaponVariety = eWeaponVariety.Melee;
						}
					}
					InventoryPlayerUIController inventoryPlayerUIController = this._prefab.GetComponent<InventoryPlayerUIController>();
					if (null == inventoryPlayerUIController)
					{
						inventoryPlayerUIController = this._prefab.AddComponent<InventoryPlayerUIController>();
					}
					eGender gender = (spirit.gender != SpiritModel.eGender.Male) ? eGender.Female : eGender.Male;
					inventoryPlayerUIController.InitAnimationController(this._prefab.GetComponent<Animator>(), eClass.Player, gender, InventoryPlayerUIController.eAnimatorControllerType.Spirit);
					inventoryPlayerUIController.SetWeaponVariety(eWeaponVariety);
					Coroutines.Run(this.StartAnimation(spirit, eWeaponVariety, inventoryPlayerUIController));
				}
			}
			base.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
		}
		else
		{
			this.CleanupTexture();
		}
	}

	// Token: 0x06005212 RID: 21010 RVA: 0x001A6884 File Offset: 0x001A4A84
	private IEnumerator StartAnimation(SpiritModel spirit, eWeaponVariety weaponVariety, InventoryPlayerUIController controller)
	{
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		controller.PlayEquipAnimation(Equipment.eSlot.Weapon);
		yield return null;
		yield break;
	}

	// Token: 0x06005213 RID: 21011 RVA: 0x001A68A8 File Offset: 0x001A4AA8
	protected void SetItem(ItemModel item)
	{
		if (this._gear == item)
		{
			return;
		}
		this._gear = item;
		this.SetItem(new List<ItemModel>
		{
			item
		});
	}

	// Token: 0x06005214 RID: 21012 RVA: 0x001A68E4 File Offset: 0x001A4AE4
	public void SetItem(List<ItemModel> items)
	{
		if (items != null)
		{
			if (items.Count == 1 && items[0] != null)
			{
				if (items[0].IsFragment)
				{
					if (items[0].HasEvolution)
					{
						eGender gender = CharacterManager.Instance.CurrentCharacter.GeneralRecord.gender;
						this.SetupPrefab(GachaEquipmentUtility.GetDummy(items[0].evolutionResult.itemArt, gender));
						SkinnedMeshRenderer[] componentsInChildren = base.GetComponentsInChildren<SkinnedMeshRenderer>();
						float num = float.MaxValue;
						Equipment.eSlot slot = items[0].evolutionResult.itemArt.slot;
						string[] array;
						if (slot == Equipment.eSlot.Chest)
						{
							array = new string[]
							{
								"Pauldron",
								"Chest"
							};
						}
						else if (slot == Equipment.eSlot.Leg)
						{
							array = new string[]
							{
								"Lowerbody"
							};
						}
						else
						{
							array = new string[]
							{
								slot.ToString()
							};
						}
						foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
						{
							if (slot == Equipment.eSlot.Helm && skinnedMeshRenderer.gameObject.name.Contains("Head") && !items[0].evolutionResult.itemArt.ShowHairWithHelmet)
							{
								skinnedMeshRenderer.gameObject.SetActive(false);
							}
							bool flag = true;
							for (int j = 0; j < array.Length; j++)
							{
								if (skinnedMeshRenderer.gameObject.name.Contains(array[j]))
								{
									flag = false;
								}
							}
							if (!flag)
							{
								num = Mathf.Min(num, skinnedMeshRenderer.bounds.min.y);
								if (skinnedMeshRenderer.gameObject.activeInHierarchy && skinnedMeshRenderer.sharedMaterial != null)
								{
									Shader shader = Shader.Find("Fusion/FX/Crew Hologram/Diffuse");
									Material material = new Material(skinnedMeshRenderer.sharedMaterial);
									material.shader = shader;
									skinnedMeshRenderer.sharedMaterial = material;
									this._mats.Add(material);
								}
							}
						}
						if (this._prefab != null)
						{
							base.transform.position = this._prefab.transform.position - Vector3.up * num;
						}
					}
				}
				else if ((items[0].IsMaterial || items[0].IsGem) && items[0].revealModel != null)
				{
					this.LoadPrefab(items[0].revealModel);
					base.transform.localScale = new Vector3(2f, 2f, 2f);
				}
				else if (items[0].itemArt.IsWeapon)
				{
					ResourcesReference rightHandPrefabRef = items[0].itemArt.rightHandPrefabRef;
					ResourcesReference leftHandPrefabRef = items[0].itemArt.leftHandPrefabRef;
					this.LoadPrefab(string.IsNullOrEmpty(rightHandPrefabRef.fileName) ? leftHandPrefabRef : rightHandPrefabRef);
					base.transform.localScale = new Vector3(1.7f, 1.7f, 1.7f);
				}
				else
				{
					eGender gender2 = CharacterManager.Instance.CurrentCharacter.GeneralRecord.gender;
					this.SetupPrefab(GachaEquipmentUtility.GetDummy(items[0].itemArt, gender2));
					SkinnedMeshRenderer[] componentsInChildren2 = base.GetComponentsInChildren<SkinnedMeshRenderer>();
					float num2 = float.MaxValue;
					foreach (SkinnedMeshRenderer skinnedMeshRenderer2 in componentsInChildren2)
					{
						num2 = Mathf.Min(num2, skinnedMeshRenderer2.bounds.min.y);
					}
					if (this._prefab != null)
					{
						base.transform.position = this._prefab.transform.position - Vector3.up * num2;
					}
				}
				if (this._prefab == null)
				{
					DebugSystem.LogError("Error spawning gacha item: '{0}'", new object[]
					{
						items[0].name
					});
				}
			}
			else
			{
				eGender gender3 = CharacterManager.Instance.CurrentCharacter.GeneralRecord.gender;
				List<EquipmentModel> list = new List<EquipmentModel>();
				for (int l = 0; l < items.Count; l++)
				{
					ItemModel itemModel = items[l];
					if (itemModel != null && itemModel.IsEquipment && itemModel.itemArt != null && !itemModel.itemArt.IsWeapon)
					{
						list.Add(itemModel.itemArt);
					}
				}
				this.SetupPrefab(GachaEquipmentUtility.GetDummy(list, gender3));
				SkinnedMeshRenderer[] componentsInChildren3 = base.GetComponentsInChildren<SkinnedMeshRenderer>();
				float num3 = float.MaxValue;
				foreach (SkinnedMeshRenderer skinnedMeshRenderer3 in componentsInChildren3)
				{
					num3 = Mathf.Min(num3, skinnedMeshRenderer3.bounds.min.y);
				}
				if (this._prefab != null)
				{
					base.transform.position = this._prefab.transform.position - Vector3.up * num3;
				}
			}
		}
		else
		{
			this.CleanupTexture();
		}
		if (items[0].itemArt.IsWeapon && this._prefab != null)
		{
			WeaponController componentInChildren = this._prefab.GetComponentInChildren<WeaponController>();
			if (componentInChildren != null)
			{
				componentInChildren.isInventory = true;
				base.StartCoroutine(this.SpecialOnInventory(componentInChildren));
			}
		}
	}

	// Token: 0x06005215 RID: 21013 RVA: 0x001A6EC8 File Offset: 0x001A50C8
	private IEnumerator SpecialOnInventory(WeaponController controller)
	{
		yield return new WaitForSeconds(1.5f);
		controller.WeaponSpecialOn(false);
		yield return null;
		yield break;
	}

	// Token: 0x06005216 RID: 21014 RVA: 0x001A6EEC File Offset: 0x001A50EC
	public void SetOverrideModelHolder(Transform newHolder)
	{
		if (this._prefab != null)
		{
			this._prefab.transform.parent = newHolder;
		}
	}

	// Token: 0x06005217 RID: 21015 RVA: 0x001A6F1C File Offset: 0x001A511C
	public void OnDestroy()
	{
		this.CleanupTexture();
		this.CleanupPrefab();
	}

	// Token: 0x06005218 RID: 21016 RVA: 0x001A6F2C File Offset: 0x001A512C
	private void LoadPrefab(ResourcesReference resource)
	{
		if (!string.IsNullOrEmpty(resource.fileName))
		{
			UnityEngine.Object value = resource.Value;
			if (value != null)
			{
				this.SetupPrefab(UnityEngine.Object.Instantiate(value) as GameObject);
			}
			else
			{
				DebugSystem.LogError("Error spawning gacha prefab: '{0}' doesn't exist", new object[]
				{
					resource.fileName
				});
			}
		}
	}

	// Token: 0x06005219 RID: 21017 RVA: 0x001A6F8C File Offset: 0x001A518C
	private void SetupPrefab(GameObject prefab)
	{
		this.CleanupPrefab();
		if (prefab.GetComponent<AnimationEventListener>() == null)
		{
			prefab.AddComponent<AnimationEventListener>();
		}
		this._prefab = prefab;
		Vector3 localScale = this._prefab.transform.localScale;
		Vector3 localPosition = this._prefab.transform.localPosition;
		this._prefab.transform.parent = base.transform;
		this._prefab.transform.localScale = localScale;
		this._prefab.transform.localPosition = localPosition;
		this._prefab.transform.localRotation = Quaternion.identity;
		GameUtils.ChangeChildrenLayers(this._prefab, "InSceneUI");
		for (int i = 0; i < this._prefab.transform.childCount; i++)
		{
			Renderer component = this._prefab.transform.GetChild(i).GetComponent<Renderer>();
			if (component != null)
			{
				component.shadowCastingMode = ShadowCastingMode.Off;
			}
		}
		Transform transform = this._prefab.transform.FindChild(eSkeletonBone.Weapon.SkeletonPath());
		if (transform != null)
		{
			for (int j = 0; j < transform.childCount; j++)
			{
				Renderer component2 = transform.GetChild(j).GetComponent<Renderer>();
				if (component2 != null)
				{
					component2.shadowCastingMode = ShadowCastingMode.Off;
				}
			}
		}
		Transform transform2 = this._prefab.transform.FindChild(eSkeletonBone.Weapon2.SkeletonPath());
		if (transform2 != null)
		{
			for (int k = 0; k < transform2.childCount; k++)
			{
				Renderer component3 = transform2.GetChild(k).GetComponent<Renderer>();
				if (component3 != null)
				{
					component3.shadowCastingMode = ShadowCastingMode.Off;
				}
			}
		}
	}

	// Token: 0x0600521A RID: 21018 RVA: 0x001A7158 File Offset: 0x001A5358
	private void LoadMainTexture(string path)
	{
		if (!string.IsNullOrEmpty(path) && this.meshRenderer != null)
		{
			this.CleanupTexture();
			this._cachedTexturePath = path;
			TexturePoolManager.Instance.LoadTexture(this._cachedTexturePath, this, SafeAction.Wrap<bool, string, Texture2D>(this, delegate(bool success, string textureName, Texture2D texture)
			{
				if (textureName != this._cachedTexturePath)
				{
					TexturePoolManager.Instance.ReleaseTexture(textureName, false);
					return;
				}
				this.meshRenderer.enabled = true;
				if (texture != null)
				{
					this.meshRenderer.material.mainTexture = texture;
				}
			}));
		}
	}

	// Token: 0x0600521B RID: 21019 RVA: 0x001A71B4 File Offset: 0x001A53B4
	private void CleanupTexture()
	{
		if (this.meshRenderer != null)
		{
			this.meshRenderer.material.mainTexture = null;
			this.meshRenderer.enabled = false;
		}
		if (!string.IsNullOrEmpty(this._cachedTexturePath))
		{
			TexturePoolManager.Instance.ReleaseTexture(this._cachedTexturePath, false);
			this._cachedTexturePath = string.Empty;
		}
	}

	// Token: 0x0600521C RID: 21020 RVA: 0x001A721C File Offset: 0x001A541C
	private void CleanupPrefab()
	{
		if (this._prefab != null)
		{
			UnityEngine.Object.Destroy(this._prefab);
		}
		if (this._mats.Count > 0)
		{
			foreach (Material obj in this._mats)
			{
				UnityEngine.Object.Destroy(obj);
			}
			this._mats.Clear();
		}
	}

	// Token: 0x0400568A RID: 22154
	private string _cachedTexturePath;

	// Token: 0x0400568B RID: 22155
	private GameObject _prefab;

	// Token: 0x0400568C RID: 22156
	public MeshRenderer meshRenderer;

	// Token: 0x0400568D RID: 22157
	public Shader specialShader;

	// Token: 0x0400568E RID: 22158
	private Shader fragmentDisplayShader;

	// Token: 0x0400568F RID: 22159
	private List<Material> _mats = new List<Material>();

	// Token: 0x04005690 RID: 22160
	private GearModel _gear;
}
