using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000881 RID: 2177
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Set the value of a Rect Variable in another FSM.")]
	public class SetFsmRect : FsmStateAction
	{
		// Token: 0x060038B7 RID: 14519 RVA: 0x000EF71C File Offset: 0x000ED91C
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.variableName = string.Empty;
			this.setValue = null;
			this.everyFrame = false;
		}

		// Token: 0x060038B8 RID: 14520 RVA: 0x000EF754 File Offset: 0x000ED954
		public override void OnEnter()
		{
			this.DoSetFsmBool();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060038B9 RID: 14521 RVA: 0x000EF770 File Offset: 0x000ED970
		private void DoSetFsmBool()
		{
			if (this.setValue == null)
			{
				return;
			}
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (ownerDefaultTarget != this.goLastFrame)
			{
				this.goLastFrame = ownerDefaultTarget;
				this.fsm = ActionHelpers.GetGameObjectFsm(ownerDefaultTarget, this.fsmName.Value);
			}
			if (this.fsm == null)
			{
				this.LogWarning("Could not find FSM: " + this.fsmName.Value);
				return;
			}
			FsmRect fsmRect = this.fsm.FsmVariables.GetFsmRect(this.variableName.Value);
			if (fsmRect != null)
			{
				fsmRect.Value = this.setValue.Value;
			}
			else
			{
				this.LogWarning("Could not find variable: " + this.variableName.Value);
			}
		}

		// Token: 0x060038BA RID: 14522 RVA: 0x000EF858 File Offset: 0x000EDA58
		public override void OnUpdate()
		{
			this.DoSetFsmBool();
		}

		// Token: 0x04002747 RID: 10055
		[Tooltip("The GameObject that owns the FSM.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002748 RID: 10056
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x04002749 RID: 10057
		[Tooltip("The name of the FSM variable.")]
		[UIHint(UIHint.FsmRect)]
		[RequiredField]
		public FsmString variableName;

		// Token: 0x0400274A RID: 10058
		[Tooltip("Set the value of the variable.")]
		[RequiredField]
		public FsmRect setValue;

		// Token: 0x0400274B RID: 10059
		[Tooltip("Repeat every frame. Useful if the value is changing.")]
		public bool everyFrame;

		// Token: 0x0400274C RID: 10060
		private GameObject goLastFrame;

		// Token: 0x0400274D RID: 10061
		private PlayMakerFSM fsm;
	}
}
