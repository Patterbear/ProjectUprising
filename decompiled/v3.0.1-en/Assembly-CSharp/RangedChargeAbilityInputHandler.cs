using System;
using UnityEngine;

// Token: 0x0200026C RID: 620
[InputHandler(typeof(RangedChargeAbilityInputHandler), AbilityModel.eInputMode.RangedCharged, DoesHandleTargetValidation = true, DoesIgnoreHitEvent = true, DoesStartOnButtonPress = true)]
public class RangedChargeAbilityInputHandler : ChargeAbilityInputHandler
{
	// Token: 0x06001426 RID: 5158 RVA: 0x000950E0 File Offset: 0x000932E0
	public RangedChargeAbilityInputHandler(Ability ability) : base(ability)
	{
	}

	// Token: 0x06001427 RID: 5159 RVA: 0x000950EC File Offset: 0x000932EC
	protected override void ReverseDirectionAndUpdate(Vector3 location, Vector3 direction)
	{
		Vector3 vector = direction * -1f;
		vector.y = 0f;
		this._ability.UpdateAimDirection(vector);
		this._trackSelectedTarget = false;
		GameObject gameObject = this._playerController.FindTargetInDirection(vector, this._ability.Model.range, ref this._lastTarget, 30f);
		if (gameObject == null)
		{
			this.UpdateTargetLocation(this._muzzle.position + vector * this._ability.Model.range, vector);
		}
		else
		{
			this.UpdateTargetLocationWithEnemy(gameObject);
		}
	}

	// Token: 0x06001428 RID: 5160 RVA: 0x00095194 File Offset: 0x00093394
	protected override void UpdateTargetLocationWithEnemy(GameObject enemyTarget)
	{
		Vector3 vector = enemyTarget.transform.position;
		vector += base.GetAimHeight();
		Vector3 direction = Vector3.Normalize(enemyTarget.transform.position - this._playerController.transform.position);
		this.UpdateTargetLocation(vector, direction);
	}

	// Token: 0x06001429 RID: 5161 RVA: 0x000951E8 File Offset: 0x000933E8
	protected override void ApplyHitEffects()
	{
		this._playerController.ApplyAbility(this._ability.Index, null, new Vector3?(this._location));
		this._playerController.EndAbility(this._ability.Index);
	}

	// Token: 0x040010D6 RID: 4310
	protected const float MIN_DIST_FROM_PLAYER = 1f;

	// Token: 0x040010D7 RID: 4311
	protected GameObject _lastTarget;
}
