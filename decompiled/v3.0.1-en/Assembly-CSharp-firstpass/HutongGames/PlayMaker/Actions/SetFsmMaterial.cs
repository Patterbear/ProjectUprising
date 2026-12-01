using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200087E RID: 2174
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Set the value of a Material Variable in another FSM.")]
	public class SetFsmMaterial : FsmStateAction
	{
		// Token: 0x060038A8 RID: 14504 RVA: 0x000EF338 File Offset: 0x000ED538
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.variableName = string.Empty;
			this.setValue = null;
			this.everyFrame = false;
		}

		// Token: 0x060038A9 RID: 14505 RVA: 0x000EF370 File Offset: 0x000ED570
		public override void OnEnter()
		{
			this.DoSetFsmBool();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060038AA RID: 14506 RVA: 0x000EF38C File Offset: 0x000ED58C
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
			FsmMaterial fsmMaterial = this.fsm.FsmVariables.GetFsmMaterial(this.variableName.Value);
			if (fsmMaterial != null)
			{
				fsmMaterial.Value = this.setValue.Value;
			}
			else
			{
				this.LogWarning("Could not find variable: " + this.variableName.Value);
			}
		}

		// Token: 0x060038AB RID: 14507 RVA: 0x000EF474 File Offset: 0x000ED674
		public override void OnUpdate()
		{
			this.DoSetFsmBool();
		}

		// Token: 0x04002732 RID: 10034
		[Tooltip("The GameObject that owns the FSM.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002733 RID: 10035
		[Tooltip("Optional name of FSM on Game Object")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x04002734 RID: 10036
		[Tooltip("The name of the FSM variable.")]
		[UIHint(UIHint.FsmMaterial)]
		[RequiredField]
		public FsmString variableName;

		// Token: 0x04002735 RID: 10037
		[Tooltip("Set the value of the variable.")]
		[RequiredField]
		public FsmMaterial setValue;

		// Token: 0x04002736 RID: 10038
		[Tooltip("Repeat every frame. Useful if the value is changing.")]
		public bool everyFrame;

		// Token: 0x04002737 RID: 10039
		private GameObject goLastFrame;

		// Token: 0x04002738 RID: 10040
		private PlayMakerFSM fsm;
	}
}
