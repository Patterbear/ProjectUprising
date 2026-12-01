using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007B2 RID: 1970
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Get the value of a String Variable from another FSM.")]
	public class GetFsmString : FsmStateAction
	{
		// Token: 0x0600354B RID: 13643 RVA: 0x000E45D4 File Offset: 0x000E27D4
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.storeValue = null;
		}

		// Token: 0x0600354C RID: 13644 RVA: 0x000E45F4 File Offset: 0x000E27F4
		public override void OnEnter()
		{
			this.DoGetFsmString();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600354D RID: 13645 RVA: 0x000E4610 File Offset: 0x000E2810
		public override void OnUpdate()
		{
			this.DoGetFsmString();
		}

		// Token: 0x0600354E RID: 13646 RVA: 0x000E4618 File Offset: 0x000E2818
		private void DoGetFsmString()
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
			FsmString fsmString = this.fsm.FsmVariables.GetFsmString(this.variableName.Value);
			if (fsmString == null)
			{
				return;
			}
			this.storeValue.Value = fsmString.Value;
		}

		// Token: 0x040023B8 RID: 9144
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040023B9 RID: 9145
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x040023BA RID: 9146
		[UIHint(UIHint.FsmString)]
		[RequiredField]
		public FsmString variableName;

		// Token: 0x040023BB RID: 9147
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmString storeValue;

		// Token: 0x040023BC RID: 9148
		public bool everyFrame;

		// Token: 0x040023BD RID: 9149
		private GameObject goLastFrame;

		// Token: 0x040023BE RID: 9150
		private PlayMakerFSM fsm;
	}
}
