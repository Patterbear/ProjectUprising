using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007B7 RID: 1975
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Get the value of a Vector3 Variable from another FSM.")]
	public class GetFsmVector3 : FsmStateAction
	{
		// Token: 0x06003566 RID: 13670 RVA: 0x000E4C3C File Offset: 0x000E2E3C
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.storeValue = null;
		}

		// Token: 0x06003567 RID: 13671 RVA: 0x000E4C5C File Offset: 0x000E2E5C
		public override void OnEnter()
		{
			this.DoGetFsmVector3();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003568 RID: 13672 RVA: 0x000E4C78 File Offset: 0x000E2E78
		public override void OnUpdate()
		{
			this.DoGetFsmVector3();
		}

		// Token: 0x06003569 RID: 13673 RVA: 0x000E4C80 File Offset: 0x000E2E80
		private void DoGetFsmVector3()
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
			FsmVector3 fsmVector = this.fsm.FsmVariables.GetFsmVector3(this.variableName.Value);
			if (fsmVector == null)
			{
				return;
			}
			this.storeValue.Value = fsmVector.Value;
		}

		// Token: 0x040023DD RID: 9181
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040023DE RID: 9182
		[Tooltip("Optional name of FSM on Game Object")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x040023DF RID: 9183
		[UIHint(UIHint.FsmVector3)]
		[RequiredField]
		public FsmString variableName;

		// Token: 0x040023E0 RID: 9184
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmVector3 storeValue;

		// Token: 0x040023E1 RID: 9185
		public bool everyFrame;

		// Token: 0x040023E2 RID: 9186
		private GameObject goLastFrame;

		// Token: 0x040023E3 RID: 9187
		private PlayMakerFSM fsm;
	}
}
