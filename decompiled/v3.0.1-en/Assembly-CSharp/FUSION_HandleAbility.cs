using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000651 RID: 1617
[ActionCategory("Fusion AI")]
public class FUSION_HandleAbility : FUSION_AIAction
{
	// Token: 0x0600333F RID: 13119 RVA: 0x00123D08 File Offset: 0x00121F08
	public override void OnEnter()
	{
		base.OnEnter();
		if (this._controller != null && this._controller is EnemyController && ((EnemyController)this._controller).SelectedAbility != null)
		{
			this._ability = ((EnemyController)this._controller).SelectedAbility;
			this._animationController = this._controller.GetComponent<AnimationController>();
			AbilityHandlerContext currentContext = this.GetCurrentContext();
			if (this._targetHandler == null && this.targetHandlerType != eAbilityTargetHandlers.None)
			{
				this._targetHandler = (AbilityTargetHandler)this.targetHandlerType.GetAssociatedType().GetConstructor(new Type[]
				{
					typeof(AbilityHandlerContext)
				}).Invoke(new object[]
				{
					currentContext
				});
			}
			this.FireAbility(currentContext, this._ability);
			if (!this.waitForAbilityEnd.Value)
			{
				this.CustomFinish();
			}
			return;
		}
		this.CustomFinish();
	}

	// Token: 0x06003340 RID: 13120 RVA: 0x00123E08 File Offset: 0x00122008
	public override void OnUpdate()
	{
		base.OnUpdate();
		if (this.waitForAbilityEnd.Value && (this._ability.State == Ability.eState.Inactive || this._ability.State == Ability.eState.OnCooldown || this._ability.State == Ability.eState.ReadyToCast) && this._animationController.IsInCharacterState(new eCharacterAnimationState[1]))
		{
			this.CustomFinish();
		}
	}

	// Token: 0x06003341 RID: 13121 RVA: 0x00123E7C File Offset: 0x0012207C
	public override void OnExit()
	{
		base.OnExit();
		((EnemyController)this._controller).SelectedAbility = null;
	}

	// Token: 0x06003342 RID: 13122 RVA: 0x00123E98 File Offset: 0x00122098
	private void FireAbility(AbilityHandlerContext context, Ability ability)
	{
		GameObject gameObject = this._aiTarget.Value;
		Vector3 value = (!(gameObject != null)) ? base.Owner.transform.position : gameObject.transform.position;
		if (this._targetHandler != null)
		{
			gameObject = this._targetHandler.GetTargetGameObject();
			value = ((!(gameObject != null)) ? this._targetHandler.GetTargetPosition() : gameObject.transform.position);
		}
		this._controller.CastAbility(ability.Index, gameObject, new Vector3?(value));
		if (this._targetHandler != null)
		{
			this._targetHandler.OnAbilityFired();
		}
	}

	// Token: 0x06003343 RID: 13123 RVA: 0x00123F4C File Offset: 0x0012214C
	private void CustomFinish()
	{
		if (this._aiTarget.Value != null)
		{
			base.Fsm.Event(this.validTarget);
		}
		else
		{
			base.Fsm.Event(this.invalidTarget);
		}
		base.Finish();
	}

	// Token: 0x06003344 RID: 13124 RVA: 0x00123F9C File Offset: 0x0012219C
	private AbilityHandlerContext GetCurrentContext()
	{
		return new AbilityHandlerContext
		{
			controller = this._controller,
			target = this._aiTarget.Value,
			action = this
		};
	}

	// Token: 0x04003B3A RID: 15162
	public FsmBool waitForAbilityEnd;

	// Token: 0x04003B3B RID: 15163
	public FsmEvent validTarget;

	// Token: 0x04003B3C RID: 15164
	public FsmEvent invalidTarget;

	// Token: 0x04003B3D RID: 15165
	public eAbilityTargetHandlers targetHandlerType;

	// Token: 0x04003B3E RID: 15166
	private AbilityTargetHandler _targetHandler;

	// Token: 0x04003B3F RID: 15167
	private Ability _ability;

	// Token: 0x04003B40 RID: 15168
	private AnimationController _animationController;
}
