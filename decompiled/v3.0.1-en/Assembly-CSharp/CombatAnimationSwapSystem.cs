using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020001FB RID: 507
public class CombatAnimationSwapSystem : AnimationSwapSystem
{
	// Token: 0x0600118D RID: 4493 RVA: 0x000894E8 File Offset: 0x000876E8
	protected override void Initialize()
	{
		if (this._playerAbilityComponent == null)
		{
			this._playerAbilityComponent = base.transform.parent.GetComponent<AbilityComponent>();
			if (this._playerAbilityComponent != null)
			{
				this._playerAbilityComponent.AbilitiesChangedEvent += this.SetAllAbilityAnimations;
			}
		}
	}

	// Token: 0x0600118E RID: 4494 RVA: 0x00089544 File Offset: 0x00087744
	protected override void SerializeAnimatorProperties()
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
		base.SerializeAnimatorProperties();
	}

	// Token: 0x0600118F RID: 4495 RVA: 0x000895A4 File Offset: 0x000877A4
	protected override void RestoreAnimatorProperties()
	{
		if (this._cachedAnimatorProperties == null)
		{
			return;
		}
		base.RestoreAnimatorProperties();
	}

	// Token: 0x06001190 RID: 4496 RVA: 0x000895B8 File Offset: 0x000877B8
	protected override void OnDestroy()
	{
		base.OnDestroy();
		this._playerAbilityComponent = null;
	}

	// Token: 0x06001191 RID: 4497 RVA: 0x000895C8 File Offset: 0x000877C8
	protected override string GetControllerPath(eWeaponVariety newType, eGender gender, bool defaultWeapon)
	{
		return CombatAnimationSwapSystem._overrideControllerPaths[newType][(gender != eGender.Female) ? 0 : 1];
	}

	// Token: 0x06001192 RID: 4498 RVA: 0x000895E4 File Offset: 0x000877E4
	private ItemModel GetWeaponItemModel()
	{
		ItemModel result = GlobalItemData.Instance.defaultBarbarianWeapon;
		if (base.gameObject.transform.parent.GetComponent<PlayerController>() != null)
		{
			ItemInventoryComponent itemInventory = base.gameObject.transform.parent.GetComponent<PlayerController>().ItemInventory;
			if (itemInventory != null)
			{
				ItemInstance itemInstance = itemInventory.ActiveItems[5];
				if (itemInstance != null)
				{
					result = itemInstance.Model;
				}
			}
		}
		return result;
	}

	// Token: 0x06001193 RID: 4499 RVA: 0x0008965C File Offset: 0x0008785C
	public void SetWeaponHolsterAnimationsEnabled(bool enabled)
	{
		if (this._playerOverrideController == null)
		{
			return;
		}
		if (!enabled)
		{
			if (this._weaponHolsteringOverrides == null)
			{
				this._weaponHolsteringOverrides = new Dictionary<AnimationClip, AnimationClip>();
				this.SerializeAnimatorProperties();
				AnimatorStateInfo[] animatorStateInfo = base.GetAnimatorStateInfo();
				string path = CombatAnimationSwapSystem._noWeaponHolsterControllerPaths[(this._playerGender != eGender.Female) ? 0 : 1];
				AnimatorOverrideController animatorOverrideController = Assets.Load<AnimatorOverrideController>(path);
				AnimationClipPair[] clips = this._playerOverrideController.clips;
				for (int i = 0; i < animatorOverrideController.clips.Length; i++)
				{
					AnimationClipPair animationClipPair = animatorOverrideController.clips[i];
					if (animationClipPair.overrideClip != null)
					{
						foreach (AnimationClipPair animationClipPair2 in clips)
						{
							if (animationClipPair2.originalClip == animationClipPair.originalClip)
							{
								if (this._weaponHolsteringOverrides.ContainsKey(animationClipPair2.originalClip))
								{
									this._weaponHolsteringOverrides[animationClipPair2.originalClip] = animationClipPair2.overrideClip;
								}
								else
								{
									this._weaponHolsteringOverrides.Add(animationClipPair2.originalClip, animationClipPair2.overrideClip);
								}
								animationClipPair2.overrideClip = animationClipPair.overrideClip;
							}
						}
					}
				}
				this._playerOverrideController.clips = clips;
				base.InitializeAndRestoreAnimator(this._playerAnimator, animatorStateInfo, null);
			}
			else
			{
				UnityEngine.Debug.LogWarning("trying to turn off weapon holster animations twice. weapon holster animations are already disabled!");
			}
		}
		else if (this._weaponHolsteringOverrides != null)
		{
			AnimationClipPair[] clips2 = this._playerOverrideController.clips;
			foreach (KeyValuePair<AnimationClip, AnimationClip> keyValuePair in this._weaponHolsteringOverrides)
			{
				foreach (AnimationClipPair animationClipPair3 in clips2)
				{
					if (animationClipPair3.originalClip == keyValuePair.Key)
					{
						animationClipPair3.overrideClip = keyValuePair.Value;
					}
				}
			}
			this._playerOverrideController.clips = clips2;
			this._weaponHolsteringOverrides = null;
		}
	}

	// Token: 0x06001194 RID: 4500 RVA: 0x00089894 File Offset: 0x00087A94
	protected override void OnWeaponTypeChanged(eWeaponVariety newType)
	{
		this._loadedAbilityAnimations.Clear();
		ItemModel weaponItemModel = this.GetWeaponItemModel();
		if (weaponItemModel != null && GameStateManager.Instance.State != eGameState.Overworld)
		{
			AnimationSwapUtils.SetAutoAttackAnimations(this._playerAnimator, this._playerOverrideController, weaponItemModel.autoAttackSet, this._playerGender);
			this.SetAllAbilityAnimationsWithOptions(false);
		}
	}

	// Token: 0x06001195 RID: 4501 RVA: 0x000898F4 File Offset: 0x00087AF4
	private void SetAllAbilityAnimations()
	{
		if (GameStateManager.Instance.State != eGameState.Overworld)
		{
			this.SetAllAbilityAnimationsWithOptions(true);
		}
	}

	// Token: 0x06001196 RID: 4502 RVA: 0x00089910 File Offset: 0x00087B10
	private void SetAllAbilityAnimationsWithOptions(bool saveAndRestoreAnimator = true)
	{
		if (this._playerAbilityComponent == null)
		{
			return;
		}
		if (GameStateManager.Instance.State == eGameState.Overworld)
		{
			return;
		}
		AnimatorStateInfo[] stateInfo = null;
		if (saveAndRestoreAnimator)
		{
			this.SerializeAnimatorProperties();
			stateInfo = base.GetAnimatorStateInfo();
		}
		if (this._playerAbilityComponent.AbilitiesArray == null)
		{
			this._playerAbilityComponent.LoadAndCreateAbilities();
		}
		this.SetAbilityAnimations(eSlotNumber.AOE, this._playerAbilityComponent.GetAbilityInSlot(eSlotNumber.AOE));
		this.SetAbilityAnimations(eSlotNumber.Charge, this._playerAbilityComponent.GetAbilityInSlot(eSlotNumber.Charge));
		this.SetAbilityAnimations(eSlotNumber.Mobility, this._playerAbilityComponent.GetAbilityInSlot(eSlotNumber.Mobility));
		this.SetAbilityAnimations(eSlotNumber.Ultimate, this._playerAbilityComponent.GetAbilityInSlot(eSlotNumber.Ultimate));
		if (saveAndRestoreAnimator)
		{
			base.InitializeAndRestoreAnimator(this._playerAnimator, stateInfo, null);
		}
	}

	// Token: 0x06001197 RID: 4503 RVA: 0x000899D0 File Offset: 0x00087BD0
	private void SetAbilityAnimations(eSlotNumber slot, Ability ability)
	{
		if (ability == null)
		{
			return;
		}
		AbilityModel model = ability.Model;
		string text = null;
		this._loadedAbilityAnimations.TryGetValue(slot, out text);
		if (text != null && text.Equals(ability.Model.GetName()))
		{
			return;
		}
		this._loadedAbilityAnimations[slot] = ability.Model.GetName();
		Equipment equipment = this._equipmentSwapSystem.GetEquipment(Equipment.eSlot.Weapon);
		EquipmentModel equipmentModel;
		if (equipment == null)
		{
			equipmentModel = GlobalItemData.Instance.defaultBarbarianWeapon.itemArt;
		}
		else
		{
			equipmentModel = equipment.EquipmentModel;
		}
		AnimationSwapUtils.SetAbilityAnimations(this._playerAnimator, this._playerOverrideController, model, this._playerGender, equipmentModel.weaponVariety);
	}

	// Token: 0x06001198 RID: 4504 RVA: 0x00089A88 File Offset: 0x00087C88
	private IEnumerator PlayWeaponSwap(AnimationController animController)
	{
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		CharacterComponent charTarget = animController.GetComponent<CharacterComponent>();
		if (null != charTarget)
		{
			charTarget.State = eCharacterState.SpecialAnimation;
			animController.SetFloat(eCharacterAnimationParameter.SpecialAnimationVariety, 8f);
			animController.SetBool(eCharacterAnimationParameter.IsSpecialAnimationLooping, false);
		}
		base.Initialized = true;
		yield return null;
		yield break;
	}

	// Token: 0x06001199 RID: 4505 RVA: 0x00089AB4 File Offset: 0x00087CB4
	protected override void ChangeWeaponType(eWeaponVariety newType)
	{
		base.ChangeWeaponType(newType);
		AnimationController animationController = GameUtils.FindFirstComponentUpwards<AnimationController>(base.transform);
		if (animationController != null && GameStateManager.Instance.State != eGameState.Overworld)
		{
			base.StartCoroutine(this.PlayWeaponSwap(animationController));
		}
	}

	// Token: 0x0600119A RID: 4506 RVA: 0x00089B00 File Offset: 0x00087D00
	protected override void StartMonitoringAnimation()
	{
		AnimationController animationController = GameUtils.FindFirstComponentUpwards<AnimationController>(base.transform);
		if (animationController != null && GameStateManager.Instance.State != eGameState.Overworld)
		{
			animationController.OnWeaponSpecialOnEvent += this.WeaponSpecialOn;
			animationController.OnWeaponSpecialOffEvent += this.WeaponSpecialOff;
		}
	}

	// Token: 0x0600119B RID: 4507 RVA: 0x00089B5C File Offset: 0x00087D5C
	protected override void StopMonitoringAnimation()
	{
		AnimationController animationController = GameUtils.FindFirstComponentUpwards<AnimationController>(base.transform);
		if (animationController != null && GameStateManager.Instance.State != eGameState.Overworld)
		{
			animationController.OnWeaponSpecialOnEvent -= this.WeaponSpecialOn;
			animationController.OnWeaponSpecialOffEvent -= this.WeaponSpecialOff;
		}
	}

	// Token: 0x0600119C RID: 4508 RVA: 0x00089BB8 File Offset: 0x00087DB8
	private void WeaponSpecialOn(AnimationController animController)
	{
		WeaponController componentInChildren = animController.GetComponentInChildren<WeaponController>();
		if (null != componentInChildren && componentInChildren.IsReady())
		{
			componentInChildren.WeaponSpecialOn(false);
		}
	}

	// Token: 0x0600119D RID: 4509 RVA: 0x00089BEC File Offset: 0x00087DEC
	private void WeaponSpecialOff(AnimationController animController)
	{
		WeaponController componentInChildren = animController.GetComponentInChildren<WeaponController>();
		if (null != componentInChildren && componentInChildren.IsReady())
		{
			componentInChildren.WeaponSpecialOff(false);
		}
	}

	// Token: 0x04000DD2 RID: 3538
	private static readonly Dictionary<eWeaponVariety, string[]> _overrideControllerPaths = new Dictionary<eWeaponVariety, string[]>
	{
		{
			eWeaponVariety.Melee,
			new string[]
			{
				"Bundles/CharacterCore/OverrideControllers/Player_M_1H_Melee_Controller",
				"Bundles/CharacterCore/OverrideControllers/Player_F_1H_Melee_Controller"
			}
		},
		{
			eWeaponVariety.Pistol,
			new string[]
			{
				"Bundles/CharacterCore/OverrideControllers/Player_M_1H_Ranged_Controller",
				"Bundles/CharacterCore/OverrideControllers/Player_F_1H_Ranged_Controller"
			}
		},
		{
			eWeaponVariety.Rifle,
			new string[]
			{
				"Bundles/CharacterCore/OverrideControllers/Player_M_2H_Ranged_Controller",
				"Bundles/CharacterCore/OverrideControllers/Player_F_2H_Ranged_Controller"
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

	// Token: 0x04000DD3 RID: 3539
	private static readonly string[] _noWeaponHolsterControllerPaths = new string[]
	{
		"Bundles/CharacterCore/OverrideControllers/Player_M_NoHolster",
		"Bundles/CharacterCore/OverrideControllers/Player_F_NoHolster"
	};

	// Token: 0x04000DD4 RID: 3540
	protected AbilityComponent _playerAbilityComponent;

	// Token: 0x04000DD5 RID: 3541
	private Dictionary<AnimationClip, AnimationClip> _weaponHolsteringOverrides;

	// Token: 0x04000DD6 RID: 3542
	private Dictionary<eSlotNumber, string> _loadedAbilityAnimations = new Dictionary<eSlotNumber, string>();
}
