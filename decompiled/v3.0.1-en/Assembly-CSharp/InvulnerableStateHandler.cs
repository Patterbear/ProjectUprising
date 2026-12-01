using System;
using UnityEngine;

// Token: 0x02000257 RID: 599
public abstract class InvulnerableStateHandler : CharacterStateHandler
{
	// Token: 0x060013C0 RID: 5056 RVA: 0x00092D2C File Offset: 0x00090F2C
	protected override void Reset()
	{
		base.Reset();
		this._locomotionComponent = null;
		this._immuneEffect = null;
		this._stateCommand = eCharacterStateCommand.Idle;
	}

	// Token: 0x060013C1 RID: 5057 RVA: 0x00092D4C File Offset: 0x00090F4C
	public override void Begin(eCharacterState previousState)
	{
		base.Begin(previousState);
		base.SetDesiredAnimationState(this._stateCommand);
		this._locomotionComponent = base.Character.gameObject.GetComponent<LocomotionComponentAPP>();
		if (this._locomotionComponent != null)
		{
			this._locomotionComponent.enabled = false;
		}
		if (InvulnerableStateHandler._immuneEffectModel == null)
		{
			InvulnerableStateHandler._immuneEffectModel = ScriptableObject.CreateInstance<EffectConditionModel>();
			InvulnerableStateHandler._immuneEffectModel.durationFormula = new LinkedEffectValueModel("-1");
			InvulnerableStateHandler._immuneEffectModel.condition = ConditionComponent.eCondition.Immune;
		}
		EffectContext effectContext = EffectContext.Create();
		effectContext.Initialize(base.Character.gameObject, base.Character.gameObject, null);
		this._immuneEffect = InvulnerableStateHandler._immuneEffectModel.CreateAndCast(base.Character.gameObject, base.Character.gameObject, effectContext);
	}

	// Token: 0x060013C2 RID: 5058 RVA: 0x00092E24 File Offset: 0x00091024
	public override void End(eCharacterState newState)
	{
		if (this._immuneEffect != null)
		{
			this._immuneEffect.Remove();
			this._immuneEffect = null;
		}
		if (this._locomotionComponent != null)
		{
			this._locomotionComponent.enabled = true;
		}
	}

	// Token: 0x0400106B RID: 4203
	private static EffectConditionModel _immuneEffectModel;

	// Token: 0x0400106C RID: 4204
	private LocomotionComponentAPP _locomotionComponent;

	// Token: 0x0400106D RID: 4205
	private Effect _immuneEffect;

	// Token: 0x0400106E RID: 4206
	protected eCharacterStateCommand _stateCommand;
}
