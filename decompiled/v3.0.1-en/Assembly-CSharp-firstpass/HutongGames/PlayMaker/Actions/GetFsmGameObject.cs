using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007AB RID: 1963
	[Tooltip("Get the value of a Game Object Variable from another FSM.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class GetFsmGameObject : FsmStateAction
	{
		// Token: 0x06003528 RID: 13608 RVA: 0x000E3E84 File Offset: 0x000E2084
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.storeValue = null;
		}

		// Token: 0x06003529 RID: 13609 RVA: 0x000E3EA4 File Offset: 0x000E20A4
		public override void OnEnter()
		{
			this.DoGetFsmGameObject();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600352A RID: 13610 RVA: 0x000E3EC0 File Offset: 0x000E20C0
		public override void OnUpdate()
		{
			this.DoGetFsmGameObject();
		}

		// Token: 0x0600352B RID: 13611 RVA: 0x000E3EC8 File Offset: 0x000E20C8
		private void DoGetFsmGameObject()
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
			FsmGameObject fsmGameObject = this.fsm.FsmVariables.GetFsmGameObject(this.variableName.Value);
			if (fsmGameObject == null)
			{
				return;
			}
			this.storeValue.Value = fsmGameObject.Value;
		}

		// Token: 0x04002388 RID: 9096
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002389 RID: 9097
		[Tooltip("Optional name of FSM on Game Object")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x0400238A RID: 9098
		[RequiredField]
		[UIHint(UIHint.FsmGameObject)]
		public FsmString variableName;

		// Token: 0x0400238B RID: 9099
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmGameObject storeValue;

		// Token: 0x0400238C RID: 9100
		public bool everyFrame;

		// Token: 0x0400238D RID: 9101
		private GameObject goLastFrame;

		// Token: 0x0400238E RID: 9102
		private PlayMakerFSM fsm;
	}
}
