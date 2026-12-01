using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000746 RID: 1862
	[ActionCategory(ActionCategory.Animation)]
	[Tooltip("Enables/Disables an Animation on a GameObject.\nAnimation time is paused while disabled. Animation must also have a non zero weight to play.")]
	public class EnableAnimation : FsmStateAction
	{
		// Token: 0x060033A9 RID: 13225 RVA: 0x000DE768 File Offset: 0x000DC968
		public override void Reset()
		{
			this.gameObject = null;
			this.animName = null;
			this.enable = true;
			this.resetOnExit = false;
		}

		// Token: 0x060033AA RID: 13226 RVA: 0x000DE79C File Offset: 0x000DC99C
		public override void OnEnter()
		{
			this.DoEnableAnimation(base.Fsm.GetOwnerDefaultTarget(this.gameObject));
			base.Finish();
		}

		// Token: 0x060033AB RID: 13227 RVA: 0x000DE7BC File Offset: 0x000DC9BC
		private void DoEnableAnimation(GameObject go)
		{
			if (go == null)
			{
				return;
			}
			if (go.GetComponent<Animation>() == null)
			{
				this.LogError("Missing animation component!");
				return;
			}
			this.anim = go.GetComponent<Animation>()[this.animName.Value];
			if (this.anim != null)
			{
				this.anim.enabled = this.enable.Value;
			}
		}

		// Token: 0x060033AC RID: 13228 RVA: 0x000DE838 File Offset: 0x000DCA38
		public override void OnExit()
		{
			if (this.resetOnExit.Value && this.anim != null)
			{
				this.anim.enabled = !this.enable.Value;
			}
		}

		// Token: 0x040021C6 RID: 8646
		[CheckForComponent(typeof(Animation))]
		[Tooltip("The GameObject playing the animation.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040021C7 RID: 8647
		[UIHint(UIHint.Animation)]
		[RequiredField]
		[Tooltip("The name of the animation to enable/disable.")]
		public FsmString animName;

		// Token: 0x040021C8 RID: 8648
		[RequiredField]
		[Tooltip("Set to True to enable, False to disable.")]
		public FsmBool enable;

		// Token: 0x040021C9 RID: 8649
		[Tooltip("Reset the initial enabled state when exiting the state.")]
		public FsmBool resetOnExit;

		// Token: 0x040021CA RID: 8650
		private AnimationState anim;
	}
}
