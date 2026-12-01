using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007AD RID: 1965
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Get the value of a Material Variable from another FSM.")]
	public class GetFsmMaterial : FsmStateAction
	{
		// Token: 0x06003532 RID: 13618 RVA: 0x000E407C File Offset: 0x000E227C
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.variableName = string.Empty;
			this.storeValue = null;
			this.everyFrame = false;
		}

		// Token: 0x06003533 RID: 13619 RVA: 0x000E40B4 File Offset: 0x000E22B4
		public override void OnEnter()
		{
			this.DoGetFsmVariable();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003534 RID: 13620 RVA: 0x000E40D0 File Offset: 0x000E22D0
		public override void OnUpdate()
		{
			this.DoGetFsmVariable();
		}

		// Token: 0x06003535 RID: 13621 RVA: 0x000E40D8 File Offset: 0x000E22D8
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
			FsmMaterial fsmMaterial = this.fsm.FsmVariables.GetFsmMaterial(this.variableName.Value);
			if (fsmMaterial != null)
			{
				this.storeValue.Value = fsmMaterial.Value;
			}
		}

		// Token: 0x04002396 RID: 9110
		[RequiredField]
		[Tooltip("The GameObject that owns the FSM.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002397 RID: 9111
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x04002398 RID: 9112
		[RequiredField]
		[UIHint(UIHint.FsmMaterial)]
		public FsmString variableName;

		// Token: 0x04002399 RID: 9113
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmMaterial storeValue;

		// Token: 0x0400239A RID: 9114
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x0400239B RID: 9115
		private GameObject goLastFrame;

		// Token: 0x0400239C RID: 9116
		protected PlayMakerFSM fsm;
	}
}
