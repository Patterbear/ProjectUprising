using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001FA RID: 506
public static class AnimationSwapUtils
{
	// Token: 0x06001182 RID: 4482 RVA: 0x00088F34 File Offset: 0x00087134
	public static void SetAutoAttackAnimations(Animator animator, AnimatorOverrideController overrideController, AutoAttackSetModel attackSet, eGender gender)
	{
		List<AutoAttackModel> attacks = attackSet.attacks;
		GenderAnimClipPair idleToAim = attackSet.idleToAim;
		GenderAnimClipPair aimToIdle = attackSet.aimToIdle;
		int num = (attackSet.setType != AutoAttackSetModel.eSetType.Random) ? 1 : 0;
		for (int i = 0; i < attacks.Count; i++)
		{
			if (i > 4)
			{
				break;
			}
			if (gender == eGender.Male)
			{
				AnimationClip maleAttackAnimationClip = attacks[i].maleAttackAnimationClip;
				if (maleAttackAnimationClip != null && overrideController[AnimationSwapUtils.autoAttackAnimationNames[i][num]] != maleAttackAnimationClip)
				{
					overrideController[AnimationSwapUtils.autoAttackAnimationNames[i][num]] = maleAttackAnimationClip;
				}
			}
			else
			{
				AnimationClip femaleAttackAnimationClip = attacks[i].femaleAttackAnimationClip;
				if (femaleAttackAnimationClip != null && overrideController[AnimationSwapUtils.autoAttackAnimationNames[i][num]] != femaleAttackAnimationClip)
				{
					overrideController[AnimationSwapUtils.autoAttackAnimationNames[i][num]] = femaleAttackAnimationClip;
				}
			}
		}
		if (idleToAim != null)
		{
			if (gender == eGender.Male)
			{
				AnimationClip maleAnimationClip = idleToAim.maleAnimationClip;
				if (maleAnimationClip != null && overrideController[AnimationSwapUtils.autoAttackIdleToAimAnimationName] != maleAnimationClip)
				{
					overrideController[AnimationSwapUtils.autoAttackIdleToAimAnimationName] = maleAnimationClip;
				}
			}
			else
			{
				AnimationClip femaleAnimationClip = idleToAim.femaleAnimationClip;
				if (femaleAnimationClip != null && overrideController[AnimationSwapUtils.autoAttackIdleToAimAnimationName] != femaleAnimationClip)
				{
					overrideController[AnimationSwapUtils.autoAttackIdleToAimAnimationName] = femaleAnimationClip;
				}
			}
		}
		if (aimToIdle != null)
		{
			if (gender == eGender.Male)
			{
				AnimationClip maleAnimationClip2 = aimToIdle.maleAnimationClip;
				if (maleAnimationClip2 != null && overrideController[AnimationSwapUtils.autoAttackAimToIdleAnimationName] != maleAnimationClip2)
				{
					overrideController[AnimationSwapUtils.autoAttackAimToIdleAnimationName] = maleAnimationClip2;
				}
			}
			else
			{
				AnimationClip femaleAnimationClip2 = aimToIdle.femaleAnimationClip;
				if (femaleAnimationClip2 != null && overrideController[AnimationSwapUtils.autoAttackAimToIdleAnimationName] != femaleAnimationClip2)
				{
					overrideController[AnimationSwapUtils.autoAttackAimToIdleAnimationName] = femaleAnimationClip2;
				}
			}
		}
	}

	// Token: 0x06001183 RID: 4483 RVA: 0x00089144 File Offset: 0x00087344
	public static void SetDeathAnimations(AnimationController controller, AnimatorOverrideController overrideController)
	{
		int num = 0;
		for (int i = 0; i < AnimationSwapUtils.deathAnimationNames.Length; i++)
		{
			if (!(overrideController[AnimationSwapUtils.deathAnimationNames[i]] != null) || !(overrideController[AnimationSwapUtils.deathAnimationNames[i]].name != AnimationSwapUtils.deathAnimationNames[i]))
			{
				break;
			}
			num = i;
		}
		float value = (float)UnityEngine.Random.Range(0, num + 1);
		controller.SetFloat(eCharacterAnimationParameter.DeathVariety, value);
	}

	// Token: 0x06001184 RID: 4484 RVA: 0x000891C8 File Offset: 0x000873C8
	public static void SetAbilityAnimations(Animator animator, AnimatorOverrideController overrideController, AbilityModel ability, eGender gender, eWeaponVariety weaponType)
	{
		if (overrideController == null)
		{
			DebugSystem.LogWarning("[AnimationSwapUtils] Attempting to set ability animations on a null override controller on gameobject " + animator.gameObject.name);
			return;
		}
		if (ability == null)
		{
			DebugSystem.LogWarning("[AnimationSwapUtils] Attemping to set an ability animation for a null ability model on gameobject: " + animator.gameObject.name);
			return;
		}
		if (!AnimationSwapUtils.abilityAnimationNames.ContainsKey(ability.slotNumber))
		{
			DebugSystem.LogWarning("[AnimationSwapUtils] Attempting to set an ability animation for an ability without a valid slot set. Ability: " + ability.GetName() + " on object: " + animator.gameObject.name);
			return;
		}
		for (int i = 0; i < 3; i++)
		{
			AnimationClip value = null;
			if (ability != null && ability.abilityAnimations != null)
			{
				AbilityModel.AnimationList animationSet = ability.abilityAnimations.GetAnimationSet(weaponType, gender);
				ability.AnimationIsComplex = ability.abilityAnimations.IsComplex(weaponType, gender);
				if (animationSet != null)
				{
					ResourcesReference resourcesReference = animationSet.anims[i];
					if (resourcesReference != null)
					{
						AnimationClip animationClip = resourcesReference.Value as AnimationClip;
						value = animationClip;
					}
				}
			}
			overrideController[AnimationSwapUtils.abilityAnimationNames[ability.slotNumber][i]] = value;
		}
	}

	// Token: 0x06001185 RID: 4485 RVA: 0x000892EC File Offset: 0x000874EC
	public static bool IsDefaultAnimationInSlot(AnimatorOverrideController overrideController, string clipName)
	{
		return overrideController[clipName].name.Equals(clipName);
	}

	// Token: 0x06001186 RID: 4486 RVA: 0x0008930C File Offset: 0x0008750C
	public static bool IsOneFrameAnimationInSlot(AnimatorOverrideController overrideController, string clipName)
	{
		return overrideController[clipName].name.Contains("_ONEFRAME");
	}

	// Token: 0x06001187 RID: 4487 RVA: 0x0008933C File Offset: 0x0008753C
	public static void SetCustomInteractAnimation(AnimatorOverrideController overrideController, AnimationClip clip)
	{
		AnimationSwapUtils.SetAnimation("Player_Anim_Interact_Custom", overrideController, clip);
	}

	// Token: 0x06001188 RID: 4488 RVA: 0x0008934C File Offset: 0x0008754C
	public static bool SetAnimation(string name, AnimatorOverrideController overrideController, AnimationClip clip)
	{
		if (overrideController == null)
		{
			DebugSystem.LogWarning("[AnimationSwapUtils] Attempting to set ability animations on a null override controller");
			return false;
		}
		if (overrideController[name] != clip)
		{
			overrideController[name] = clip;
		}
		return true;
	}

	// Token: 0x06001189 RID: 4489 RVA: 0x0008938C File Offset: 0x0008758C
	public static string AnimPairToString(AnimationClipPair pair)
	{
		return AnimationSwapUtils.AnimPairToString(pair.originalClip, pair.overrideClip);
	}

	// Token: 0x0600118A RID: 4490 RVA: 0x000893A0 File Offset: 0x000875A0
	public static string AnimPairToString(AnimationClip a, AnimationClip b)
	{
		return string.Format("[AnimationClipPair originalClip:{0}, overrideClip:{1}]", (!(a != null)) ? "null" : a.name, (!(b != null)) ? "null" : b.name);
	}

	// Token: 0x04000DC7 RID: 3527
	public const string SpecialAnimationLevelSpecificSlotName = "Player_Anim_Level_Specific";

	// Token: 0x04000DC8 RID: 3528
	public const string DialogSetAnimationSlotName = "Player_Anim_Dialog_SetAnimation";

	// Token: 0x04000DC9 RID: 3529
	public const string DialogSetAnimationSlotNameB = "Player_Anim_Dialog_SetAnimationB";

	// Token: 0x04000DCA RID: 3530
	public const string DialogSetAnimationSlotNameC = "Player_Anim_Dialog_SetAnimationC";

	// Token: 0x04000DCB RID: 3531
	public const string IdleRelaxedAnimationSlotName = "Player_Anim_Idle_Relaxed";

	// Token: 0x04000DCC RID: 3532
	private const string customInteractAnimationName = "Player_Anim_Interact_Custom";

	// Token: 0x04000DCD RID: 3533
	private static Dictionary<eSlotNumber, string[]> abilityAnimationNames = new Dictionary<eSlotNumber, string[]>
	{
		{
			eSlotNumber.AOE,
			new string[]
			{
				"Player_Anim_AOE_Cast_Start",
				"Player_Anim_AOE_Cast_Loop",
				"Player_Anim_AOE_Cast_End"
			}
		},
		{
			eSlotNumber.Charge,
			new string[]
			{
				"Player_Anim_Charge_Cast_Start",
				"Player_Anim_Charge_Cast_Loop",
				"Player_Anim_Charge_Cast_End"
			}
		},
		{
			eSlotNumber.Mobility,
			new string[]
			{
				"Player_Anim_Mobility_Cast_Start",
				"Player_Anim_Mobility_Cast_Loop",
				"Player_Anim_Mobility_Cast_End"
			}
		},
		{
			eSlotNumber.Ultimate,
			new string[]
			{
				"Player_Anim_Ultimate_Cast_Start",
				"Player_Anim_Ultimate_Cast_Loop",
				"Player_Anim_Ultimate_Cast_End"
			}
		}
	};

	// Token: 0x04000DCE RID: 3534
	private static string[][] autoAttackAnimationNames = new string[][]
	{
		new string[]
		{
			"Player_Anim_Mobility_Random_Attack_01",
			"Player_Anim_Mobility_Attack_01"
		},
		new string[]
		{
			"Player_Anim_Mobility_Random_Attack_02",
			"Player_Anim_Mobility_Attack_02"
		},
		new string[]
		{
			"Player_Anim_Mobility_Random_Attack_03",
			"Player_Anim_Mobility_Attack_03"
		},
		new string[]
		{
			"Player_Anim_Mobility_Random_Attack_04",
			"Player_Anim_Mobility_Attack_04"
		},
		new string[]
		{
			"Player_Anim_Mobility_Random_Attack_05",
			"Player_Anim_Mobility_Attack_05"
		}
	};

	// Token: 0x04000DCF RID: 3535
	private static string autoAttackIdleToAimAnimationName = "Player_Anim_Idle_To_Aim";

	// Token: 0x04000DD0 RID: 3536
	private static string autoAttackAimToIdleAnimationName = "Player_Anim_Aim_To_Idle";

	// Token: 0x04000DD1 RID: 3537
	private static string[] deathAnimationNames = new string[]
	{
		"Player_Anim_Death_01",
		"Player_Anim_Death_02",
		"Player_Anim_Death_03"
	};
}
