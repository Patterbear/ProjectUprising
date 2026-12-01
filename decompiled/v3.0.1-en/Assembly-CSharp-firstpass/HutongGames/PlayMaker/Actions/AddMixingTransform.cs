using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006EA RID: 1770
	[Tooltip("Play an animation on a subset of the hierarchy. E.g., A waving animation on the upper body.")]
	[ActionCategory(ActionCategory.Animation)]
	public class AddMixingTransform : FsmStateAction
	{
		// Token: 0x0600321B RID: 12827 RVA: 0x000D5DF8 File Offset: 0x000D3FF8
		public override void Reset()
		{
			this.gameObject = null;
			this.animationName = string.Empty;
			this.transform = string.Empty;
			this.recursive = true;
		}

		// Token: 0x0600321C RID: 12828 RVA: 0x000D5E30 File Offset: 0x000D4030
		public override void OnEnter()
		{
			this.DoAddMixingTransform();
			base.Finish();
		}

		// Token: 0x0600321D RID: 12829 RVA: 0x000D5E40 File Offset: 0x000D4040
		private void DoAddMixingTransform()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null || ownerDefaultTarget.GetComponent<Animation>() == null)
			{
				return;
			}
			AnimationState animationState = ownerDefaultTarget.GetComponent<Animation>()[this.animationName.Value];
			if (animationState == null)
			{
				return;
			}
			Transform mix = ownerDefaultTarget.transform.Find(this.transform.Value);
			animationState.AddMixingTransform(mix, this.recursive.Value);
		}

		// Token: 0x04001FD1 RID: 8145
		[RequiredField]
		[CheckForComponent(typeof(Animation))]
		[Tooltip("The GameObject playing the animation.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04001FD2 RID: 8146
		[RequiredField]
		[Tooltip("The name of the animation to mix. NOTE: The animation should already be added to the Animation Component on the GameObject.")]
		public FsmString animationName;

		// Token: 0x04001FD3 RID: 8147
		[Tooltip("The mixing transform. E.g., root/upper_body/left_shoulder")]
		[RequiredField]
		public FsmString transform;

		// Token: 0x04001FD4 RID: 8148
		[Tooltip("If recursive is true all children of the mix transform will also be animated.")]
		public FsmBool recursive;
	}
}
