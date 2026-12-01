using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008BC RID: 2236
	[ActionCategory(ActionCategory.Material)]
	[Tooltip("Sets the visibility of a GameObject. Note: this action sets the GameObject Renderer's enabled state.")]
	public class SetVisibility : FsmStateAction
	{
		// Token: 0x060039B8 RID: 14776 RVA: 0x000F2874 File Offset: 0x000F0A74
		public override void Reset()
		{
			this.gameObject = null;
			this.toggle = false;
			this.visible = false;
			this.resetOnExit = true;
			this.initialVisibility = false;
		}

		// Token: 0x060039B9 RID: 14777 RVA: 0x000F28A4 File Offset: 0x000F0AA4
		public override void OnEnter()
		{
			this.DoSetVisibility(base.Fsm.GetOwnerDefaultTarget(this.gameObject));
			base.Finish();
		}

		// Token: 0x060039BA RID: 14778 RVA: 0x000F28C4 File Offset: 0x000F0AC4
		private void DoSetVisibility(GameObject go)
		{
			if (go == null)
			{
				return;
			}
			if (go.GetComponent<Renderer>() == null)
			{
				this.LogError("Missing Renderer!");
				return;
			}
			this.initialVisibility = go.GetComponent<Renderer>().enabled;
			if (!this.toggle.Value)
			{
				go.GetComponent<Renderer>().enabled = this.visible.Value;
				return;
			}
			go.GetComponent<Renderer>().enabled = !go.GetComponent<Renderer>().enabled;
		}

		// Token: 0x060039BB RID: 14779 RVA: 0x000F294C File Offset: 0x000F0B4C
		public override void OnExit()
		{
			if (this.resetOnExit)
			{
				this.ResetVisibility();
			}
		}

		// Token: 0x060039BC RID: 14780 RVA: 0x000F2960 File Offset: 0x000F0B60
		private void ResetVisibility()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget != null && ownerDefaultTarget.GetComponent<Renderer>() != null)
			{
				ownerDefaultTarget.GetComponent<Renderer>().enabled = this.initialVisibility;
			}
		}

		// Token: 0x04002827 RID: 10279
		[CheckForComponent(typeof(Renderer))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002828 RID: 10280
		[Tooltip("Should the object visibility be toggled?\nHas priority over the 'visible' setting")]
		public FsmBool toggle;

		// Token: 0x04002829 RID: 10281
		[Tooltip("Should the object be set to visible or invisible?")]
		public FsmBool visible;

		// Token: 0x0400282A RID: 10282
		[Tooltip("Resets to the initial visibility when it leaves the state")]
		public bool resetOnExit;

		// Token: 0x0400282B RID: 10283
		private bool initialVisibility;
	}
}
