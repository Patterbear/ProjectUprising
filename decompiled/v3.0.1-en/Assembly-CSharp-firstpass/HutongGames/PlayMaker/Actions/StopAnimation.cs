using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008C3 RID: 2243
	[Tooltip("Stops all playing Animations on a Game Object. Optionally, specify a single Animation to Stop.")]
	[ActionCategory(ActionCategory.Animation)]
	public class StopAnimation : FsmStateAction
	{
		// Token: 0x060039D9 RID: 14809 RVA: 0x000F3568 File Offset: 0x000F1768
		public override void Reset()
		{
			this.gameObject = null;
			this.animName = null;
		}

		// Token: 0x060039DA RID: 14810 RVA: 0x000F3578 File Offset: 0x000F1778
		public override void OnEnter()
		{
			this.DoStopAnimation();
			base.Finish();
		}

		// Token: 0x060039DB RID: 14811 RVA: 0x000F3588 File Offset: 0x000F1788
		private void DoStopAnimation()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (ownerDefaultTarget.GetComponent<Animation>() == null)
			{
				this.LogWarning("Missing animation component: " + ownerDefaultTarget.name);
				return;
			}
			ownerDefaultTarget.GetComponent<Animation>().Stop(this.animName.Value);
		}

		// Token: 0x04002857 RID: 10327
		[RequiredField]
		[CheckForComponent(typeof(Animation))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002858 RID: 10328
		[Tooltip("Leave empty to stop all playing animations.")]
		[UIHint(UIHint.Animation)]
		public FsmString animName;
	}
}
