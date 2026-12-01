using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007B1 RID: 1969
	[Tooltip("Gets the name of the specified FSMs current state. Either reference the fsm component directly, or find it on a game object.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class GetFsmState : FsmStateAction
	{
		// Token: 0x06003546 RID: 13638 RVA: 0x000E44BC File Offset: 0x000E26BC
		public override void Reset()
		{
			this.fsmComponent = null;
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003547 RID: 13639 RVA: 0x000E44F8 File Offset: 0x000E26F8
		public override void OnEnter()
		{
			this.DoGetFsmState();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003548 RID: 13640 RVA: 0x000E4514 File Offset: 0x000E2714
		public override void OnUpdate()
		{
			this.DoGetFsmState();
		}

		// Token: 0x06003549 RID: 13641 RVA: 0x000E451C File Offset: 0x000E271C
		private void DoGetFsmState()
		{
			if (this.fsm == null)
			{
				if (this.fsmComponent != null)
				{
					this.fsm = this.fsmComponent;
				}
				else
				{
					GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
					if (ownerDefaultTarget != null)
					{
						this.fsm = ActionHelpers.GetGameObjectFsm(ownerDefaultTarget, this.fsmName.Value);
					}
				}
				if (this.fsm == null)
				{
					this.storeResult.Value = string.Empty;
					return;
				}
			}
			this.storeResult.Value = this.fsm.ActiveStateName;
		}

		// Token: 0x040023B2 RID: 9138
		public PlayMakerFSM fsmComponent;

		// Token: 0x040023B3 RID: 9139
		public FsmOwnerDefault gameObject;

		// Token: 0x040023B4 RID: 9140
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of Fsm on Game Object")]
		public FsmString fsmName;

		// Token: 0x040023B5 RID: 9141
		[UIHint(UIHint.Variable)]
		public FsmString storeResult;

		// Token: 0x040023B6 RID: 9142
		public bool everyFrame;

		// Token: 0x040023B7 RID: 9143
		private PlayMakerFSM fsm;
	}
}
