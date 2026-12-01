using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007AC RID: 1964
	[Tooltip("Get the value of an Integer Variable from another FSM.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class GetFsmInt : FsmStateAction
	{
		// Token: 0x0600352D RID: 13613 RVA: 0x000E3F80 File Offset: 0x000E2180
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.storeValue = null;
		}

		// Token: 0x0600352E RID: 13614 RVA: 0x000E3FA0 File Offset: 0x000E21A0
		public override void OnEnter()
		{
			this.DoGetFsmInt();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600352F RID: 13615 RVA: 0x000E3FBC File Offset: 0x000E21BC
		public override void OnUpdate()
		{
			this.DoGetFsmInt();
		}

		// Token: 0x06003530 RID: 13616 RVA: 0x000E3FC4 File Offset: 0x000E21C4
		private void DoGetFsmInt()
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
			FsmInt fsmInt = this.fsm.FsmVariables.GetFsmInt(this.variableName.Value);
			if (fsmInt == null)
			{
				return;
			}
			this.storeValue.Value = fsmInt.Value;
		}

		// Token: 0x0400238F RID: 9103
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002390 RID: 9104
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x04002391 RID: 9105
		[UIHint(UIHint.FsmInt)]
		[RequiredField]
		public FsmString variableName;

		// Token: 0x04002392 RID: 9106
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmInt storeValue;

		// Token: 0x04002393 RID: 9107
		public bool everyFrame;

		// Token: 0x04002394 RID: 9108
		private GameObject goLastFrame;

		// Token: 0x04002395 RID: 9109
		private PlayMakerFSM fsm;
	}
}
