using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000882 RID: 2178
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Set the value of a String Variable in another FSM.")]
	public class SetFsmString : FsmStateAction
	{
		// Token: 0x060038BC RID: 14524 RVA: 0x000EF868 File Offset: 0x000EDA68
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.setValue = null;
		}

		// Token: 0x060038BD RID: 14525 RVA: 0x000EF888 File Offset: 0x000EDA88
		public override void OnEnter()
		{
			this.DoSetFsmString();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060038BE RID: 14526 RVA: 0x000EF8A4 File Offset: 0x000EDAA4
		private void DoSetFsmString()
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
			FsmString fsmString = this.fsm.FsmVariables.GetFsmString(this.variableName.Value);
			if (fsmString != null)
			{
				fsmString.Value = this.setValue.Value;
			}
			else
			{
				this.LogWarning("Could not find variable: " + this.variableName.Value);
			}
		}

		// Token: 0x060038BF RID: 14527 RVA: 0x000EF98C File Offset: 0x000EDB8C
		public override void OnUpdate()
		{
			this.DoSetFsmString();
		}

		// Token: 0x0400274E RID: 10062
		[Tooltip("The GameObject that owns the FSM.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400274F RID: 10063
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object.")]
		public FsmString fsmName;

		// Token: 0x04002750 RID: 10064
		[Tooltip("The name of the FSM variable.")]
		[RequiredField]
		[UIHint(UIHint.FsmString)]
		public FsmString variableName;

		// Token: 0x04002751 RID: 10065
		[Tooltip("Set the value of the variable.")]
		public FsmString setValue;

		// Token: 0x04002752 RID: 10066
		[Tooltip("Repeat every frame. Useful if the value is changing.")]
		public bool everyFrame;

		// Token: 0x04002753 RID: 10067
		private GameObject goLastFrame;

		// Token: 0x04002754 RID: 10068
		private PlayMakerFSM fsm;
	}
}
