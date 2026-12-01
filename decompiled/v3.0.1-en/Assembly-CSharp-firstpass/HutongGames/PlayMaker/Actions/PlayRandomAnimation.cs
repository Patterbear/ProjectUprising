using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000834 RID: 2100
	[ActionCategory(ActionCategory.Animation)]
	[Tooltip("Plays a Random Animation on a Game Object. You can set the relative weight of each animation to control how often they are selected.")]
	public class PlayRandomAnimation : FsmStateAction
	{
		// Token: 0x06003765 RID: 14181 RVA: 0x000EAC54 File Offset: 0x000E8E54
		public override void Reset()
		{
			this.gameObject = null;
			this.animations = new FsmString[0];
			this.weights = new FsmFloat[0];
			this.playMode = PlayMode.StopAll;
			this.blendTime = 0.3f;
			this.finishEvent = null;
			this.loopEvent = null;
			this.stopOnExit = false;
		}

		// Token: 0x06003766 RID: 14182 RVA: 0x000EACAC File Offset: 0x000E8EAC
		public override void OnEnter()
		{
			this.DoPlayRandomAnimation();
		}

		// Token: 0x06003767 RID: 14183 RVA: 0x000EACB4 File Offset: 0x000E8EB4
		private void DoPlayRandomAnimation()
		{
			if (this.animations.Length > 0)
			{
				int randomWeightedIndex = ActionHelpers.GetRandomWeightedIndex(this.weights);
				if (randomWeightedIndex != -1)
				{
					this.DoPlayAnimation(this.animations[randomWeightedIndex].Value);
				}
			}
		}

		// Token: 0x06003768 RID: 14184 RVA: 0x000EACF8 File Offset: 0x000E8EF8
		private void DoPlayAnimation(string animName)
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null || string.IsNullOrEmpty(animName))
			{
				base.Finish();
				return;
			}
			if (string.IsNullOrEmpty(animName))
			{
				this.LogWarning("Missing animName!");
				base.Finish();
				return;
			}
			if (ownerDefaultTarget.GetComponent<Animation>() == null)
			{
				this.LogWarning("Missing animation component!");
				base.Finish();
				return;
			}
			this.anim = ownerDefaultTarget.GetComponent<Animation>()[animName];
			if (this.anim == null)
			{
				this.LogWarning("Missing animation: " + animName);
				base.Finish();
				return;
			}
			float value = this.blendTime.Value;
			if (value < 0.001f)
			{
				ownerDefaultTarget.GetComponent<Animation>().Play(animName, this.playMode);
			}
			else
			{
				ownerDefaultTarget.GetComponent<Animation>().CrossFade(animName, value, this.playMode);
			}
			this.prevAnimtTime = this.anim.time;
		}

		// Token: 0x06003769 RID: 14185 RVA: 0x000EAE04 File Offset: 0x000E9004
		public override void OnUpdate()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null || this.anim == null)
			{
				return;
			}
			if (!this.anim.enabled || (this.anim.wrapMode == WrapMode.ClampForever && this.anim.time > this.anim.length))
			{
				base.Fsm.Event(this.finishEvent);
				base.Finish();
			}
			if (this.anim.wrapMode != WrapMode.ClampForever && this.anim.time > this.anim.length && this.prevAnimtTime < this.anim.length)
			{
				base.Fsm.Event(this.loopEvent);
			}
		}

		// Token: 0x0600376A RID: 14186 RVA: 0x000EAEE8 File Offset: 0x000E90E8
		public override void OnExit()
		{
			if (this.stopOnExit)
			{
				this.StopAnimation();
			}
		}

		// Token: 0x0600376B RID: 14187 RVA: 0x000EAEFC File Offset: 0x000E90FC
		private void StopAnimation()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget != null && ownerDefaultTarget.GetComponent<Animation>() != null)
			{
				ownerDefaultTarget.GetComponent<Animation>().Stop(this.anim.name);
			}
		}

		// Token: 0x040025F0 RID: 9712
		[RequiredField]
		[CheckForComponent(typeof(Animation))]
		[Tooltip("Game Object to play the animation on.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040025F1 RID: 9713
		[UIHint(UIHint.Animation)]
		[CompoundArray("Animations", "Animation", "Weight")]
		public FsmString[] animations;

		// Token: 0x040025F2 RID: 9714
		[HasFloatSlider(0f, 1f)]
		public FsmFloat[] weights;

		// Token: 0x040025F3 RID: 9715
		[Tooltip("How to treat previously playing animations.")]
		public PlayMode playMode;

		// Token: 0x040025F4 RID: 9716
		[HasFloatSlider(0f, 5f)]
		[Tooltip("Time taken to blend to this animation.")]
		public FsmFloat blendTime;

		// Token: 0x040025F5 RID: 9717
		[Tooltip("Event to send when the animation is finished playing. NOTE: Not sent with Loop or PingPong wrap modes!")]
		public FsmEvent finishEvent;

		// Token: 0x040025F6 RID: 9718
		[Tooltip("Event to send when the animation loops. If you want to send this event to another FSM use Set Event Target. NOTE: This event is only sent with Loop and PingPong wrap modes.")]
		public FsmEvent loopEvent;

		// Token: 0x040025F7 RID: 9719
		[Tooltip("Stop playing the animation when this state is exited.")]
		public bool stopOnExit;

		// Token: 0x040025F8 RID: 9720
		private AnimationState anim;

		// Token: 0x040025F9 RID: 9721
		private float prevAnimtTime;
	}
}
