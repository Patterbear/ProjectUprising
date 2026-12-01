using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000879 RID: 2169
	[Tooltip("Set the value of a Bool Variable in another FSM.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class SetFsmBool : FsmStateAction
	{
		// Token: 0x0600388F RID: 14479 RVA: 0x000EED40 File Offset: 0x000ECF40
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.setValue = null;
		}

		// Token: 0x06003890 RID: 14480 RVA: 0x000EED60 File Offset: 0x000ECF60
		public override void OnEnter()
		{
			this.DoSetFsmBool();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003891 RID: 14481 RVA: 0x000EED7C File Offset: 0x000ECF7C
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
			FsmBool fsmBool = this.fsm.FsmVariables.FindFsmBool(this.variableName.Value);
			if (fsmBool != null)
			{
				fsmBool.Value = this.setValue.Value;
			}
			else
			{
				this.LogWarning("Could not find variable: " + this.variableName.Value);
			}
		}

		// Token: 0x06003892 RID: 14482 RVA: 0x000EEE64 File Offset: 0x000ED064
		public override void OnUpdate()
		{
			this.DoSetFsmBool();
		}

		// Token: 0x0400270F RID: 9999
		[Tooltip("The GameObject that owns the FSM.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002710 RID: 10000
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x04002711 RID: 10001
		[Tooltip("The name of the FSM variable.")]
		[UIHint(UIHint.FsmBool)]
		[RequiredField]
		public FsmString variableName;

		// Token: 0x04002712 RID: 10002
		[RequiredField]
		[Tooltip("Set the value of the variable.")]
		public FsmBool setValue;

		// Token: 0x04002713 RID: 10003
		[Tooltip("Repeat every frame. Useful if the value is changing.")]
		public bool everyFrame;

		// Token: 0x04002714 RID: 10004
		private GameObject goLastFrame;

		// Token: 0x04002715 RID: 10005
		private PlayMakerFSM fsm;
	}
}
