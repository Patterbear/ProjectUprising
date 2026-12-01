using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007AF RID: 1967
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Get the value of a Quaternion Variable from another FSM.")]
	public class GetFsmQuaternion : FsmStateAction
	{
		// Token: 0x0600353C RID: 13628 RVA: 0x000E429C File Offset: 0x000E249C
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.variableName = string.Empty;
			this.storeValue = null;
			this.everyFrame = false;
		}

		// Token: 0x0600353D RID: 13629 RVA: 0x000E42D4 File Offset: 0x000E24D4
		public override void OnEnter()
		{
			this.DoGetFsmVariable();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600353E RID: 13630 RVA: 0x000E42F0 File Offset: 0x000E24F0
		public override void OnUpdate()
		{
			this.DoGetFsmVariable();
		}

		// Token: 0x0600353F RID: 13631 RVA: 0x000E42F8 File Offset: 0x000E24F8
		private void DoGetFsmVariable()
		{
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
			if (this.fsm == null || this.storeValue == null)
			{
				return;
			}
			FsmQuaternion fsmQuaternion = this.fsm.FsmVariables.GetFsmQuaternion(this.variableName.Value);
			if (fsmQuaternion != null)
			{
				this.storeValue.Value = fsmQuaternion.Value;
			}
		}

		// Token: 0x040023A4 RID: 9124
		[Tooltip("The GameObject that owns the FSM.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040023A5 RID: 9125
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x040023A6 RID: 9126
		[RequiredField]
		[UIHint(UIHint.FsmQuaternion)]
		public FsmString variableName;

		// Token: 0x040023A7 RID: 9127
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmQuaternion storeValue;

		// Token: 0x040023A8 RID: 9128
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x040023A9 RID: 9129
		private GameObject goLastFrame;

		// Token: 0x040023AA RID: 9130
		protected PlayMakerFSM fsm;
	}
}
