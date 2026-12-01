using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006E6 RID: 1766
	[Tooltip("Adds a named Animation Clip to a Game Object. Optionally trims the Animation.")]
	[ActionCategory(ActionCategory.Animation)]
	public class AddAnimationClip : FsmStateAction
	{
		// Token: 0x06003206 RID: 12806 RVA: 0x000D5894 File Offset: 0x000D3A94
		public override void Reset()
		{
			this.gameObject = null;
			this.animationClip = null;
			this.animationName = string.Empty;
			this.firstFrame = 0;
			this.lastFrame = 0;
			this.addLoopFrame = false;
		}

		// Token: 0x06003207 RID: 12807 RVA: 0x000D58E4 File Offset: 0x000D3AE4
		public override void OnEnter()
		{
			this.DoAddAnimationClip();
			base.Finish();
		}

		// Token: 0x06003208 RID: 12808 RVA: 0x000D58F4 File Offset: 0x000D3AF4
		private void DoAddAnimationClip()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null || ownerDefaultTarget.GetComponent<Animation>() == null)
			{
				return;
			}
			AnimationClip animationClip = this.animationClip.Value as AnimationClip;
			if (animationClip == null)
			{
				return;
			}
			if (this.firstFrame.Value == 0 && this.lastFrame.Value == 0)
			{
				ownerDefaultTarget.GetComponent<Animation>().AddClip(animationClip, this.animationName.Value);
			}
			else
			{
				ownerDefaultTarget.GetComponent<Animation>().AddClip(animationClip, this.animationName.Value, this.firstFrame.Value, this.lastFrame.Value, this.addLoopFrame.Value);
			}
		}

		// Token: 0x04001FB6 RID: 8118
		[CheckForComponent(typeof(Animation))]
		[RequiredField]
		[Tooltip("The GameObject to add the Animation Clip to.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04001FB7 RID: 8119
		[Tooltip("The animation clip to add. NOTE: Make sure the clip is compatible with the object's hierarchy.")]
		[ObjectType(typeof(AnimationClip))]
		[RequiredField]
		public FsmObject animationClip;

		// Token: 0x04001FB8 RID: 8120
		[Tooltip("Name the animation. Used by other actions to reference this animation.")]
		[RequiredField]
		public FsmString animationName;

		// Token: 0x04001FB9 RID: 8121
		[Tooltip("Optionally trim the animation by specifying a first and last frame.")]
		public FsmInt firstFrame;

		// Token: 0x04001FBA RID: 8122
		[Tooltip("Optionally trim the animation by specifying a first and last frame.")]
		public FsmInt lastFrame;

		// Token: 0x04001FBB RID: 8123
		[Tooltip("Add an extra looping frame that matches the first frame.")]
		public FsmBool addLoopFrame;
	}
}
