using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000747 RID: 1863
	[ActionCategory(ActionCategory.ScriptControl)]
	[Tooltip("Enables/Disables a Behaviour on a GameObject. Optionally reset the Behaviour on exit - useful if you only want the Behaviour to be active while this state is active.")]
	public class EnableBehaviour : FsmStateAction
	{
		// Token: 0x060033AE RID: 13230 RVA: 0x000DE888 File Offset: 0x000DCA88
		public override void Reset()
		{
			this.gameObject = null;
			this.behaviour = null;
			this.component = null;
			this.enable = true;
			this.resetOnExit = true;
		}

		// Token: 0x060033AF RID: 13231 RVA: 0x000DE8B8 File Offset: 0x000DCAB8
		public override void OnEnter()
		{
			this.DoEnableBehaviour(base.Fsm.GetOwnerDefaultTarget(this.gameObject));
			base.Finish();
		}

		// Token: 0x060033B0 RID: 13232 RVA: 0x000DE8D8 File Offset: 0x000DCAD8
		private void DoEnableBehaviour(GameObject go)
		{
			if (go == null)
			{
				return;
			}
			if (this.component != null)
			{
				this.componentTarget = (this.component as Behaviour);
			}
			else
			{
				this.componentTarget = (go.GetComponent(this.behaviour.Value) as Behaviour);
			}
			if (this.componentTarget == null)
			{
				this.LogWarning(" " + go.name + " missing behaviour: " + this.behaviour.Value);
				return;
			}
			this.componentTarget.enabled = this.enable.Value;
		}

		// Token: 0x060033B1 RID: 13233 RVA: 0x000DE984 File Offset: 0x000DCB84
		public override void OnExit()
		{
			if (this.componentTarget == null)
			{
				return;
			}
			if (this.resetOnExit.Value)
			{
				this.componentTarget.enabled = !this.enable.Value;
			}
		}

		// Token: 0x060033B2 RID: 13234 RVA: 0x000DE9CC File Offset: 0x000DCBCC
		public override string ErrorCheck()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null || this.component != null || this.behaviour.IsNone || string.IsNullOrEmpty(this.behaviour.Value))
			{
				return null;
			}
			Behaviour x = ownerDefaultTarget.GetComponent(this.behaviour.Value) as Behaviour;
			return (!(x != null)) ? "Behaviour missing" : null;
		}

		// Token: 0x040021CB RID: 8651
		[RequiredField]
		[Tooltip("The GameObject that owns the Behaviour.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040021CC RID: 8652
		[Tooltip("The name of the Behaviour to enable/disable.")]
		[UIHint(UIHint.Behaviour)]
		public FsmString behaviour;

		// Token: 0x040021CD RID: 8653
		[Tooltip("Optionally drag a component directly into this field (behavior name will be ignored).")]
		public Component component;

		// Token: 0x040021CE RID: 8654
		[Tooltip("Set to True to enable, False to disable.")]
		[RequiredField]
		public FsmBool enable;

		// Token: 0x040021CF RID: 8655
		public FsmBool resetOnExit;

		// Token: 0x040021D0 RID: 8656
		private Behaviour componentTarget;
	}
}
