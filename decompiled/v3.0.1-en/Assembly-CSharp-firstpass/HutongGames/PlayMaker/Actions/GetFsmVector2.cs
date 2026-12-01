using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007B6 RID: 1974
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Get the value of a Vector2 Variable from another FSM.")]
	public class GetFsmVector2 : FsmStateAction
	{
		// Token: 0x06003561 RID: 13665 RVA: 0x000E4B40 File Offset: 0x000E2D40
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.storeValue = null;
		}

		// Token: 0x06003562 RID: 13666 RVA: 0x000E4B60 File Offset: 0x000E2D60
		public override void OnEnter()
		{
			this.DoGetFsmVector2();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003563 RID: 13667 RVA: 0x000E4B7C File Offset: 0x000E2D7C
		public override void OnUpdate()
		{
			this.DoGetFsmVector2();
		}

		// Token: 0x06003564 RID: 13668 RVA: 0x000E4B84 File Offset: 0x000E2D84
		private void DoGetFsmVector2()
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
			FsmVector2 fsmVector = this.fsm.FsmVariables.GetFsmVector2(this.variableName.Value);
			if (fsmVector == null)
			{
				return;
			}
			this.storeValue.Value = fsmVector.Value;
		}

		// Token: 0x040023D6 RID: 9174
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040023D7 RID: 9175
		[Tooltip("Optional name of FSM on Game Object")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x040023D8 RID: 9176
		[UIHint(UIHint.FsmVector2)]
		[RequiredField]
		public FsmString variableName;

		// Token: 0x040023D9 RID: 9177
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector2 storeValue;

		// Token: 0x040023DA RID: 9178
		public bool everyFrame;

		// Token: 0x040023DB RID: 9179
		private GameObject goLastFrame;

		// Token: 0x040023DC RID: 9180
		private PlayMakerFSM fsm;
	}
}
