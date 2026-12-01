using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000A85 RID: 2693
public class SpiritSlotUIController : SlotController<SpiritInstance>
{
	// Token: 0x17000D34 RID: 3380
	// (get) Token: 0x060052DB RID: 21211 RVA: 0x001AB42C File Offset: 0x001A962C
	public override int SlotNumber
	{
		get
		{
			return (int)this.slot;
		}
	}

	// Token: 0x060052DC RID: 21212 RVA: 0x001AB434 File Offset: 0x001A9634
	public static string GetVFXPrefabForSlot(eElement element)
	{
		return "Bundles/VFX/FX_Enchants/FX_UI_DungeonPanel_" + element + "_2";
	}

	// Token: 0x060052DD RID: 21213 RVA: 0x001AB44C File Offset: 0x001A964C
	public static string GetLargeVFXPrefabForSlot(eElement element)
	{
		return "Bundles/VFX/FX_Enchants/FX_UI_DungeonPanel_" + element + "_2b";
	}

	// Token: 0x060052DE RID: 21214 RVA: 0x001AB464 File Offset: 0x001A9664
	protected override void Awake()
	{
		base.Awake();
		if (this.gearController == null)
		{
			GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_SpiritItem_Container");
			this.gearController = NGUITools.AddChild(base.gameObject, gameObject).GetComponent<SpiritItemController>();
			this.gearController.gameObject.SetActive(false);
			Assets.Unload(gameObject);
		}
		this._characterClass = CharacterManager.Instance.CurrentCharacter.GeneralRecord.Class;
		this._characterModel = GameUtils.GetLocalPlayerCharacterModel();
		this._newBannerPrefab = Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_NewBanner_Container");
		this.newBanner = NGUITools.AddChild(base.gameObject, this._newBannerPrefab);
		this.newBanner.SetActive(false);
		this._canShowVFX = false;
		this._insert = base.GetComponentInChildren<UIInsert>();
	}

	// Token: 0x060052DF RID: 21215 RVA: 0x001AB530 File Offset: 0x001A9730
	public void Start()
	{
		this.SetLevelRestriction();
		this.OnSetGear();
	}

	// Token: 0x060052E0 RID: 21216 RVA: 0x001AB540 File Offset: 0x001A9740
	public void ShowVFX()
	{
		this._canShowVFX = true;
		if (base.GetDisplayMode() == eGearDisplayMode.InspectScreen)
		{
			return;
		}
		if (base.GearInstance != null && base.GearInstance.Model.element.StrongAgainst() == this.setsUIController.DungeonElement)
		{
			this._insert.RemoveChildren();
			this.specialVFX = this._insert.LoadFromPrefab(SpiritSlotUIController.GetVFXPrefabForSlot(base.GearInstance.Model.element));
		}
		else
		{
			if (base.GearInstance == null && this.slotEnabled)
			{
				string resourcesPath = (!this.useLargeVFX) ? SpiritSlotUIController.GetVFXPrefabForSlot(eElement.None) : SpiritSlotUIController.GetLargeVFXPrefabForSlot(eElement.None);
				if (null != this._insert)
				{
					this._insert.RemoveChildren();
					this._insert.LoadFromPrefab(resourcesPath);
				}
			}
			else
			{
				this._insert.RemoveChildren();
			}
			if (this.specialVFX != null)
			{
				UnityEngine.Object.Destroy(this.specialVFX);
			}
		}
	}

	// Token: 0x060052E1 RID: 21217 RVA: 0x001AB664 File Offset: 0x001A9864
	public void ClearVFX()
	{
		this._canShowVFX = false;
		if (null != this._insert)
		{
		}
		if (this.specialVFX != null)
		{
			UnityEngine.Object.Destroy(this.specialVFX);
		}
		if (this._abilityVFX != null)
		{
			UnityEngine.Object.Destroy(this._abilityVFX);
		}
		if (this._spiritVFX != null)
		{
			UnityEngine.Object.Destroy(this._spiritVFX);
		}
	}

	// Token: 0x060052E2 RID: 21218 RVA: 0x001AB6E0 File Offset: 0x001A98E0
	public void OnDestroy()
	{
		Assets.Unload(this._newBannerPrefab);
	}

	// Token: 0x060052E3 RID: 21219 RVA: 0x001AB6F0 File Offset: 0x001A98F0
	public void SetHighlightedFrame(bool isShow)
	{
		if (this.slotEnabled)
		{
			this.highlightFrame.SetActive(isShow);
		}
	}

	// Token: 0x060052E4 RID: 21220 RVA: 0x001AB70C File Offset: 0x001A990C
	protected override void OnSetGear()
	{
		AbilityItemController component = this.abilityIcon.GetComponent<AbilityItemController>();
		if (this.costLabel != null)
		{
			this.costLabel.gameObject.SetActive(base.GearInstance == null);
		}
		if (this.slot == eSpiritEquipSlotType.Auto)
		{
			AutoAttackSetModel autoAttackSetModel = this._characterModel.autoAttack;
			if (base.GearInstance != null)
			{
				autoAttackSetModel = (base.GearInstance.Model.GetAutoAttackSet(this._characterClass) ?? autoAttackSetModel);
			}
			component.SetAutoAttack(autoAttackSetModel);
		}
		else
		{
			AbilityModel abilityModel = this._characterModel.GetDefaultAbility((eSlotNumber)this.slot);
			if (base.GearInstance != null)
			{
				abilityModel = (base.GearInstance.Model.GetAbility(this._characterClass, (eSlotNumber)this.slot) ?? abilityModel);
			}
			component.SetAbility(abilityModel);
		}
		this.ClearVFX();
		this.ShowVFX();
	}

	// Token: 0x060052E5 RID: 21221 RVA: 0x001AB7F4 File Offset: 0x001A99F4
	public void PlayElementFX()
	{
		base.StartCoroutine(this.CreateElementFX(base.GearInstance, this.slot));
		this.PostSpiritDropAudioEvent(base.GearInstance);
	}

	// Token: 0x060052E6 RID: 21222 RVA: 0x001AB828 File Offset: 0x001A9A28
	public override bool IsRelevantForGear(SpiritInstance gearInstance)
	{
		if (!CharacterManager.Instance.CurrentCharacter.SpiritsRecord.IsSlotUnlocked(this.SlotNumber))
		{
			return false;
		}
		switch (this.slot)
		{
		case eSpiritEquipSlotType.Auto:
			return gearInstance.Model.equippableInAutoAttack;
		case eSpiritEquipSlotType.Mobility:
			return gearInstance.Model.EquippableInSlot(eSlotNumber.Mobility);
		case eSpiritEquipSlotType.Charge:
			return gearInstance.Model.EquippableInSlot(eSlotNumber.Charge);
		case eSpiritEquipSlotType.AOE:
			return gearInstance.Model.EquippableInSlot(eSlotNumber.AOE);
		case eSpiritEquipSlotType.Ultimate:
			return gearInstance.Model.EquippableInSlot(eSlotNumber.Ultimate);
		default:
			return false;
		}
	}

	// Token: 0x060052E7 RID: 21223 RVA: 0x001AB8C0 File Offset: 0x001A9AC0
	private IEnumerator CreateElementFX(SpiritInstance spirit, eSpiritEquipSlotType equipSlot)
	{
		GameObject spiritVxPrefab = this.GetElementFxPrefab(spirit, 1);
		if (spiritVxPrefab != null)
		{
			if (this._spiritVFX != null)
			{
				UnityEngine.Object.Destroy(this._spiritVFX);
			}
			if (this._abilityVFX != null)
			{
				UnityEngine.Object.Destroy(this._abilityVFX);
			}
			this.abilityFXTarget.SetActive(false);
			this._spiritVFX = NGUITools.AddChild(this.spiritFXTarget, spiritVxPrefab);
			GameUtils.ChangeChildrenLayers(this._spiritVFX, "ParticleFX");
			yield return new WaitForSeconds(0.5f);
			GameObject abilityVxPrefab = this.GetElementFxPrefab(spirit, 2);
			this._abilityVFX = NGUITools.AddChild(this.abilityFXTarget, abilityVxPrefab);
			this._abilityVFX.transform.localScale = Vector3.one * 768f;
			GameUtils.ChangeChildrenLayers(this._abilityVFX, "ParticleFX");
			this.abilityFXTarget.SetActive(true);
			float timePassed = 0f;
			while (timePassed < 2f && this._canShowVFX)
			{
				timePassed += UnityEngine.Time.deltaTime;
				yield return null;
			}
			UnityEngine.Object.Destroy(this._spiritVFX);
			UnityEngine.Object.Destroy(this._abilityVFX);
			Assets.Unload(abilityVxPrefab);
			Assets.Unload(spiritVxPrefab);
		}
		yield return null;
		yield break;
	}

	// Token: 0x060052E8 RID: 21224 RVA: 0x001AB8EC File Offset: 0x001A9AEC
	private GameObject GetElementFxPrefab(SpiritInstance spirit, int index)
	{
		string str = string.Empty;
		switch (spirit.Model.element)
		{
		case eElement.Explosive:
			str = "FX_spiritActivate_explosive" + index;
			break;
		case eElement.Chemical:
			str = "FX_spiritActivate_chemical" + index;
			break;
		case eElement.Disruption:
			str = "FX_spiritActivate_disruption" + index;
			break;
		case eElement.Toxic:
			str = "FX_spiritActivate_toxic" + index;
			break;
		}
		return Assets.Load<GameObject>("Bundles/VFX/FX_UI/" + str);
	}

	// Token: 0x060052E9 RID: 21225 RVA: 0x001AB990 File Offset: 0x001A9B90
	private void PostSpiritDropAudioEvent(SpiritInstance spirit)
	{
		FusionAudio.eEvent eEvent = FusionAudio.eEvent.None;
		FusionAudio.eEvent evt = FusionAudio.eEvent.None;
		spirit.Model.element.GetSFX(ref eEvent, ref evt);
		if (eEvent != FusionAudio.eEvent.None)
		{
			FusionAudio.PostEvent(eEvent, true);
			FusionAudio.PostEvent(evt, true);
		}
	}

	// Token: 0x060052EA RID: 21226 RVA: 0x001AB9CC File Offset: 0x001A9BCC
	public void SetLevelRestriction()
	{
		if (this.setsUIController == null)
		{
			return;
		}
		CharacterRecord record = this.setsUIController.Record;
		this.slotEnabled = (record.SpiritsRecord.IsSlotUnlocked((int)this.slot) || base.GetDisplayMode() == eGearDisplayMode.InspectScreen);
		if (this.slotEnabled)
		{
			if (base.GetDisplayMode() == eGearDisplayMode.InspectScreen)
			{
				this.levelRequirementsLabel.enabled = false;
				this.newBanner.SetActive(false);
			}
			else if (!record.ProgressFlagsRecord.abilitySlotsOpenedFlags[(int)this.slot] && base.GearInstance == null)
			{
				this.levelRequirementsLabel.enabled = true;
				if (this.setsUIController.canShowUnlockAnimation)
				{
					record.ProgressFlagsRecord.abilitySlotsOpenedFlags[(int)this.slot] = true;
				}
			}
			else if (base.GearInstance != null)
			{
				this.levelRequirementsLabel.enabled = false;
				this.newBanner.SetActive(false);
			}
			else
			{
				this.levelRequirementsLabel.enabled = true;
				if (!this._willAnimateUnlock)
				{
					this.levelRequirementsLabel.color = Color.white;
					this.levelRequirementsLabel.text = "ID_UI_OPEN";
				}
				if (!record.ProgressFlagsRecord.abilitySlotsFilledFlags[(int)this.slot])
				{
					this.newBanner.SetActive(true);
				}
			}
			this.ShowVFX();
			this.emptySpiritIcon.enabled = true;
		}
		else
		{
			UnityEngine.Object.Destroy(base.GetComponent<UIDragDropContainer>());
			if (this.lockGestureIcon != null)
			{
				this.lockGestureIcon.gameObject.SetActive(true);
			}
			if (this.emptySpiritIcon != null)
			{
				this.emptySpiritIcon.enabled = false;
			}
			this.ClearVFX();
		}
	}

	// Token: 0x04005769 RID: 22377
	public eSpiritEquipSlotType slot;

	// Token: 0x0400576A RID: 22378
	public UITextureAsync abilityIcon;

	// Token: 0x0400576B RID: 22379
	public UISprite gestureIcon;

	// Token: 0x0400576C RID: 22380
	public UILabel costLabel;

	// Token: 0x0400576D RID: 22381
	public UILabel levelRequirementsLabel;

	// Token: 0x0400576E RID: 22382
	[HideInInspector]
	public GameObject newBanner;

	// Token: 0x0400576F RID: 22383
	public GameObject specialVFX;

	// Token: 0x04005770 RID: 22384
	public UISprite emptySpiritIcon;

	// Token: 0x04005771 RID: 22385
	public UISprite lockGestureIcon;

	// Token: 0x04005772 RID: 22386
	public SpiritSetsUIController setsUIController;

	// Token: 0x04005773 RID: 22387
	public GameObject unlockAniTarget;

	// Token: 0x04005774 RID: 22388
	public GameObject abilityFXTarget;

	// Token: 0x04005775 RID: 22389
	public GameObject spiritFXTarget;

	// Token: 0x04005776 RID: 22390
	public bool useLargeVFX;

	// Token: 0x04005777 RID: 22391
	private bool slotEnabled;

	// Token: 0x04005778 RID: 22392
	private GameObject _newBannerPrefab;

	// Token: 0x04005779 RID: 22393
	private eClass _characterClass;

	// Token: 0x0400577A RID: 22394
	private CharacterModel _characterModel;

	// Token: 0x0400577B RID: 22395
	private bool _willAnimateUnlock;

	// Token: 0x0400577C RID: 22396
	private bool _canShowVFX = true;

	// Token: 0x0400577D RID: 22397
	private GameObject _abilityVFX;

	// Token: 0x0400577E RID: 22398
	private GameObject _spiritVFX;

	// Token: 0x0400577F RID: 22399
	private UIInsert _insert;
}
