using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007B5 RID: 1973
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Get the values of multiple variables in another FSM and store in variables of the same name in this FSM.")]
	public class GetFsmVariables : FsmStateAction
	{
		// Token: 0x0600355B RID: 13659 RVA: 0x000E4978 File Offset: 0x000E2B78
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.getVariables = null;
		}

		// Token: 0x0600355C RID: 13660 RVA: 0x000E4998 File Offset: 0x000E2B98
		private void InitFsmVars()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (ownerDefaultTarget != this.cachedGO)
			{
				this.sourceVariables = new INamedVariable[this.getVariables.Length];
				this.targetVariables = new NamedVariable[this.getVariables.Length];
				for (int i = 0; i < this.getVariables.Length; i++)
				{
					string variableName = this.getVariables[i].variableName;
					this.sourceFsm = ActionHelpers.GetGameObjectFsm(ownerDefaultTarget, this.fsmName.Value);
					this.sourceVariables[i] = this.sourceFsm.FsmVariables.GetVariable(variableName);
					this.targetVariables[i] = base.Fsm.Variables.GetVariable(variableName);
					this.getVariables[i].Type = FsmUtility.GetVariableType(this.targetVariables[i]);
					if (!string.IsNullOrEmpty(variableName) && this.sourceVariables[i] == null)
					{
						this.LogWarning("Missing Variable: " + variableName);
					}
					this.cachedGO = ownerDefaultTarget;
				}
			}
		}

		// Token: 0x0600355D RID: 13661 RVA: 0x000E4AB8 File Offset: 0x000E2CB8
		public override void OnEnter()
		{
			this.InitFsmVars();
			this.DoGetFsmVariables();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600355E RID: 13662 RVA: 0x000E4AD8 File Offset: 0x000E2CD8
		public override void OnUpdate()
		{
			this.DoGetFsmVariables();
		}

		// Token: 0x0600355F RID: 13663 RVA: 0x000E4AE0 File Offset: 0x000E2CE0
		private void DoGetFsmVariables()
		{
			this.InitFsmVars();
			for (int i = 0; i < this.getVariables.Length; i++)
			{
				this.getVariables[i].GetValueFrom(this.sourceVariables[i]);
				this.getVariables[i].ApplyValueTo(this.targetVariables[i]);
			}
		}

		// Token: 0x040023CE RID: 9166
		[RequiredField]
		[Tooltip("The GameObject that owns the FSM")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040023CF RID: 9167
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x040023D0 RID: 9168
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[HideTypeFilter]
		public FsmVar[] getVariables;

		// Token: 0x040023D1 RID: 9169
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x040023D2 RID: 9170
		private GameObject cachedGO;

		// Token: 0x040023D3 RID: 9171
		private PlayMakerFSM sourceFsm;

		// Token: 0x040023D4 RID: 9172
		private INamedVariable[] sourceVariables;

		// Token: 0x040023D5 RID: 9173
		private NamedVariable[] targetVariables;
	}
}
