using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000880 RID: 2176
	[Tooltip("Set the value of a Quaternion Variable in another FSM.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class SetFsmQuaternion : FsmStateAction
	{
		// Token: 0x060038B2 RID: 14514 RVA: 0x000EF5D0 File Offset: 0x000ED7D0
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.variableName = string.Empty;
			this.setValue = null;
			this.everyFrame = false;
		}

		// Token: 0x060038B3 RID: 14515 RVA: 0x000EF608 File Offset: 0x000ED808
		public override void OnEnter()
		{
			this.DoSetFsmQuaternion();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060038B4 RID: 14516 RVA: 0x000EF624 File Offset: 0x000ED824
		private void DoSetFsmQuaternion()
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
			FsmQuaternion fsmQuaternion = this.fsm.FsmVariables.GetFsmQuaternion(this.variableName.Value);
			if (fsmQuaternion != null)
			{
				fsmQuaternion.Value = this.setValue.Value;
			}
			else
			{
				this.LogWarning("Could not find variable: " + this.variableName.Value);
			}
		}

		// Token: 0x060038B5 RID: 14517 RVA: 0x000EF70C File Offset: 0x000ED90C
		public override void OnUpdate()
		{
			this.DoSetFsmQuaternion();
		}

		// Token: 0x04002740 RID: 10048
		[Tooltip("The GameObject that owns the FSM.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002741 RID: 10049
		[Tooltip("Optional name of FSM on Game Object")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x04002742 RID: 10050
		[Tooltip("The name of the FSM variable.")]
		[UIHint(UIHint.FsmQuaternion)]
		[RequiredField]
		public FsmString variableName;

		// Token: 0x04002743 RID: 10051
		[Tooltip("Set the value of the variable.")]
		[RequiredField]
		public FsmQuaternion setValue;

		// Token: 0x04002744 RID: 10052
		[Tooltip("Repeat every frame. Useful if the value is changing.")]
		public bool everyFrame;

		// Token: 0x04002745 RID: 10053
		private GameObject goLastFrame;

		// Token: 0x04002746 RID: 10054
		private PlayMakerFSM fsm;
	}
}
