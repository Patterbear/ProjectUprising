using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200087C RID: 2172
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Set the value of a Game Object Variable in another FSM. Accept null reference")]
	public class SetFsmGameObject : FsmStateAction
	{
		// Token: 0x0600389E RID: 14494 RVA: 0x000EF0DC File Offset: 0x000ED2DC
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.setValue = null;
			this.everyFrame = false;
		}

		// Token: 0x0600389F RID: 14495 RVA: 0x000EF104 File Offset: 0x000ED304
		public override void OnEnter()
		{
			this.DoSetFsmGameObject();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060038A0 RID: 14496 RVA: 0x000EF120 File Offset: 0x000ED320
		private void DoSetFsmGameObject()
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
			if (this.fsm == null)
			{
				return;
			}
			FsmGameObject fsmGameObject = this.fsm.FsmVariables.FindFsmGameObject(this.variableName.Value);
			if (fsmGameObject != null)
			{
				fsmGameObject.Value = ((this.setValue != null) ? this.setValue.Value : null);
			}
			else
			{
				this.LogWarning("Could not find variable: " + this.variableName.Value);
			}
		}

		// Token: 0x060038A1 RID: 14497 RVA: 0x000EF1F4 File Offset: 0x000ED3F4
		public override void OnUpdate()
		{
			this.DoSetFsmGameObject();
		}

		// Token: 0x04002724 RID: 10020
		[Tooltip("The GameObject that owns the FSM.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002725 RID: 10021
		[Tooltip("Optional name of FSM on Game Object")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x04002726 RID: 10022
		[UIHint(UIHint.FsmGameObject)]
		[RequiredField]
		[Tooltip("The name of the FSM variable.")]
		public FsmString variableName;

		// Token: 0x04002727 RID: 10023
		[Tooltip("Set the value of the variable.")]
		public FsmGameObject setValue;

		// Token: 0x04002728 RID: 10024
		[Tooltip("Repeat every frame. Useful if the value is changing.")]
		public bool everyFrame;

		// Token: 0x04002729 RID: 10025
		private GameObject goLastFrame;

		// Token: 0x0400272A RID: 10026
		private PlayMakerFSM fsm;
	}
}
