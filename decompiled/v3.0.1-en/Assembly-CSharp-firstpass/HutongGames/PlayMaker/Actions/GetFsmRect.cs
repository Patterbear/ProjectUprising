using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007B0 RID: 1968
	[Tooltip("Get the value of a Rect Variable from another FSM.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class GetFsmRect : FsmStateAction
	{
		// Token: 0x06003541 RID: 13633 RVA: 0x000E43AC File Offset: 0x000E25AC
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.variableName = string.Empty;
			this.storeValue = null;
			this.everyFrame = false;
		}

		// Token: 0x06003542 RID: 13634 RVA: 0x000E43E4 File Offset: 0x000E25E4
		public override void OnEnter()
		{
			this.DoGetFsmVariable();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003543 RID: 13635 RVA: 0x000E4400 File Offset: 0x000E2600
		public override void OnUpdate()
		{
			this.DoGetFsmVariable();
		}

		// Token: 0x06003544 RID: 13636 RVA: 0x000E4408 File Offset: 0x000E2608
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
			FsmRect fsmRect = this.fsm.FsmVariables.GetFsmRect(this.variableName.Value);
			if (fsmRect != null)
			{
				this.storeValue.Value = fsmRect.Value;
			}
		}

		// Token: 0x040023AB RID: 9131
		[Tooltip("The GameObject that owns the FSM.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040023AC RID: 9132
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x040023AD RID: 9133
		[RequiredField]
		[UIHint(UIHint.FsmRect)]
		public FsmString variableName;

		// Token: 0x040023AE RID: 9134
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmRect storeValue;

		// Token: 0x040023AF RID: 9135
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x040023B0 RID: 9136
		private GameObject goLastFrame;

		// Token: 0x040023B1 RID: 9137
		protected PlayMakerFSM fsm;
	}
}
