using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000748 RID: 1864
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Enables/Disables an FSM component on a GameObject.")]
	public class EnableFSM : FsmStateAction
	{
		// Token: 0x060033B4 RID: 13236 RVA: 0x000DEA68 File Offset: 0x000DCC68
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.enable = true;
			this.resetOnExit = true;
		}

		// Token: 0x060033B5 RID: 13237 RVA: 0x000DEA9C File Offset: 0x000DCC9C
		public override void OnEnter()
		{
			this.DoEnableFSM();
			base.Finish();
		}

		// Token: 0x060033B6 RID: 13238 RVA: 0x000DEAAC File Offset: 0x000DCCAC
		private void DoEnableFSM()
		{
			GameObject gameObject = (this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner;
			if (gameObject == null)
			{
				return;
			}
			if (!string.IsNullOrEmpty(this.fsmName.Value))
			{
				PlayMakerFSM[] components = gameObject.GetComponents<PlayMakerFSM>();
				foreach (PlayMakerFSM playMakerFSM in components)
				{
					if (playMakerFSM.FsmName == this.fsmName.Value)
					{
						this.fsmComponent = playMakerFSM;
						break;
					}
				}
			}
			else
			{
				this.fsmComponent = gameObject.GetComponent<PlayMakerFSM>();
			}
			if (this.fsmComponent == null)
			{
				this.LogError("Missing FsmComponent!");
				return;
			}
			this.fsmComponent.enabled = this.enable.Value;
		}

		// Token: 0x060033B7 RID: 13239 RVA: 0x000DEB98 File Offset: 0x000DCD98
		public override void OnExit()
		{
			if (this.fsmComponent == null)
			{
				return;
			}
			if (this.resetOnExit.Value)
			{
				this.fsmComponent.enabled = !this.enable.Value;
			}
		}

		// Token: 0x040021D1 RID: 8657
		[Tooltip("The GameObject that owns the FSM component.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040021D2 RID: 8658
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on GameObject. Useful if you have more than one FSM on a GameObject.")]
		public FsmString fsmName;

		// Token: 0x040021D3 RID: 8659
		[Tooltip("Set to True to enable, False to disable.")]
		public FsmBool enable;

		// Token: 0x040021D4 RID: 8660
		[Tooltip("Reset the initial enabled state when exiting the state.")]
		public FsmBool resetOnExit;

		// Token: 0x040021D5 RID: 8661
		private PlayMakerFSM fsmComponent;
	}
}
