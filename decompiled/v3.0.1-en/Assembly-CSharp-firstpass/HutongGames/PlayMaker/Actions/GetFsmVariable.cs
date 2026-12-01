using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007B4 RID: 1972
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Get the value of a variable in another FSM and store it in a variable of the same name in this FSM.")]
	public class GetFsmVariable : FsmStateAction
	{
		// Token: 0x06003555 RID: 13653 RVA: 0x000E47E0 File Offset: 0x000E29E0
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.storeValue = new FsmVar();
		}

		// Token: 0x06003556 RID: 13654 RVA: 0x000E4810 File Offset: 0x000E2A10
		public override void OnEnter()
		{
			this.InitFsmVar();
			this.DoGetFsmVariable();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003557 RID: 13655 RVA: 0x000E4830 File Offset: 0x000E2A30
		public override void OnUpdate()
		{
			this.DoGetFsmVariable();
		}

		// Token: 0x06003558 RID: 13656 RVA: 0x000E4838 File Offset: 0x000E2A38
		private void InitFsmVar()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (ownerDefaultTarget != this.cachedGO)
			{
				this.sourceFsm = ActionHelpers.GetGameObjectFsm(ownerDefaultTarget, this.fsmName.Value);
				this.sourceVariable = this.sourceFsm.FsmVariables.GetVariable(this.storeValue.variableName);
				this.targetVariable = base.Fsm.Variables.GetVariable(this.storeValue.variableName);
				this.storeValue.Type = FsmUtility.GetVariableType(this.targetVariable);
				if (!string.IsNullOrEmpty(this.storeValue.variableName) && this.sourceVariable == null)
				{
					this.LogWarning("Missing Variable: " + this.storeValue.variableName);
				}
				this.cachedGO = ownerDefaultTarget;
			}
		}

		// Token: 0x06003559 RID: 13657 RVA: 0x000E4928 File Offset: 0x000E2B28
		private void DoGetFsmVariable()
		{
			if (this.storeValue.IsNone)
			{
				return;
			}
			this.InitFsmVar();
			this.storeValue.GetValueFrom(this.sourceVariable);
			this.storeValue.ApplyValueTo(this.targetVariable);
		}

		// Token: 0x040023C6 RID: 9158
		[RequiredField]
		[Tooltip("The GameObject that owns the FSM")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040023C7 RID: 9159
		[Tooltip("Optional name of FSM on Game Object")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x040023C8 RID: 9160
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[HideTypeFilter]
		public FsmVar storeValue;

		// Token: 0x040023C9 RID: 9161
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x040023CA RID: 9162
		private GameObject cachedGO;

		// Token: 0x040023CB RID: 9163
		private PlayMakerFSM sourceFsm;

		// Token: 0x040023CC RID: 9164
		private INamedVariable sourceVariable;

		// Token: 0x040023CD RID: 9165
		private NamedVariable targetVariable;
	}
}
