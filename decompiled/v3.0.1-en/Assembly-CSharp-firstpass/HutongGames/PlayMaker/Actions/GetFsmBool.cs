using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007A8 RID: 1960
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Get the value of a Bool Variable from another FSM.")]
	public class GetFsmBool : FsmStateAction
	{
		// Token: 0x06003519 RID: 13593 RVA: 0x000E3B8C File Offset: 0x000E1D8C
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.storeValue = null;
		}

		// Token: 0x0600351A RID: 13594 RVA: 0x000E3BAC File Offset: 0x000E1DAC
		public override void OnEnter()
		{
			this.DoGetFsmBool();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600351B RID: 13595 RVA: 0x000E3BC8 File Offset: 0x000E1DC8
		public override void OnUpdate()
		{
			this.DoGetFsmBool();
		}

		// Token: 0x0600351C RID: 13596 RVA: 0x000E3BD0 File Offset: 0x000E1DD0
		private void DoGetFsmBool()
		{
			if (this.storeValue == null)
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
				return;
			}
			FsmBool fsmBool = this.fsm.FsmVariables.GetFsmBool(this.variableName.Value);
			if (fsmBool == null)
			{
				return;
			}
			this.storeValue.Value = fsmBool.Value;
		}

		// Token: 0x04002373 RID: 9075
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002374 RID: 9076
		[Tooltip("Optional name of FSM on Game Object")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x04002375 RID: 9077
		[RequiredField]
		[UIHint(UIHint.FsmBool)]
		public FsmString variableName;

		// Token: 0x04002376 RID: 9078
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmBool storeValue;

		// Token: 0x04002377 RID: 9079
		public bool everyFrame;

		// Token: 0x04002378 RID: 9080
		private GameObject goLastFrame;

		// Token: 0x04002379 RID: 9081
		private PlayMakerFSM fsm;
	}
}
