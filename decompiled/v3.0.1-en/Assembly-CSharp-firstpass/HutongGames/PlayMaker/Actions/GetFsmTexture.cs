using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007B3 RID: 1971
	[Tooltip("Get the value of a Texture Variable from another FSM.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class GetFsmTexture : FsmStateAction
	{
		// Token: 0x06003550 RID: 13648 RVA: 0x000E46D0 File Offset: 0x000E28D0
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.variableName = string.Empty;
			this.storeValue = null;
			this.everyFrame = false;
		}

		// Token: 0x06003551 RID: 13649 RVA: 0x000E4708 File Offset: 0x000E2908
		public override void OnEnter()
		{
			this.DoGetFsmVariable();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003552 RID: 13650 RVA: 0x000E4724 File Offset: 0x000E2924
		public override void OnUpdate()
		{
			this.DoGetFsmVariable();
		}

		// Token: 0x06003553 RID: 13651 RVA: 0x000E472C File Offset: 0x000E292C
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
			FsmTexture fsmTexture = this.fsm.FsmVariables.GetFsmTexture(this.variableName.Value);
			if (fsmTexture != null)
			{
				this.storeValue.Value = fsmTexture.Value;
			}
		}

		// Token: 0x040023BF RID: 9151
		[Tooltip("The GameObject that owns the FSM.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040023C0 RID: 9152
		[Tooltip("Optional name of FSM on Game Object")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x040023C1 RID: 9153
		[UIHint(UIHint.FsmTexture)]
		[RequiredField]
		public FsmString variableName;

		// Token: 0x040023C2 RID: 9154
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmTexture storeValue;

		// Token: 0x040023C3 RID: 9155
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x040023C4 RID: 9156
		private GameObject goLastFrame;

		// Token: 0x040023C5 RID: 9157
		protected PlayMakerFSM fsm;
	}
}
