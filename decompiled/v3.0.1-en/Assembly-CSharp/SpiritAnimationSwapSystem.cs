using System;
using System.Collections.Generic;

// Token: 0x02000202 RID: 514
public class SpiritAnimationSwapSystem : AnimationSwapSystem
{
	// Token: 0x1700027A RID: 634
	// (get) Token: 0x060011E2 RID: 4578 RVA: 0x0008ADAC File Offset: 0x00088FAC
	public eGender SpiritGender
	{
		get
		{
			return this._spiritGender;
		}
	}

	// Token: 0x060011E3 RID: 4579 RVA: 0x0008ADB4 File Offset: 0x00088FB4
	public void SetGender(eGender gender)
	{
		this._spiritGender = gender;
	}

	// Token: 0x060011E4 RID: 4580 RVA: 0x0008ADC0 File Offset: 0x00088FC0
	protected override void SerializeAnimatorProperties()
	{
		base.SerializeAnimatorProperties();
	}

	// Token: 0x060011E5 RID: 4581 RVA: 0x0008ADC8 File Offset: 0x00088FC8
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

	// Token: 0x060011E6 RID: 4582 RVA: 0x0008AE28 File Offset: 0x00089028
	protected override string GetControllerPath(eWeaponVariety newType, eGender gender, bool defaultWeapon)
	{
		return SpiritAnimationSwapSystem._overrideControllerPaths[newType][(gender != eGender.Female) ? 0 : 1];
	}

	// Token: 0x060011E7 RID: 4583 RVA: 0x0008AE44 File Offset: 0x00089044
	protected override eGender GetCharacterGender()
	{
		return this.SpiritGender;
	}

	// Token: 0x060011E8 RID: 4584 RVA: 0x0008AE4C File Offset: 0x0008904C
	protected override bool ShouldUseOverworldPrefix()
	{
		return false;
	}

	// Token: 0x060011E9 RID: 4585 RVA: 0x0008AE50 File Offset: 0x00089050
	protected override void OnInitWeaponChange(Equipment weaponItem)
	{
		this._weaponItem = weaponItem;
		this.SpiritChangeWeapon(this._weaponItem);
	}

	// Token: 0x060011EA RID: 4586 RVA: 0x0008AE68 File Offset: 0x00089068
	protected override bool CheckAnimatorController()
	{
		return true;
	}

	// Token: 0x060011EB RID: 4587 RVA: 0x0008AE6C File Offset: 0x0008906C
	private void SpiritChangeWeapon(Equipment weaponItem)
	{
		if (weaponItem == null)
		{
			this.ChangeWeaponType(eWeaponVariety.Pistol);
		}
		else
		{
			this.ChangeWeaponType(weaponItem.EquipmentModel.weaponVariety);
		}
	}

	// Token: 0x060011EC RID: 4588 RVA: 0x0008AE94 File Offset: 0x00089094
	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (this._weaponItem != null)
		{
			this._weaponItem = null;
		}
	}

	// Token: 0x04000DFD RID: 3581
	private eGender _spiritGender;

	// Token: 0x04000DFE RID: 3582
	private Equipment _weaponItem;

	// Token: 0x04000DFF RID: 3583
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
				"Bundles/CharacterCore/OverrideControllers/Player_M_Lightsaber_Controller",
				"Bundles/CharacterCore/OverrideControllers/Player_F_Lightsaber_Controller"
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

	// Token: 0x02000203 RID: 515
	public class InventoryAnimationProperties
	{
		// Token: 0x04000E00 RID: 3584
		public int state;
	}
}
