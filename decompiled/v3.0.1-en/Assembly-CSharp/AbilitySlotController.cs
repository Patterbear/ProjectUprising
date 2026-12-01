using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200073D RID: 1853
public class AbilitySlotController : SlotController<AbilityInstance>
{
	// Token: 0x17000755 RID: 1877
	// (get) Token: 0x0600363D RID: 13885 RVA: 0x001319C0 File Offset: 0x0012FBC0
	// (set) Token: 0x0600363E RID: 13886 RVA: 0x001319C8 File Offset: 0x0012FBC8
	public bool IsToggled
	{
		get
		{
			return this.isToggled;
		}
		set
		{
			this.isToggled = value;
			this.UpdateState();
		}
	}

	// Token: 0x17000756 RID: 1878
	// (get) Token: 0x0600363F RID: 13887 RVA: 0x001319D8 File Offset: 0x0012FBD8
	public override int SlotNumber
	{
		get
		{
			return (int)this.slot;
		}
	}

	// Token: 0x17000757 RID: 1879
	// (get) Token: 0x06003640 RID: 13888 RVA: 0x001319E0 File Offset: 0x0012FBE0
	public bool IsFilterCurrentSlot
	{
		get
		{
			return ((ulong)this.abilitiesController.FilterType & (ulong)((long)this.FilterType)) != 0UL;
		}
	}

	// Token: 0x17000758 RID: 1880
	// (get) Token: 0x06003641 RID: 13889 RVA: 0x00131A00 File Offset: 0x0012FC00
	public bool HasFilterSelected
	{
		get
		{
			return this.abilitiesController.HasFilterSelected;
		}
	}

	// Token: 0x17000759 RID: 1881
	// (get) Token: 0x06003642 RID: 13890 RVA: 0x00131A10 File Offset: 0x0012FC10
	public uint SelectedFilterType
	{
		get
		{
			return this.abilitiesController.FilterType;
		}
	}

	// Token: 0x1700075A RID: 1882
	// (get) Token: 0x06003643 RID: 13891 RVA: 0x00131A20 File Offset: 0x0012FC20
	public EquipAbilitiesController.eFilterType FilterType
	{
		get
		{
			return eFilterTypeExtensions.SlotNumberToFilterType(this.slot);
		}
	}

	// Token: 0x06003644 RID: 13892 RVA: 0x00131A30 File Offset: 0x0012FC30
	public override bool IsRelevantForGear(AbilityInstance gearInstance)
	{
		return gearInstance.Model.slotNumber == this.slot;
	}

	// Token: 0x06003645 RID: 13893 RVA: 0x00131A48 File Offset: 0x0012FC48
	public void TypeToggle()
	{
		this.abilitiesController.SetFilterType((!this.IsFilterCurrentSlot) ? this.FilterType : EquipAbilitiesController.eFilterType.All, false);
		this.UpdateState();
	}

	// Token: 0x06003646 RID: 13894 RVA: 0x00131A84 File Offset: 0x0012FC84
	public void UnequipAbility()
	{
		if (base.GearInstance == null || (this.HasFilterSelected && !this.IsFilterCurrentSlot))
		{
			this.TypeToggle();
			return;
		}
		this._abilityComponent.UnequipAbility(base.GearInstance.Model.slotNumber);
	}

	// Token: 0x06003647 RID: 13895 RVA: 0x00131AD4 File Offset: 0x0012FCD4
	public void UpdateState()
	{
		if (this._abilityComponent == null)
		{
			return;
		}
		AbilityInstance equippedAbilityFromSlot = this._abilityComponent.GetEquippedAbilityFromSlot(this.slot);
		AbilityGearController abilityGearController = (AbilityGearController)this.gearController;
		bool flag = equippedAbilityFromSlot == null || this._abilityComponent.MeetsAbilityWeaponRequirements(equippedAbilityFromSlot.Model);
		if (equippedAbilityFromSlot != null)
		{
			this.requirementLabel.text = equippedAbilityFromSlot.Model.WeaponRequirementString;
			abilityGearController.Enable();
			this.feedbackLabel.LiteralText = string.Empty;
			this.gearController.gearIcon.gearTexture.material = (flag ? null : this._desaturationMaterial);
		}
		else
		{
			abilityGearController.Disable();
			this.feedbackLabel.text = (this.IsFilterCurrentSlot ? "ID_UI_TAPTOUNSELECT" : "ID_UI_TAPTOVIEWALL");
		}
		this.requirementOverlay.SetActive(!flag);
		this.container.alpha = ((this.HasFilterSelected && !this.IsFilterCurrentSlot) ? 0.5f : 1f);
		this.SetSelectionState(this.HasFilterSelected);
		base.SetGear(equippedAbilityFromSlot);
		NGUITools.SetActive(this.selectionIcon.gameObject, this.IsFilterCurrentSlot);
		NGUITools.SetActive(this.selectionFrame.gameObject, this.IsFilterCurrentSlot);
	}

	// Token: 0x06003648 RID: 13896 RVA: 0x00131C38 File Offset: 0x0012FE38
	public void SetSelectionState(bool value)
	{
		this.selectionFrames.ForEach(delegate(UISprite sprite)
		{
			sprite.color = ((!value) ? this.unselectedColor : this.selectedColor);
		});
		this.selectionLabels.ForEach(delegate(UILabel label)
		{
			label.color = ((!value) ? this.unselectedColor : this.selectedColor);
		});
	}

	// Token: 0x06003649 RID: 13897 RVA: 0x00131C88 File Offset: 0x0012FE88
	protected override void Awake()
	{
		base.Awake();
		this._desaturationMaterial = Assets.Load<Material>("Materials/DesaturationTextureMaterial");
		if (this._desaturationMaterial == null)
		{
			DebugSystem.Log("Couldn't load desaturation material", LogType.Error);
		}
		this._abilityComponent.AbilitiesChangedEvent += this.UpdateState;
		this.UpdateState();
	}

	// Token: 0x0600364A RID: 13898 RVA: 0x00131CE4 File Offset: 0x0012FEE4
	protected void OnDestroy()
	{
		this._abilityComponent.AbilitiesChangedEvent -= this.UpdateState;
		Assets.Unload(this._desaturationMaterial);
	}

	// Token: 0x0600364B RID: 13899 RVA: 0x00131D0C File Offset: 0x0012FF0C
	protected override void OnSetGear()
	{
		base.OnSetGear();
		this.dragDrop.GetComponent<BoxCollider>().enabled = !this._abilityComponent.IsEmptyOrDefault(this.slot);
	}

	// Token: 0x04003ED7 RID: 16087
	public EquipAbilitiesController abilitiesController;

	// Token: 0x04003ED8 RID: 16088
	public UISprite selectionFrame;

	// Token: 0x04003ED9 RID: 16089
	public UISprite selectionIcon;

	// Token: 0x04003EDA RID: 16090
	public UILabel feedbackLabel;

	// Token: 0x04003EDB RID: 16091
	public UIWidget container;

	// Token: 0x04003EDC RID: 16092
	public FusionDragDropItem dragDrop;

	// Token: 0x04003EDD RID: 16093
	public List<UISprite> selectionFrames;

	// Token: 0x04003EDE RID: 16094
	public List<UILabel> selectionLabels;

	// Token: 0x04003EDF RID: 16095
	public UILabel requirementLabel;

	// Token: 0x04003EE0 RID: 16096
	public GameObject requirementOverlay;

	// Token: 0x04003EE1 RID: 16097
	public Color selectedColor = Color.white;

	// Token: 0x04003EE2 RID: 16098
	public Color unselectedColor = Color.blue;

	// Token: 0x04003EE3 RID: 16099
	private Material _desaturationMaterial;

	// Token: 0x04003EE4 RID: 16100
	private bool isToggled;

	// Token: 0x04003EE5 RID: 16101
	public eSlotNumber slot;
}
