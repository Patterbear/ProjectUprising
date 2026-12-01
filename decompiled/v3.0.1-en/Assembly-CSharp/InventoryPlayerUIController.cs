using System;
using System.Collections;
using EB;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000312 RID: 786
public class InventoryPlayerUIController : MonoBehaviour
{
	// Token: 0x17000383 RID: 899
	// (get) Token: 0x060019EA RID: 6634 RVA: 0x000B1AEC File Offset: 0x000AFCEC
	// (set) Token: 0x060019EB RID: 6635 RVA: 0x000B1AF4 File Offset: 0x000AFCF4
	public bool PlayEquipAnimations
	{
		get
		{
			return this._playEquipAnimations;
		}
		set
		{
			this._playEquipAnimations = value;
		}
	}

	// Token: 0x17000384 RID: 900
	// (get) Token: 0x060019EC RID: 6636 RVA: 0x000B1B00 File Offset: 0x000AFD00
	public CharacterModel CharacterModel
	{
		get
		{
			return this._characterModel;
		}
	}

	// Token: 0x17000385 RID: 901
	// (get) Token: 0x060019ED RID: 6637 RVA: 0x000B1B08 File Offset: 0x000AFD08
	public GameObject SkinnedRigPrefab
	{
		get
		{
			return this._skinnedRigPrefabInstance;
		}
	}

	// Token: 0x060019EE RID: 6638 RVA: 0x000B1B10 File Offset: 0x000AFD10
	private void Awake()
	{
	}

	// Token: 0x060019EF RID: 6639 RVA: 0x000B1B14 File Offset: 0x000AFD14
	private void OnDestroy()
	{
		this.SetCharacterRecord(null);
		this.StopMonitoringAnimation();
		if (!string.IsNullOrEmpty(this._prefabName))
		{
			Assets.Unload(this._prefabName);
		}
		if (!string.IsNullOrEmpty(this._controllerName))
		{
			Assets.Unload(this._controllerName);
		}
	}

	// Token: 0x060019F0 RID: 6640 RVA: 0x000B1B68 File Offset: 0x000AFD68
	private void Update()
	{
		if (this._animationController != null)
		{
			if (this._animationController.IsInTransition(0) && this._resetStateAfterTransition)
			{
				this._animationController.SetDesiredState(eInventoryControllerStateCommand.Idle);
				this._resetStateAfterTransition = false;
			}
			if (this._animationController.IsInState(new int[]
			{
				this._idleAnimHash
			}))
			{
				this._animationController.SetBool(eCharacterAnimationParameter.Interrupt, false);
			}
		}
		if (this._shouldHideShadow)
		{
			this.RemoveShadow();
			this._shouldHideShadow = false;
		}
	}

	// Token: 0x060019F1 RID: 6641 RVA: 0x000B1BFC File Offset: 0x000AFDFC
	private void SetCharacterRecord(CharacterRecord record)
	{
		if (this._characterRecord != null)
		{
			this._characterRecord.CustomizationRecord.onHideHelmChange -= this.OnHideHelm;
			this._characterRecord.CustomizationRecord.onHideBackpackChange -= this.OnHideBackback;
			this._characterRecord.CustomizationRecord.VanitySetChanged -= this.UpdateModel;
			this._characterRecord.EquipmentRecord.ItemSetChangedEvent -= this.UpdateModel;
			this._characterRecord.EquipmentRecord.LoadEvent -= this.UpdateModel;
			this._characterRecord.EquipmentRecord.ItemEquippedEvent -= this.OnItemEquipped;
		}
		this._characterRecord = record;
		if (this._characterRecord != null)
		{
			this._characterRecord.CustomizationRecord.onHideHelmChange += this.OnHideHelm;
			this._characterRecord.CustomizationRecord.onHideBackpackChange += this.OnHideBackback;
			this._characterRecord.CustomizationRecord.VanitySetChanged += this.UpdateModel;
			this._characterRecord.EquipmentRecord.ItemSetChangedEvent += this.UpdateModel;
			this._characterRecord.EquipmentRecord.LoadEvent += this.UpdateModel;
			this._characterRecord.EquipmentRecord.ItemEquippedEvent += this.OnItemEquipped;
			this._characterModel = this._characterRecord.GeneralRecord.CharacterModel;
		}
	}

	// Token: 0x060019F2 RID: 6642 RVA: 0x000B1D8C File Offset: 0x000AFF8C
	public void SetPlayerUI(CharacterRecord characterRecord, bool hideHelm, eClass? forceClass = null, eGender? forceGender = null, RaceModel race = null, InventoryPlayerUIController.eAnimatorControllerType animationControllerType = InventoryPlayerUIController.eAnimatorControllerType.Inventory)
	{
		this._race = race;
		this._characterClass = eClass.Player;
		this._characterGender = eGender.Male;
		this.SetCharacterRecord(characterRecord);
		if (characterRecord != null)
		{
			this._characterClass = this._characterRecord.GeneralRecord.Class;
			this._characterGender = this._characterRecord.GeneralRecord.gender;
		}
		if (forceGender != null)
		{
			this._characterGender = forceGender.Value;
		}
		if (forceClass != null)
		{
			this._characterClass = forceClass.Value;
			this._characterModel = CharacterCatalog.Instance.GetPlayerModel(this._characterClass.ToString(), this._characterGender);
		}
		if (this._skinnedRigPrefabInstance != null)
		{
			UnityEngine.Object.Destroy(this._skinnedRigPrefabInstance);
			if (!string.IsNullOrEmpty(this._prefabName))
			{
				Assets.Unload(this._prefabName);
			}
			if (!string.IsNullOrEmpty(this._controllerName))
			{
				Assets.Unload(this._controllerName);
			}
		}
		this._prefabName = this._characterModel.PrefabNameFromGender(this._characterGender);
		this._skinnedRigPrefabInstance = (UnityEngine.Object.Instantiate(FusionLoader.Load(this._prefabName, eFileExtension.PREFAB), base.transform.position, Quaternion.identity) as GameObject);
		this._skinnedRigPrefabInstance.name = this._prefabName;
		this._skinnedRigPrefabInstance.tag = "CharacterMesh";
		this._skinnedRigPrefabInstance.transform.parent = base.transform;
		this._skinnedRigPrefabInstance.transform.localRotation = Quaternion.identity;
		this._skinnedRigPrefabInstance.transform.localScale = Vector3.one * this._characterModel.sizeScale;
		this._animator = this._skinnedRigPrefabInstance.GetComponent<Animator>();
		this.InitAnimationController(this._animator, this._characterClass, this._characterGender, animationControllerType);
		this.Refresh();
		if (!this._isInventory)
		{
			this.StartMonitoringAnimation();
		}
		this.RemoveShadow();
	}

	// Token: 0x060019F3 RID: 6643 RVA: 0x000B1F90 File Offset: 0x000B0190
	public void InitAnimationController(Animator animator, eClass characterClass, eGender gender, InventoryPlayerUIController.eAnimatorControllerType animationControllerType)
	{
		this._animator = animator;
		string arg = (gender != eGender.Male) ? "F" : "M";
		string text;
		switch (animationControllerType)
		{
		case InventoryPlayerUIController.eAnimatorControllerType.Inventory:
			text = "Inventory";
			break;
		case InventoryPlayerUIController.eAnimatorControllerType.Flourish:
			text = "Flourish";
			break;
		case InventoryPlayerUIController.eAnimatorControllerType.Selection:
			text = "Selection";
			break;
		case InventoryPlayerUIController.eAnimatorControllerType.SpeciesSelection:
			text = "SpeciesSelection";
			break;
		case InventoryPlayerUIController.eAnimatorControllerType.Victory:
			text = "Victory";
			break;
		case InventoryPlayerUIController.eAnimatorControllerType.Spirit:
			text = "Inventory";
			break;
		default:
			text = "Inventory";
			break;
		}
		this._controllerName = string.Format("Anim/{0}_{1}_{2}_Controller", characterClass.ToString(), arg, text);
		if (text.Equals("Inventory"))
		{
			this._isInventory = true;
		}
		else
		{
			this._isInventory = false;
		}
		if (!this._isInventory)
		{
			RuntimeAnimatorController runtimeAnimatorController = UnityEngine.Object.Instantiate(FusionLoader.Load(this._controllerName, eFileExtension.CONTROLLER)) as RuntimeAnimatorController;
			this._animator.runtimeAnimatorController = runtimeAnimatorController;
		}
		else
		{
			UnityEngine.Object.Destroy(this._animator.gameObject.GetComponent<CombatAnimationSwapSystem>());
			if (animationControllerType == InventoryPlayerUIController.eAnimatorControllerType.Spirit)
			{
				SpiritAnimationSwapSystem spiritAnimationSwapSystem = this._animator.gameObject.AddComponent<SpiritAnimationSwapSystem>();
				spiritAnimationSwapSystem.SetGender(gender);
			}
			else
			{
				InventoryAnimationSwapSystem inventoryAnimationSwapSystem = this._animator.gameObject.AddComponent<InventoryAnimationSwapSystem>();
				inventoryAnimationSwapSystem.SetGender(gender);
			}
		}
		this._portraitAnimHash = Animator.StringToHash("Base Layer.PortraitPose");
		this._idleAnimHash = Animator.StringToHash("Base Layer.Idle");
		this._animationController = base.gameObject.AddComponent<AnimationController>();
		this._animationController.Initialize(this._animator);
		if (!this._isInventory)
		{
			this.StartMonitoringAnimation();
		}
	}

	// Token: 0x060019F4 RID: 6644 RVA: 0x000B2154 File Offset: 0x000B0354
	public void Refresh()
	{
		if (this._skinnedRigPrefabInstance != null)
		{
			this._equipmentSwapSystem = this._skinnedRigPrefabInstance.GetComponent<EquipmentSwapSystem>();
			if (this._equipmentSwapSystem != null)
			{
				if (this._characterRecord != null)
				{
					this._equipmentSwapSystem.InitBaseEquipment(this._characterGender, this._characterRecord.GeneralRecord.Class);
					CharacterUtils.SetupEquipment(this._equipmentSwapSystem, this._characterRecord);
				}
				else
				{
					this._equipmentSwapSystem.InitBaseEquipment(this._characterGender, this._characterClass);
					CharacterUtils.SetupDefaultEquipment(this._equipmentSwapSystem, this._characterGender, this._characterClass, this._race);
				}
			}
		}
		else if (this._animator != null)
		{
			this._equipmentSwapSystem = this._animator.GetComponent<EquipmentSwapSystem>();
		}
		if (this._equipmentSwapSystem != null)
		{
			Equipment equipment = this._equipmentSwapSystem.GetEquipment(Equipment.eSlot.Weapon);
			if (equipment != null)
			{
				this.SetWeaponVariety(equipment.EquipmentModel.weaponVariety);
			}
		}
	}

	// Token: 0x060019F5 RID: 6645 RVA: 0x000B2268 File Offset: 0x000B0468
	public void SetWeaponVariety(eWeaponVariety weaponVariety)
	{
		this._animationController.SetFloat(eCharacterAnimationParameter.WeaponVariety, (float)weaponVariety);
	}

	// Token: 0x060019F6 RID: 6646 RVA: 0x000B227C File Offset: 0x000B047C
	public void OnHideHelm(bool hide)
	{
		this.UpdateModel();
	}

	// Token: 0x060019F7 RID: 6647 RVA: 0x000B2284 File Offset: 0x000B0484
	public void OnHideBackback(bool hide)
	{
		this.UpdateModel();
	}

	// Token: 0x060019F8 RID: 6648 RVA: 0x000B228C File Offset: 0x000B048C
	public void OnItemEquipped(eItemSlot slot, ItemInstance item)
	{
		this.UpdateModel();
		if (item != null)
		{
			this.PlayEquipAnimation((Equipment.eSlot)slot);
		}
		this.RemoveShadow();
	}

	// Token: 0x060019F9 RID: 6649 RVA: 0x000B22A8 File Offset: 0x000B04A8
	public void UpdateModel()
	{
		CharacterUtils.SetupEquipment(this._equipmentSwapSystem, this._characterRecord);
		this.RemoveShadow();
	}

	// Token: 0x060019FA RID: 6650 RVA: 0x000B22C4 File Offset: 0x000B04C4
	public void PlayEquipAnimation(Equipment.eSlot slot)
	{
		if (!this.PlayEquipAnimations)
		{
			return;
		}
		switch (slot)
		{
		case Equipment.eSlot.Chest:
			this._animationController.SetFloat(eCharacterAnimationParameter.EquipVariety, 1f);
			break;
		case Equipment.eSlot.Leg:
			this._animationController.SetFloat(eCharacterAnimationParameter.EquipVariety, 4f);
			break;
		case Equipment.eSlot.Glove:
			this._animationController.SetFloat(eCharacterAnimationParameter.EquipVariety, 2f);
			break;
		case Equipment.eSlot.Helm:
			this._animationController.SetFloat(eCharacterAnimationParameter.EquipVariety, 0f);
			break;
		case Equipment.eSlot.Weapon:
			this._animationController.SetFloat(eCharacterAnimationParameter.EquipVariety, 3f);
			break;
		case Equipment.eSlot.Backpack:
			this._animationController.SetFloat(eCharacterAnimationParameter.EquipVariety, 5f);
			break;
		}
		this._animationController.SetDesiredState(eInventoryControllerStateCommand.Equip);
		this._animationController.SetPlaybackSpeed(1f);
		this._resetStateAfterTransition = true;
		this._shouldHideShadow = true;
	}

	// Token: 0x060019FB RID: 6651 RVA: 0x000B23BC File Offset: 0x000B05BC
	public void OnSelected()
	{
		this._animator.StopPlayback();
		this._animationController.SetDesiredState(eInventoryControllerStateCommand.Selected);
		this._resetStateAfterTransition = false;
	}

	// Token: 0x060019FC RID: 6652 RVA: 0x000B23DC File Offset: 0x000B05DC
	public void Stop()
	{
		this._animationController.SetDesiredState(eInventoryControllerStateCommand.Idle);
	}

	// Token: 0x060019FD RID: 6653 RVA: 0x000B23EC File Offset: 0x000B05EC
	public void SetPortraitPose()
	{
		this._skinnedRigPrefabInstance.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
		this._animationController.SetDesiredState(eInventoryControllerStateCommand.Portrait);
	}

	// Token: 0x060019FE RID: 6654 RVA: 0x000B242C File Offset: 0x000B062C
	public bool IsInPortraitPose()
	{
		return this._animationController != null && this._animationController.IsInState(new int[]
		{
			this._portraitAnimHash
		});
	}

	// Token: 0x060019FF RID: 6655 RVA: 0x000B245C File Offset: 0x000B065C
	public void RemoveShadow()
	{
		if (null != this._skinnedRigPrefabInstance && PerformanceManager.DynamicShadowsEnabled)
		{
			for (int i = 0; i < this._skinnedRigPrefabInstance.transform.childCount; i++)
			{
				if (this._skinnedRigPrefabInstance.transform.GetChild(i).GetComponent<Renderer>() != null)
				{
					this._skinnedRigPrefabInstance.transform.GetChild(i).GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
				}
			}
			EquipmentSwapSystem component = this._skinnedRigPrefabInstance.GetComponent<EquipmentSwapSystem>();
			for (int j = 0; j < component.rightHand.childCount; j++)
			{
				component.rightHand.GetChild(j).GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
			}
			for (int k = 0; k < component.leftHand.childCount; k++)
			{
				component.leftHand.GetChild(k).GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
			}
		}
	}

	// Token: 0x06001A00 RID: 6656 RVA: 0x000B2554 File Offset: 0x000B0754
	public IEnumerator PlayVictoryAnimation()
	{
		this._animationController.SetDesiredState(eInventoryControllerStateCommand.Victory);
		yield return new WaitForSeconds(0.5f);
		this._animationController.SetDesiredState(eInventoryControllerStateCommand.Idle);
		yield break;
	}

	// Token: 0x06001A01 RID: 6657 RVA: 0x000B2570 File Offset: 0x000B0770
	private void StartMonitoringAnimation()
	{
		if (this._animationController != null)
		{
			this._animationController.OnWeaponSpecialOnEvent += this.WeaponSpecialOn;
			this._animationController.OnWeaponSpecialOffEvent += this.WeaponSpecialOff;
		}
	}

	// Token: 0x06001A02 RID: 6658 RVA: 0x000B25BC File Offset: 0x000B07BC
	private void StopMonitoringAnimation()
	{
		if (this._animationController != null)
		{
			this._animationController.OnWeaponSpecialOnEvent -= this.WeaponSpecialOn;
			this._animationController.OnWeaponSpecialOffEvent -= this.WeaponSpecialOff;
		}
	}

	// Token: 0x06001A03 RID: 6659 RVA: 0x000B2608 File Offset: 0x000B0808
	private void WeaponSpecialOn(AnimationController animController)
	{
		WeaponController componentInChildren = animController.GetComponentInChildren<WeaponController>();
		if (null != componentInChildren && componentInChildren.IsReady())
		{
			componentInChildren.isInventory = true;
			componentInChildren.WeaponSpecialOn(false);
		}
	}

	// Token: 0x06001A04 RID: 6660 RVA: 0x000B2644 File Offset: 0x000B0844
	private void WeaponSpecialOff(AnimationController animController)
	{
		WeaponController componentInChildren = animController.GetComponentInChildren<WeaponController>();
		if (null != componentInChildren && componentInChildren.IsReady())
		{
			componentInChildren.isInventory = true;
			componentInChildren.WeaponSpecialOff(false);
		}
	}

	// Token: 0x040014B5 RID: 5301
	public GameObject shadowObj;

	// Token: 0x040014B6 RID: 5302
	private bool _playEquipAnimations = true;

	// Token: 0x040014B7 RID: 5303
	private Animator _animator;

	// Token: 0x040014B8 RID: 5304
	private AnimationController _animationController;

	// Token: 0x040014B9 RID: 5305
	private EquipmentSwapSystem _equipmentSwapSystem;

	// Token: 0x040014BA RID: 5306
	private CharacterRecord _characterRecord;

	// Token: 0x040014BB RID: 5307
	private RaceModel _race;

	// Token: 0x040014BC RID: 5308
	private eClass _characterClass = eClass.Player;

	// Token: 0x040014BD RID: 5309
	private eGender _characterGender;

	// Token: 0x040014BE RID: 5310
	private string _controllerName = string.Empty;

	// Token: 0x040014BF RID: 5311
	private string _prefabName = string.Empty;

	// Token: 0x040014C0 RID: 5312
	private bool _resetStateAfterTransition;

	// Token: 0x040014C1 RID: 5313
	private bool _shouldHideShadow;

	// Token: 0x040014C2 RID: 5314
	private CharacterModel _characterModel;

	// Token: 0x040014C3 RID: 5315
	private GameObject _skinnedRigPrefabInstance;

	// Token: 0x040014C4 RID: 5316
	private int _idleAnimHash;

	// Token: 0x040014C5 RID: 5317
	private int _portraitAnimHash;

	// Token: 0x040014C6 RID: 5318
	private bool _isInventory;

	// Token: 0x02000313 RID: 787
	private enum eInventoryControllerEquipVariety
	{
		// Token: 0x040014C8 RID: 5320
		Helmet,
		// Token: 0x040014C9 RID: 5321
		Armor,
		// Token: 0x040014CA RID: 5322
		Gloves,
		// Token: 0x040014CB RID: 5323
		Weapon,
		// Token: 0x040014CC RID: 5324
		Leg,
		// Token: 0x040014CD RID: 5325
		Backpack
	}

	// Token: 0x02000314 RID: 788
	public enum eAnimatorControllerType
	{
		// Token: 0x040014CF RID: 5327
		Invalid,
		// Token: 0x040014D0 RID: 5328
		Inventory,
		// Token: 0x040014D1 RID: 5329
		Flourish,
		// Token: 0x040014D2 RID: 5330
		Selection,
		// Token: 0x040014D3 RID: 5331
		SpeciesSelection,
		// Token: 0x040014D4 RID: 5332
		Victory,
		// Token: 0x040014D5 RID: 5333
		Spirit
	}
}
