using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007A9 RID: 1961
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Get the value of a Color Variable from another FSM.")]
	public class GetFsmColor : FsmStateAction
	{
		// Token: 0x0600351E RID: 13598 RVA: 0x000E3C88 File Offset: 0x000E1E88
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.storeValue = null;
		}

		// Token: 0x0600351F RID: 13599 RVA: 0x000E3CA8 File Offset: 0x000E1EA8
		public override void OnEnter()
		{
			this.DoGetFsmColor();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003520 RID: 13600 RVA: 0x000E3CC4 File Offset: 0x000E1EC4
		public override void OnUpdate()
		{
			this.DoGetFsmColor();
		}

		// Token: 0x06003521 RID: 13601 RVA: 0x000E3CCC File Offset: 0x000E1ECC
		private void DoGetFsmColor()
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
			FsmColor fsmColor = this.fsm.FsmVariables.GetFsmColor(this.variableName.Value);
			if (fsmColor == null)
			{
				return;
			}
			this.storeValue.Value = fsmColor.Value;
		}

		// Token: 0x0400237A RID: 9082
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400237B RID: 9083
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x0400237C RID: 9084
		[RequiredField]
		[UIHint(UIHint.FsmColor)]
		public FsmString variableName;

		// Token: 0x0400237D RID: 9085
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmColor storeValue;

		// Token: 0x0400237E RID: 9086
		public bool everyFrame;

		// Token: 0x0400237F RID: 9087
		private GameObject goLastFrame;

		// Token: 0x04002380 RID: 9088
		private PlayMakerFSM fsm;
	}
}
