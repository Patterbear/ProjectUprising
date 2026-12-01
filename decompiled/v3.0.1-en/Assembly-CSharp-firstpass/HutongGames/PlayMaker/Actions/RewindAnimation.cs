using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000850 RID: 2128
	[Tooltip("Rewinds the named animation.")]
	[ActionCategory(ActionCategory.Animation)]
	public class RewindAnimation : FsmStateAction
	{
		// Token: 0x060037CF RID: 14287 RVA: 0x000EC4A8 File Offset: 0x000EA6A8
		public override void Reset()
		{
			this.gameObject = null;
			this.animName = null;
		}

		// Token: 0x060037D0 RID: 14288 RVA: 0x000EC4B8 File Offset: 0x000EA6B8
		public override void OnEnter()
		{
			this.DoRewindAnimation();
			base.Finish();
		}

		// Token: 0x060037D1 RID: 14289 RVA: 0x000EC4C8 File Offset: 0x000EA6C8
		private void DoRewindAnimation()
		{
			if (string.IsNullOrEmpty(this.animName.Value))
			{
				return;
			}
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
			ownerDefaultTarget.GetComponent<Animation>().Rewind(this.animName.Value);
		}

		// Token: 0x0400265F RID: 9823
		[CheckForComponent(typeof(Animation))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002660 RID: 9824
		[UIHint(UIHint.Animation)]
		public FsmString animName;
	}
}
