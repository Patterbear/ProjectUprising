using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007AA RID: 1962
	[Tooltip("Get the value of a Float Variable from another FSM.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class GetFsmFloat : FsmStateAction
	{
		// Token: 0x06003523 RID: 13603 RVA: 0x000E3D84 File Offset: 0x000E1F84
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.storeValue = null;
		}

		// Token: 0x06003524 RID: 13604 RVA: 0x000E3DA4 File Offset: 0x000E1FA4
		public override void OnEnter()
		{
			this.DoGetFsmFloat();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003525 RID: 13605 RVA: 0x000E3DC0 File Offset: 0x000E1FC0
		public override void OnUpdate()
		{
			this.DoGetFsmFloat();
		}

		// Token: 0x06003526 RID: 13606 RVA: 0x000E3DC8 File Offset: 0x000E1FC8
		private void DoGetFsmFloat()
		{
			if (this.storeValue.IsNone)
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
				this.fsm = ActionHelpers.GetGameObjectFsm(ownerDefaultTarget, this.fsmName.Value);
				this.goLastFrame = ownerDefaultTarget;
			}
			if (this.fsm == null)
			{
				return;
			}
			FsmFloat fsmFloat = this.fsm.FsmVariables.GetFsmFloat(this.variableName.Value);
			if (fsmFloat == null)
			{
				return;
			}
			this.storeValue.Value = fsmFloat.Value;
		}

		// Token: 0x04002381 RID: 9089
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002382 RID: 9090
		[Tooltip("Optional name of FSM on Game Object")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x04002383 RID: 9091
		[RequiredField]
		[UIHint(UIHint.FsmFloat)]
		public FsmString variableName;

		// Token: 0x04002384 RID: 9092
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeValue;

		// Token: 0x04002385 RID: 9093
		public bool everyFrame;

		// Token: 0x04002386 RID: 9094
		private GameObject goLastFrame;

		// Token: 0x04002387 RID: 9095
		private PlayMakerFSM fsm;
	}
}
