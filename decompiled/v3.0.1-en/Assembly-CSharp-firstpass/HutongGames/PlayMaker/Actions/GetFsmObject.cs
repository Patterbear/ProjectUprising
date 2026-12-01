using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007AE RID: 1966
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Get the value of an Object Variable from another FSM.")]
	public class GetFsmObject : FsmStateAction
	{
		// Token: 0x06003537 RID: 13623 RVA: 0x000E418C File Offset: 0x000E238C
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.variableName = string.Empty;
			this.storeValue = null;
			this.everyFrame = false;
		}

		// Token: 0x06003538 RID: 13624 RVA: 0x000E41C4 File Offset: 0x000E23C4
		public override void OnEnter()
		{
			this.DoGetFsmVariable();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003539 RID: 13625 RVA: 0x000E41E0 File Offset: 0x000E23E0
		public override void OnUpdate()
		{
			this.DoGetFsmVariable();
		}

		// Token: 0x0600353A RID: 13626 RVA: 0x000E41E8 File Offset: 0x000E23E8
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
			FsmObject fsmObject = this.fsm.FsmVariables.GetFsmObject(this.variableName.Value);
			if (fsmObject != null)
			{
				this.storeValue.Value = fsmObject.Value;
			}
		}

		// Token: 0x0400239D RID: 9117
		[Tooltip("The GameObject that owns the FSM.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400239E RID: 9118
		[Tooltip("Optional name of FSM on Game Object")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x0400239F RID: 9119
		[RequiredField]
		[UIHint(UIHint.FsmObject)]
		public FsmString variableName;

		// Token: 0x040023A0 RID: 9120
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmObject storeValue;

		// Token: 0x040023A1 RID: 9121
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x040023A2 RID: 9122
		private GameObject goLastFrame;

		// Token: 0x040023A3 RID: 9123
		protected PlayMakerFSM fsm;
	}
}
