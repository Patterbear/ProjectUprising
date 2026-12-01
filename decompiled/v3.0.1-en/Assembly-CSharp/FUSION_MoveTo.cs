using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000690 RID: 1680
[ActionCategory("Fusion AI")]
public class FUSION_MoveTo : FsmStateAction
{
	// Token: 0x060033EA RID: 13290 RVA: 0x001265F8 File Offset: 0x001247F8
	public override void OnEnter()
	{
		this._controller = base.Fsm.GameObject.GetComponent<EnemyController>();
		Dialogue.SuspendDialogue(base.Fsm.GameObject, eCharacterState.Move);
		this._controller.MoveToPosition(new Vector3?(this.destination.Value), true, false);
	}

	// Token: 0x060033EB RID: 13291 RVA: 0x0012664C File Offset: 0x0012484C
	public override void OnUpdate()
	{
		if (this.everyFrame.Value)
		{
			this._controller.MoveToPosition(new Vector3?(this.destination.Value), true, false);
		}
		if (this._controller.CharacterComponent.State != eCharacterState.Move && this._controller.CharacterComponent.AnimController.IsInCharacterState(new eCharacterAnimationState[1]))
		{
			Dialogue.UnSuspendDialogue(base.Fsm.GameObject);
			base.Fsm.Event(this.onTargetReachedEvent);
		}
	}

	// Token: 0x060033EC RID: 13292 RVA: 0x001266E0 File Offset: 0x001248E0
	public override void OnExit()
	{
	}

	// Token: 0x04003BF1 RID: 15345
	public FsmVector3 destination;

	// Token: 0x04003BF2 RID: 15346
	public FsmEvent onTargetReachedEvent;

	// Token: 0x04003BF3 RID: 15347
	public FsmBool everyFrame;

	// Token: 0x04003BF4 RID: 15348
	private EnemyController _controller;

	// Token: 0x04003BF5 RID: 15349
	private bool wasDialogue;
}
