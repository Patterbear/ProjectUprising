using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200073B RID: 1851
public class AbilityInfoSlotController : AbilityGearController
{
	// Token: 0x0600362E RID: 13870 RVA: 0x00131594 File Offset: 0x0012F794
	protected override void Awake()
	{
		base.Awake();
		this._desaturationMaterial = Assets.Load<Material>("Materials/DesaturationTextureMaterial");
		if (this._desaturationMaterial == null)
		{
			DebugSystem.Log("Couldn't load desaturation material", LogType.Error);
		}
		base.OnDragEvent += this.OnDrag;
		this._abilityComponent.AbilitiesChangedEvent += this.UpdateGearInstance;
		this.UpdateGearInstance();
	}

	// Token: 0x17000753 RID: 1875
	// (get) Token: 0x0600362F RID: 13871 RVA: 0x00131604 File Offset: 0x0012F804
	public override bool IsDraggable
	{
		get
		{
			return !this.IsEquipped;
		}
	}

	// Token: 0x17000754 RID: 1876
	// (get) Token: 0x06003630 RID: 13872 RVA: 0x00131610 File Offset: 0x0012F810
	public override bool IsEquipped
	{
		get
		{
			return this._abilityComponent.IsAbilityEquipped(base.GearInstance);
		}
	}

	// Token: 0x06003631 RID: 13873 RVA: 0x00131624 File Offset: 0x0012F824
	protected void OnDestroy()
	{
		this._abilityComponent.AbilitiesChangedEvent -= this.UpdateGearInstance;
		base.OnDragEvent -= this.OnDrag;
		Assets.Unload(this._desaturationMaterial);
	}

	// Token: 0x06003632 RID: 13874 RVA: 0x00131668 File Offset: 0x0012F868
	public void EquipToggle()
	{
		if (this._wasTooltipped)
		{
			this._wasTooltipped = false;
			return;
		}
		if (this.IsEquipped)
		{
			this._abilityComponent.UnequipAbility(base.GearInstance.Model.slotNumber);
		}
		else
		{
			this._abilityComponent.EquipAbility(base.GearInstance, base.GearInstance.Model.slotNumber);
		}
	}

	// Token: 0x06003633 RID: 13875 RVA: 0x001316D4 File Offset: 0x0012F8D4
	private void OnDrag(bool isDrag)
	{
		this.selectionFrames.ForEach(delegate(UISprite sprite)
		{
			sprite.color = ((!isDrag) ? this.unselectedColor : this.selectedColor);
		});
	}

	// Token: 0x06003634 RID: 13876 RVA: 0x0013170C File Offset: 0x0012F90C
	protected override void UpdateGearInstance()
	{
		base.UpdateGearInstance();
		if (base.GearInstance != null)
		{
			this.activeSlot.SetActive(base.GearInstance.Model.IsActive);
			this.passiveSlot.SetActive(base.GearInstance.Model.IsPassive);
			PlayerController playerController = PlayerManager.LocalPlayerController();
			this.abilityDescription.LiteralText = playerController.Stats.GetTaggedDescription(GlobalStringData.GetLocalizedString(base.GearInstance.Model.description, true));
			this.gestureIcon.spriteName = base.GearInstance.Model.GetGestureIcon();
			if (base.GearInstance.Model.weaponRequirements.Count > 0)
			{
				bool flag = this._abilityComponent.MeetsAbilityWeaponRequirements(base.GearInstance.Model);
				this.weaponRequirements.text = base.GearInstance.Model.WeaponRequirementString;
				this.weaponRequirements.color = ((!flag) ? GlobalUIData.Instance.genericRed : GlobalUIData.Instance.genericGrey);
			}
			else
			{
				this.weaponRequirements.LiteralText = string.Empty;
			}
			bool state = !this.IsEquipped && this._abilityComponent.IsAbilityNew(base.GearInstance);
			NGUITools.SetActive(this.newBanner, state);
		}
	}

	// Token: 0x04003ECA RID: 16074
	public UILabel abilityDescription;

	// Token: 0x04003ECB RID: 16075
	public UILabel weaponRequirements;

	// Token: 0x04003ECC RID: 16076
	public UISprite gestureIcon;

	// Token: 0x04003ECD RID: 16077
	public List<UISprite> selectionFrames;

	// Token: 0x04003ECE RID: 16078
	public GameObject newBanner;

	// Token: 0x04003ECF RID: 16079
	public GameObject passiveSlot;

	// Token: 0x04003ED0 RID: 16080
	public GameObject activeSlot;

	// Token: 0x04003ED1 RID: 16081
	public Color selectedColor = Color.white;

	// Token: 0x04003ED2 RID: 16082
	public Color unselectedColor = Color.blue;

	// Token: 0x04003ED3 RID: 16083
	private Material _desaturationMaterial;
}
