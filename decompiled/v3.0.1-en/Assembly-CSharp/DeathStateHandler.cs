using System;
using UnityEngine;

// Token: 0x0200024D RID: 589
[CharacterStateHandler(eCharacterState.Death)]
public class DeathStateHandler : CharacterStateHandler
{
	// Token: 0x06001389 RID: 5001 RVA: 0x00092084 File Offset: 0x00090284
	protected override void Reset()
	{
		base.Reset();
	}

	// Token: 0x0600138A RID: 5002 RVA: 0x0009208C File Offset: 0x0009028C
	public override void Begin(eCharacterState previousState)
	{
		float time = Time.time;
		if (time - DeathStateHandler._lastDeathTime > DeathStateHandler._animationOffsetResetTime)
		{
			DeathStateHandler._animationOffsetIndex = -1;
		}
		DeathStateHandler._lastDeathTime = time;
		DeathStateHandler._animationOffsetIndex++;
		this._pendingAnimationDelay = CharacterStateHandler.randomAnimationOffsets[DeathStateHandler._animationOffsetIndex % CharacterStateHandler.randomAnimationOffsets.Length];
		this._pendingAnimationState = eCharacterStateCommand.Death;
		base.Begin(previousState);
	}

	// Token: 0x0600138B RID: 5003 RVA: 0x000920F0 File Offset: 0x000902F0
	public override void Update()
	{
		base.Update();
		if (null != base.AnimController && base.AnimController.IsInTransition() && base.AnimController.IsCharacterStateNext(new eCharacterAnimationState[]
		{
			eCharacterAnimationState.Death
		}))
		{
			base.AnimController.SetBool(eCharacterAnimationParameter.DeathAnimStarted, true);
		}
	}

	// Token: 0x0600138C RID: 5004 RVA: 0x0009214C File Offset: 0x0009034C
	public override void End(eCharacterState newState)
	{
		base.AnimController.SetBool(eCharacterAnimationParameter.DeathAnimStarted, false);
	}

	// Token: 0x04001059 RID: 4185
	private static int _animationOffsetIndex = -1;

	// Token: 0x0400105A RID: 4186
	private static float _lastDeathTime;

	// Token: 0x0400105B RID: 4187
	private static readonly float _animationOffsetResetTime = 1f;
}
