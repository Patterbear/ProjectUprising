using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000886 RID: 2182
	[Tooltip("Set the value of a Vector3 Variable in another FSM.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class SetFsmVector3 : FsmStateAction
	{
		// Token: 0x060038D1 RID: 14545 RVA: 0x000EFDB4 File Offset: 0x000EDFB4
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.setValue = null;
		}

		// Token: 0x060038D2 RID: 14546 RVA: 0x000EFDD4 File Offset: 0x000EDFD4
		public override void OnEnter()
		{
			this.DoSetFsmVector3();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060038D3 RID: 14547 RVA: 0x000EFDF0 File Offset: 0x000EDFF0
		private void DoSetFsmVector3()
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
			FsmVector3 fsmVector = this.fsm.FsmVariables.GetFsmVector3(this.variableName.Value);
			if (fsmVector != null)
			{
				fsmVector.Value = this.setValue.Value;
			}
			else
			{
				this.LogWarning("Could not find variable: " + this.variableName.Value);
			}
		}

		// Token: 0x060038D4 RID: 14548 RVA: 0x000EFED8 File Offset: 0x000EE0D8
		public override void OnUpdate()
		{
			this.DoSetFsmVector3();
		}

		// Token: 0x0400276C RID: 10092
		[RequiredField]
		[Tooltip("The GameObject that owns the FSM.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400276D RID: 10093
		[Tooltip("Optional name of FSM on Game Object")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x0400276E RID: 10094
		[UIHint(UIHint.FsmVector3)]
		[Tooltip("The name of the FSM variable.")]
		[RequiredField]
		public FsmString variableName;

		// Token: 0x0400276F RID: 10095
		[Tooltip("Set the value of the variable.")]
		[RequiredField]
		public FsmVector3 setValue;

		// Token: 0x04002770 RID: 10096
		[Tooltip("Repeat every frame. Useful if the value is changing.")]
		public bool everyFrame;

		// Token: 0x04002771 RID: 10097
		private GameObject goLastFrame;

		// Token: 0x04002772 RID: 10098
		private PlayMakerFSM fsm;
	}
}
