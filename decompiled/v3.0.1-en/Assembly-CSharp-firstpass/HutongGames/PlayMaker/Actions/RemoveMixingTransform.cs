using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200084C RID: 2124
	[ActionCategory(ActionCategory.Animation)]
	[Tooltip("Removes a mixing transform previously added with Add Mixing Transform. If transform has been added as recursive, then it will be removed as recursive. Once you remove all mixing transforms added to animation state all curves become animated again.")]
	public class RemoveMixingTransform : FsmStateAction
	{
		// Token: 0x060037C4 RID: 14276 RVA: 0x000EC380 File Offset: 0x000EA580
		public override void Reset()
		{
			this.gameObject = null;
			this.animationName = string.Empty;
		}

		// Token: 0x060037C5 RID: 14277 RVA: 0x000EC39C File Offset: 0x000EA59C
		public override void OnEnter()
		{
			this.DoRemoveMixingTransform();
			base.Finish();
		}

		// Token: 0x060037C6 RID: 14278 RVA: 0x000EC3AC File Offset: 0x000EA5AC
		private void DoRemoveMixingTransform()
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
			Transform mix = ownerDefaultTarget.transform.Find(this.transfrom.Value);
			animationState.AddMixingTransform(mix);
		}

		// Token: 0x0400265C RID: 9820
		[Tooltip("The GameObject playing the animation.")]
		[CheckForComponent(typeof(Animation))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400265D RID: 9821
		[RequiredField]
		[Tooltip("The name of the animation.")]
		public FsmString animationName;

		// Token: 0x0400265E RID: 9822
		[RequiredField]
		[Tooltip("The mixing transform to remove. E.g., root/upper_body/left_shoulder")]
		public FsmString transfrom;
	}
}
