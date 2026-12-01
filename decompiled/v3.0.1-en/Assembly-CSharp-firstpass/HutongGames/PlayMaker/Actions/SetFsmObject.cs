using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200087F RID: 2175
	[Tooltip("Set the value of an Object Variable in another FSM.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class SetFsmObject : FsmStateAction
	{
		// Token: 0x060038AD RID: 14509 RVA: 0x000EF484 File Offset: 0x000ED684
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.variableName = string.Empty;
			this.setValue = null;
			this.everyFrame = false;
		}

		// Token: 0x060038AE RID: 14510 RVA: 0x000EF4BC File Offset: 0x000ED6BC
		public override void OnEnter()
		{
			this.DoSetFsmBool();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060038AF RID: 14511 RVA: 0x000EF4D8 File Offset: 0x000ED6D8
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
			FsmObject fsmObject = this.fsm.FsmVariables.GetFsmObject(this.variableName.Value);
			if (fsmObject != null)
			{
				fsmObject.Value = this.setValue.Value;
			}
			else
			{
				this.LogWarning("Could not find variable: " + this.variableName.Value);
			}
		}

		// Token: 0x060038B0 RID: 14512 RVA: 0x000EF5C0 File Offset: 0x000ED7C0
		public override void OnUpdate()
		{
			this.DoSetFsmBool();
		}

		// Token: 0x04002739 RID: 10041
		[RequiredField]
		[Tooltip("The GameObject that owns the FSM.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400273A RID: 10042
		[Tooltip("Optional name of FSM on Game Object")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x0400273B RID: 10043
		[RequiredField]
		[Tooltip("The name of the FSM variable.")]
		[UIHint(UIHint.FsmObject)]
		public FsmString variableName;

		// Token: 0x0400273C RID: 10044
		[Tooltip("Set the value of the variable.")]
		public FsmObject setValue;

		// Token: 0x0400273D RID: 10045
		[Tooltip("Repeat every frame. Useful if the value is changing.")]
		public bool everyFrame;

		// Token: 0x0400273E RID: 10046
		private GameObject goLastFrame;

		// Token: 0x0400273F RID: 10047
		private PlayMakerFSM fsm;
	}
}
