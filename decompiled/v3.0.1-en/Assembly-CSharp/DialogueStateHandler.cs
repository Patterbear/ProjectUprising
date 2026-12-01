using System;
using UnityEngine;

// Token: 0x0200024E RID: 590
[CharacterStateHandler(eCharacterState.Dialogue)]
public class DialogueStateHandler : CharacterStateHandler
{
	// Token: 0x0600138E RID: 5006 RVA: 0x00092164 File Offset: 0x00090364
	public override void Begin(eCharacterState previousState)
	{
		base.Begin(previousState);
		if (base.IsPlayer)
		{
			if (DialogueStateHandler._immuneEffectModel == null)
			{
				DialogueStateHandler._immuneEffectModel = ScriptableObject.CreateInstance<EffectConditionModel>();
				DialogueStateHandler._immuneEffectModel.durationFormula = new LinkedEffectValueModel("-1");
				DialogueStateHandler._immuneEffectModel.condition = ConditionComponent.eCondition.Immune;
			}
			EffectContext effectContext = EffectContext.Create();
			effectContext.Initialize(base.Character.gameObject, base.Character.gameObject, null);
			this._immuneEffect = DialogueStateHandler._immuneEffectModel.CreateAndCast(base.Character.gameObject, base.Character.gameObject, effectContext);
		}
		this.ClearParams();
		base.SetDesiredAnimationState(eCharacterStateCommand.Dialogue);
	}

	// Token: 0x0600138F RID: 5007 RVA: 0x00092214 File Offset: 0x00090414
	public void SetAnimationState(eDialogueAnimationSubState animSubState, bool isLooping, bool isFastStart, bool isCommExit, bool doEnterTransition, bool doExitTransition, bool isSequince, bool newState)
	{
		this.SetAnimationStateNormal(animSubState, isLooping, isFastStart, isCommExit, doEnterTransition, doExitTransition, isSequince, newState);
	}

	// Token: 0x06001390 RID: 5008 RVA: 0x00092234 File Offset: 0x00090434
	public void SetAnimationStateNormal(eDialogueAnimationSubState animSubState, bool isLooping, bool isFastStart, bool isCommExit, bool doEnterTransition, bool doExitTransition, bool isSequince, bool newState)
	{
		base.AnimController.SetInteger(eCharacterAnimationParameter.DialogueAnimationSubState, (int)animSubState);
		base.AnimController.SetBool(eCharacterAnimationParameter.IsDialogueAnimationLooping, isLooping);
		base.AnimController.SetBool(eCharacterAnimationParameter.IsDialogueAnimationFastStart, isFastStart);
		base.AnimController.SetBool(eCharacterAnimationParameter.IsDialogueAnimationCommExit, isCommExit);
		base.AnimController.SetBool(eCharacterAnimationParameter.TransitionIn, doEnterTransition);
		base.AnimController.SetBool(eCharacterAnimationParameter.TransitionOut, doExitTransition);
		if (animSubState == eDialogueAnimationSubState.None || !newState)
		{
			base.AnimController.SetBool(eCharacterAnimationParameter.DialogueAnimationNewState, false);
			base.AnimController.SetBool(eCharacterAnimationParameter.Sequince, true);
		}
		else
		{
			base.AnimController.SetBool(eCharacterAnimationParameter.DialogueAnimationNewState, true);
			base.AnimController.SetBool(eCharacterAnimationParameter.Sequince, false);
		}
		if (animSubState == eDialogueAnimationSubState.Special)
		{
			base.AnimController.SetFloat(eCharacterAnimationParameter.SpecialAnimationVariety, 13f);
		}
	}

	// Token: 0x06001391 RID: 5009 RVA: 0x000922FC File Offset: 0x000904FC
	public override void End(eCharacterState newState)
	{
		this.ClearParams();
		if (base.IsPlayer && this._immuneEffect != null)
		{
			this._immuneEffect.Remove();
			this._immuneEffect = null;
		}
	}

	// Token: 0x06001392 RID: 5010 RVA: 0x00092338 File Offset: 0x00090538
	private void ClearParams()
	{
		base.AnimController.ResetTrigger(eCharacterAnimationParameter.DialogueAnimationPlay);
		base.AnimController.SetInteger(eCharacterAnimationParameter.DialogueAnimationSubState, 0);
	}

	// Token: 0x0400105C RID: 4188
	private static EffectConditionModel _immuneEffectModel;

	// Token: 0x0400105D RID: 4189
	private Effect _immuneEffect;
}
