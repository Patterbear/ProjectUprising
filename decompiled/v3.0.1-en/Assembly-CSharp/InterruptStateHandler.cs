using System;
using UnityEngine;

// Token: 0x02000256 RID: 598
[CharacterStateHandler(eCharacterState.Interrupt)]
public class InterruptStateHandler : CharacterStateHandler
{
	// Token: 0x060013BA RID: 5050 RVA: 0x00092CA0 File Offset: 0x00090EA0
	protected override void Reset()
	{
		base.Reset();
	}

	// Token: 0x060013BB RID: 5051 RVA: 0x00092CA8 File Offset: 0x00090EA8
	public override void Begin(eCharacterState previousState)
	{
		base.Begin(previousState);
		base.SetDesiredAnimationState(eCharacterStateCommand.Interrupt);
		base.AnimController.CrossFade(eCharacterAnimationState.Interrupt, 0f, 0);
	}

	// Token: 0x060013BC RID: 5052 RVA: 0x00092CD8 File Offset: 0x00090ED8
	public override void Update()
	{
		base.Update();
		if (!base.Conditions.IsInterrupted && !base.Conditions.IsStunned)
		{
			base.SetState(eCharacterState.Idle);
		}
	}

	// Token: 0x060013BD RID: 5053 RVA: 0x00092D14 File Offset: 0x00090F14
	public override void IssueMoveCommand(Vector3 position)
	{
	}

	// Token: 0x060013BE RID: 5054 RVA: 0x00092D18 File Offset: 0x00090F18
	public override void End(eCharacterState newState)
	{
		base.End(newState);
	}
}
