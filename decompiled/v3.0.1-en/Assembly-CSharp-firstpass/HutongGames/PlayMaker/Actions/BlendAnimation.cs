using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000709 RID: 1801
	[ActionCategory(ActionCategory.Animation)]
	[Tooltip("Blends an Animation towards a Target Weight over a specified Time.\nOptionally sends an Event when finished.")]
	public class BlendAnimation : FsmStateAction
	{
		// Token: 0x060032B3 RID: 12979 RVA: 0x000DB5E4 File Offset: 0x000D97E4
		public override void Reset()
		{
			this.gameObject = null;
			this.animName = null;
			this.targetWeight = 1f;
			this.time = 0.3f;
			this.finishEvent = null;
		}

		// Token: 0x060032B4 RID: 12980 RVA: 0x000DB61C File Offset: 0x000D981C
		public override void OnEnter()
		{
			this.DoBlendAnimation((this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner);
		}

		// Token: 0x060032B5 RID: 12981 RVA: 0x000DB65C File Offset: 0x000D985C
		public override void OnUpdate()
		{
			if (DelayedEvent.WasSent(this.delayedFinishEvent))
			{
				base.Finish();
			}
		}

		// Token: 0x060032B6 RID: 12982 RVA: 0x000DB674 File Offset: 0x000D9874
		private void DoBlendAnimation(GameObject go)
		{
			if (go == null)
			{
				return;
			}
			if (go.GetComponent<Animation>() == null)
			{
				this.LogWarning("Missing Animation component on GameObject: " + go.name);
				base.Finish();
				return;
			}
			AnimationState animationState = go.GetComponent<Animation>()[this.animName.Value];
			if (animationState == null)
			{
				this.LogWarning("Missing animation: " + this.animName.Value);
				base.Finish();
				return;
			}
			float value = this.time.Value;
			go.GetComponent<Animation>().Blend(this.animName.Value, this.targetWeight.Value, value);
			if (this.finishEvent != null)
			{
				this.delayedFinishEvent = base.Fsm.DelayedEvent(this.finishEvent, animationState.length);
			}
			else
			{
				base.Finish();
			}
		}

		// Token: 0x040020D3 RID: 8403
		[RequiredField]
		[CheckForComponent(typeof(Animation))]
		[Tooltip("The GameObject to animate.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040020D4 RID: 8404
		[Tooltip("The name of the animation to blend.")]
		[UIHint(UIHint.Animation)]
		[RequiredField]
		public FsmString animName;

		// Token: 0x040020D5 RID: 8405
		[Tooltip("Target weight to blend to.")]
		[RequiredField]
		[HasFloatSlider(0f, 1f)]
		public FsmFloat targetWeight;

		// Token: 0x040020D6 RID: 8406
		[Tooltip("How long should the blend take.")]
		[HasFloatSlider(0f, 5f)]
		[RequiredField]
		public FsmFloat time;

		// Token: 0x040020D7 RID: 8407
		[Tooltip("Event to send when the blend has finished.")]
		public FsmEvent finishEvent;

		// Token: 0x040020D8 RID: 8408
		private DelayedEvent delayedFinishEvent;
	}
}
