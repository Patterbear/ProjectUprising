using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006C2 RID: 1730
[ActionCategory("Fusion")]
public class FUSION_TriggerLevelSpecificPlayerAnimation : FsmStateAction
{
	// Token: 0x06003471 RID: 13425 RVA: 0x001288E8 File Offset: 0x00126AE8
	public override void OnEnter()
	{
		base.OnEnter();
		GameObject character = FUSION_SetLevelSpecificPlayerAnimation.GetCharacter(this.useLocalPlayer, base.Fsm.GetOwnerDefaultTarget(this.characterGameObject));
		if (null != character && this.CheckCachedClip(character))
		{
			this.TriggerAnim(character);
		}
		base.Finish();
	}

	// Token: 0x06003472 RID: 13426 RVA: 0x00128940 File Offset: 0x00126B40
	private bool CheckCachedClip(GameObject targetGameObject)
	{
		AnimationSwapSystem animationSwapSystem = (!(null != targetGameObject)) ? null : targetGameObject.GetComponentInChildren<AnimationSwapSystem>();
		if (null != animationSwapSystem)
		{
			PlayerController component = targetGameObject.GetComponent<PlayerController>();
			if (!(null != component))
			{
				return this.NPCAnimRef != null && animationSwapSystem.CheckCachedLevelSpecificAnimation(this.NPCAnimRef);
			}
			eGender gender = component.Gender;
			if (gender == eGender.Male)
			{
				return this.maleAnimRef != null && animationSwapSystem.CheckCachedLevelSpecificAnimation(this.maleAnimRef);
			}
			if (gender == eGender.Female)
			{
				return this.femaleAnimRef != null && animationSwapSystem.CheckCachedLevelSpecificAnimation(this.femaleAnimRef);
			}
		}
		return false;
	}

	// Token: 0x06003473 RID: 13427 RVA: 0x00128A00 File Offset: 0x00126C00
	private void TriggerAnim(GameObject targetGameObject)
	{
		CharacterComponent charTarget = (!(null != targetGameObject)) ? null : targetGameObject.GetComponent<CharacterComponent>();
		SpecialAnimationStateHandler.PlaySpecialAnimation(eSpecialAnimationVariety.LevelSpecific, charTarget, false);
	}

	// Token: 0x04003C83 RID: 15491
	[RequiredField]
	public FsmOwnerDefault characterGameObject;

	// Token: 0x04003C84 RID: 15492
	public bool useLocalPlayer = true;

	// Token: 0x04003C85 RID: 15493
	public ResourcesReference maleAnimRef = new ResourcesReference();

	// Token: 0x04003C86 RID: 15494
	public ResourcesReference femaleAnimRef = new ResourcesReference();

	// Token: 0x04003C87 RID: 15495
	public ResourcesReference NPCAnimRef = new ResourcesReference();
}
