using System;

// Token: 0x02000270 RID: 624
[CharacterStateHandler(eCharacterState.SpecialAnimation)]
public class SpecialAnimationStateHandler : CharacterStateHandler
{
	// Token: 0x06001442 RID: 5186 RVA: 0x000959B8 File Offset: 0x00093BB8
	public static void PlaySpecialAnimation(eSpecialAnimationVariety animationToPlay, CharacterComponent charTarget, bool doLoop)
	{
		if (null == charTarget)
		{
			return;
		}
		if (charTarget.State == eCharacterState.Casting)
		{
			charTarget.InterruptCasting();
		}
		if (charTarget.State != eCharacterState.SpecialAnimation)
		{
			charTarget.State = eCharacterState.SpecialAnimation;
		}
		SpecialAnimationStateHandler specialAnimationStateHandler = charTarget.CurrentHandler as SpecialAnimationStateHandler;
		if (specialAnimationStateHandler != null)
		{
			specialAnimationStateHandler.SetVariety(animationToPlay, doLoop);
		}
	}

	// Token: 0x06001443 RID: 5187 RVA: 0x00095A14 File Offset: 0x00093C14
	protected override void Reset()
	{
		base.Reset();
	}

	// Token: 0x06001444 RID: 5188 RVA: 0x00095A1C File Offset: 0x00093C1C
	public override void Begin(eCharacterState previousState)
	{
		base.Begin(previousState);
		base.SetDesiredAnimationState(eCharacterStateCommand.SpecialAnimation);
	}

	// Token: 0x06001445 RID: 5189 RVA: 0x00095A30 File Offset: 0x00093C30
	public void SetVariety(eSpecialAnimationVariety anim, bool doLoop)
	{
		base.AnimController.SetFloat(eCharacterAnimationParameter.SpecialAnimationVariety, (float)anim);
		base.AnimController.SetBool(eCharacterAnimationParameter.IsSpecialAnimationLooping, doLoop);
	}

	// Token: 0x06001446 RID: 5190 RVA: 0x00095A5C File Offset: 0x00093C5C
	public override void Update()
	{
		base.Update();
		if (base.AnimController.IsInTransition() && base.AnimController.IsCharacterStateNext(new eCharacterAnimationState[1]))
		{
			base.SetState(eCharacterState.Idle);
		}
	}

	// Token: 0x06001447 RID: 5191 RVA: 0x00095A9C File Offset: 0x00093C9C
	public override void End(eCharacterState newState)
	{
	}
}
