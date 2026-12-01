using System;
using UnityEngine;

// Token: 0x0200024F RID: 591
[InputHandler(typeof(DirectionalChanneledAbilityInputHandler), AbilityModel.eInputMode.DirectionalChanneled, DoesHandleTargetValidation = true, DoesIgnoreHitEvent = true, DoesStartOnButtonPress = true)]
public class DirectionalChanneledAbilityInputHandler : ChanneledAbilityInputHandler
{
	// Token: 0x06001393 RID: 5011 RVA: 0x00092360 File Offset: 0x00090560
	public DirectionalChanneledAbilityInputHandler(Ability ability) : base(ability)
	{
	}

	// Token: 0x06001394 RID: 5012 RVA: 0x0009236C File Offset: 0x0009056C
	protected override void UpdateTargetLocation(Vector3 targetLocation, Vector3 direction)
	{
		Vector3 position = this._playerController.transform.position;
		base.UpdateTargetLocation(new Vector3(position.x, this._muzzle.position.y, position.z) + direction * this._ability.Model.range, direction);
	}

	// Token: 0x06001395 RID: 5013 RVA: 0x000923D4 File Offset: 0x000905D4
	protected override void ReverseDirectionAndUpdate(Vector3 targetLocation, Vector3 direction)
	{
		Vector3 position = this._playerController.transform.position;
		(position - targetLocation + position).y = targetLocation.y;
		Vector3 vector = direction * -1f;
		vector.y = 0f;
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
}
