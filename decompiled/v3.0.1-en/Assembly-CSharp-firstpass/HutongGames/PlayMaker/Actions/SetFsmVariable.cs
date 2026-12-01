using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000884 RID: 2180
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Set the value of a variable in another FSM.")]
	public class SetFsmVariable : FsmStateAction
	{
		// Token: 0x060038C6 RID: 14534 RVA: 0x000EFAE8 File Offset: 0x000EDCE8
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.setValue = new FsmVar();
		}

		// Token: 0x060038C7 RID: 14535 RVA: 0x000EFB18 File Offset: 0x000EDD18
		public override void OnEnter()
		{
			this.InitFsmVar();
			this.DoGetFsmVariable();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060038C8 RID: 14536 RVA: 0x000EFB38 File Offset: 0x000EDD38
		public override void OnUpdate()
		{
			this.DoGetFsmVariable();
		}

		// Token: 0x060038C9 RID: 14537 RVA: 0x000EFB40 File Offset: 0x000EDD40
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
				this.sourceVariable = this.sourceFsm.FsmVariables.GetVariable(this.setValue.variableName);
				this.targetVariable = base.Fsm.Variables.GetVariable(this.setValue.variableName);
				this.setValue.Type = FsmUtility.GetVariableType(this.targetVariable);
				if (!string.IsNullOrEmpty(this.setValue.variableName) && this.sourceVariable == null)
				{
					this.LogWarning("Missing Variable: " + this.setValue.variableName);
				}
				this.cachedGO = ownerDefaultTarget;
			}
		}

		// Token: 0x060038CA RID: 14538 RVA: 0x000EFC30 File Offset: 0x000EDE30
		private void DoGetFsmVariable()
		{
			if (this.setValue.IsNone)
			{
				return;
			}
			this.InitFsmVar();
			this.setValue.GetValueFrom(this.sourceVariable);
			this.setValue.ApplyValueTo(this.targetVariable);
		}

		// Token: 0x0400275C RID: 10076
		[RequiredField]
		[Tooltip("The GameObject that owns the FSM")]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400275D RID: 10077
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x0400275E RID: 10078
		public FsmString variableName;

		// Token: 0x0400275F RID: 10079
		[RequiredField]
		[HideTypeFilter]
		public FsmVar setValue;

		// Token: 0x04002760 RID: 10080
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x04002761 RID: 10081
		private GameObject cachedGO;

		// Token: 0x04002762 RID: 10082
		private PlayMakerFSM sourceFsm;

		// Token: 0x04002763 RID: 10083
		private INamedVariable sourceVariable;

		// Token: 0x04002764 RID: 10084
		private NamedVariable targetVariable;
	}
}
