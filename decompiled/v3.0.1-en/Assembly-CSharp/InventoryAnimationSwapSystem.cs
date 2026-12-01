using System;
using System.Collections.Generic;

// Token: 0x020001FF RID: 511
public class InventoryAnimationSwapSystem : AnimationSwapSystem
{
	// Token: 0x17000274 RID: 628
	// (get) Token: 0x060011B6 RID: 4534 RVA: 0x0008A1E8 File Offset: 0x000883E8
	public eGender Gender
	{
		get
		{
			return this._gender;
		}
	}

	// Token: 0x060011B7 RID: 4535 RVA: 0x0008A1F0 File Offset: 0x000883F0
	public void SetGender(eGender gender)
	{
		this._gender = gender;
	}

	// Token: 0x060011B8 RID: 4536 RVA: 0x0008A1FC File Offset: 0x000883FC
	protected override void SerializeAnimatorProperties()
	{
		base.SerializeAnimatorProperties();
	}

	// Token: 0x060011B9 RID: 4537 RVA: 0x0008A204 File Offset: 0x00088404
	protected override void RestoreAnimatorProperties()
	{
		if (this._playerAnimator == null)
		{
			return;
		}
		if (!this._playerAnimator.isActiveAndEnabled)
		{
			return;
		}
		if (!this._playerAnimator.gameObject.activeSelf)
		{
			return;
		}
		if (!AnimationController.IsAnimationPlaying(this._playerAnimator, 0))
		{
			return;
		}
		base.RestoreAnimatorProperties();
	}

	// Token: 0x060011BA RID: 4538 RVA: 0x0008A264 File Offset: 0x00088464
	protected override string GetControllerPath(eWeaponVariety newType, eGender gender, bool defaultWeapon)
	{
		return InventoryAnimationSwapSystem._overrideControllerPaths[newType][(gender != eGender.Female) ? 0 : 1];
	}

	// Token: 0x060011BB RID: 4539 RVA: 0x0008A280 File Offset: 0x00088480
	protected override eGender GetCharacterGender()
	{
		return this.Gender;
	}

	// Token: 0x060011BC RID: 4540 RVA: 0x0008A288 File Offset: 0x00088488
	protected override bool ShouldUseOverworldPrefix()
	{
		return false;
	}

	// Token: 0x060011BD RID: 4541 RVA: 0x0008A28C File Offset: 0x0008848C
	protected override void StartMonitoringAnimation()
	{
		AnimationController animationController = GameUtils.FindFirstComponentUpwards<AnimationController>(base.transform);
		if (animationController != null)
		{
			animationController.OnWeaponSpecialOnEvent += this.WeaponSpecialOn;
			animationController.OnWeaponSpecialOffEvent += this.WeaponSpecialOff;
		}
	}

	// Token: 0x060011BE RID: 4542 RVA: 0x0008A2D8 File Offset: 0x000884D8
	protected override void StopMonitoringAnimation()
	{
		AnimationController animationController = GameUtils.FindFirstComponentUpwards<AnimationController>(base.transform);
		if (animationController != null)
		{
			animationController.OnWeaponSpecialOnEvent -= this.WeaponSpecialOn;
			animationController.OnWeaponSpecialOffEvent -= this.WeaponSpecialOff;
		}
	}

	// Token: 0x060011BF RID: 4543 RVA: 0x0008A324 File Offset: 0x00088524
	private void WeaponSpecialOn(AnimationController animController)
	{
		WeaponController componentInChildren = animController.GetComponentInChildren<WeaponController>();
		if (null != componentInChildren && componentInChildren.IsReady())
		{
			componentInChildren.isInventory = true;
			componentInChildren.WeaponSpecialOn(false);
		}
	}

	// Token: 0x060011C0 RID: 4544 RVA: 0x0008A360 File Offset: 0x00088560
	private void WeaponSpecialOff(AnimationController animController)
	{
		WeaponController componentInChildren = animController.GetComponentInChildren<WeaponController>();
		if (null != componentInChildren && componentInChildren.IsReady())
		{
			componentInChildren.isInventory = true;
			componentInChildren.WeaponSpecialOff(false);
		}
	}

	// Token: 0x04000DE7 RID: 3559
	private eGender _gender;

	// Token: 0x04000DE8 RID: 3560
	private static readonly Dictionary<eWeaponVariety, string[]> _overrideControllerPaths = new Dictionary<eWeaponVariety, string[]>
	{
		{
			eWeaponVariety.Melee,
			new string[]
			{
				"Bundles/CharacterCore/OverrideControllers/Player_M_1H_Melee_Inventory_Controller",
				"Bundles/CharacterCore/OverrideControllers/Player_F_1H_Melee_Inventory_Controller"
			}
		},
		{
			eWeaponVariety.Pistol,
			new string[]
			{
				"Bundles/CharacterCore/OverrideControllers/Player_M_1H_Ranged_Inventory_Controller",
				"Bundles/CharacterCore/OverrideControllers/Player_F_1H_Ranged_Inventory_Controller"
			}
		},
		{
			eWeaponVariety.Rifle,
			new string[]
			{
				"Bundles/CharacterCore/OverrideControllers/Player_M_2H_Ranged_Inventory_Controller",
				"Bundles/CharacterCore/OverrideControllers/Player_F_2H_Ranged_Inventory_Controller"
			}
		},
		{
			eWeaponVariety.Heavy,
			new string[]
			{
				"Bundles/CharacterCore/OverrideControllers/Player_M_2H_Heavy_Controller",
				"Bundles/CharacterCore/OverrideControllers/Player_F_2H_Heavy_Controller"
			}
		},
		{
			eWeaponVariety.Lightsaber,
			new string[]
			{
				"Bundles/CharacterCore/OverrideControllers/Player_M_Lightsaber_Inventory_Controller",
				"Bundles/CharacterCore/OverrideControllers/Player_F_Lightsaber_Inventory_Controller"
			}
		},
		{
			eWeaponVariety.Staff,
			new string[]
			{
				"Bundles/CharacterCore/OverrideControllers/Player_M_2H_Melee_Controller",
				"Bundles/CharacterCore/OverrideControllers/Player_F_2H_Melee_Controller"
			}
		}
	};
}
