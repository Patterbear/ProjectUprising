using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000883 RID: 2179
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Set the value of a Texture Variable in another FSM.")]
	public class SetFsmTexture : FsmStateAction
	{
		// Token: 0x060038C1 RID: 14529 RVA: 0x000EF99C File Offset: 0x000EDB9C
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.variableName = string.Empty;
			this.setValue = null;
			this.everyFrame = false;
		}

		// Token: 0x060038C2 RID: 14530 RVA: 0x000EF9D4 File Offset: 0x000EDBD4
		public override void OnEnter()
		{
			this.DoSetFsmBool();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060038C3 RID: 14531 RVA: 0x000EF9F0 File Offset: 0x000EDBF0
		private void DoSetFsmBool()
		{
			if (this.setValue == null)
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
				this.LogWarning("Could not find FSM: " + this.fsmName.Value);
				return;
			}
			FsmTexture fsmTexture = this.fsm.FsmVariables.FindFsmTexture(this.variableName.Value);
			if (fsmTexture != null)
			{
				fsmTexture.Value = this.setValue.Value;
			}
			else
			{
				this.LogWarning("Could not find variable: " + this.variableName.Value);
			}
		}

		// Token: 0x060038C4 RID: 14532 RVA: 0x000EFAD8 File Offset: 0x000EDCD8
		public override void OnUpdate()
		{
			this.DoSetFsmBool();
		}

		// Token: 0x04002755 RID: 10069
		[RequiredField]
		[Tooltip("The GameObject that owns the FSM.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002756 RID: 10070
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x04002757 RID: 10071
		[Tooltip("The name of the FSM variable.")]
		[RequiredField]
		[UIHint(UIHint.FsmTexture)]
		public FsmString variableName;

		// Token: 0x04002758 RID: 10072
		[Tooltip("Set the value of the variable.")]
		public FsmTexture setValue;

		// Token: 0x04002759 RID: 10073
		[Tooltip("Repeat every frame. Useful if the value is changing.")]
		public bool everyFrame;

		// Token: 0x0400275A RID: 10074
		private GameObject goLastFrame;

		// Token: 0x0400275B RID: 10075
		private PlayMakerFSM fsm;
	}
}
