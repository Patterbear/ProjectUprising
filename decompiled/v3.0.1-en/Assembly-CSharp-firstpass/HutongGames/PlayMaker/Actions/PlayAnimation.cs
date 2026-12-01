using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000833 RID: 2099
	[ActionCategory(ActionCategory.Animation)]
	[Tooltip("Plays an Animation on a Game Object. You can add named animation clips to the object in the Unity editor, or with the Add Animation Clip action.")]
	public class PlayAnimation : FsmStateAction
	{
		// Token: 0x0600375E RID: 14174 RVA: 0x000EA968 File Offset: 0x000E8B68
		public override void Reset()
		{
			this.gameObject = null;
			this.animName = null;
			this.playMode = PlayMode.StopAll;
			this.blendTime = 0.3f;
			this.finishEvent = null;
			this.loopEvent = null;
			this.stopOnExit = false;
		}

		// Token: 0x0600375F RID: 14175 RVA: 0x000EA9B0 File Offset: 0x000E8BB0
		public override void OnEnter()
		{
			this.DoPlayAnimation();
		}

		// Token: 0x06003760 RID: 14176 RVA: 0x000EA9B8 File Offset: 0x000E8BB8
		private void DoPlayAnimation()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null || string.IsNullOrEmpty(this.animName.Value))
			{
				base.Finish();
				return;
			}
			if (string.IsNullOrEmpty(this.animName.Value))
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
			this.anim = ownerDefaultTarget.GetComponent<Animation>()[this.animName.Value];
			if (this.anim == null)
			{
				this.LogWarning("Missing animation: " + this.animName.Value);
				base.Finish();
				return;
			}
			float value = this.blendTime.Value;
			if (value < 0.001f)
			{
				ownerDefaultTarget.GetComponent<Animation>().Play(this.animName.Value, this.playMode);
			}
			else
			{
				ownerDefaultTarget.GetComponent<Animation>().CrossFade(this.animName.Value, value, this.playMode);
			}
			this.prevAnimtTime = this.anim.time;
		}

		// Token: 0x06003761 RID: 14177 RVA: 0x000EAB00 File Offset: 0x000E8D00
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

		// Token: 0x06003762 RID: 14178 RVA: 0x000EABE4 File Offset: 0x000E8DE4
		public override void OnExit()
		{
			if (this.stopOnExit)
			{
				this.StopAnimation();
			}
		}

		// Token: 0x06003763 RID: 14179 RVA: 0x000EABF8 File Offset: 0x000E8DF8
		private void StopAnimation()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget != null && ownerDefaultTarget.GetComponent<Animation>() != null)
			{
				ownerDefaultTarget.GetComponent<Animation>().Stop(this.animName.Value);
			}
		}

		// Token: 0x040025E7 RID: 9703
		[RequiredField]
		[CheckForComponent(typeof(Animation))]
		[Tooltip("Game Object to play the animation on.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040025E8 RID: 9704
		[UIHint(UIHint.Animation)]
		[Tooltip("The name of the animation to play.")]
		public FsmString animName;

		// Token: 0x040025E9 RID: 9705
		[Tooltip("How to treat previously playing animations.")]
		public PlayMode playMode;

		// Token: 0x040025EA RID: 9706
		[Tooltip("Time taken to blend to this animation.")]
		[HasFloatSlider(0f, 5f)]
		public FsmFloat blendTime;

		// Token: 0x040025EB RID: 9707
		[Tooltip("Event to send when the animation is finished playing. NOTE: Not sent with Loop or PingPong wrap modes!")]
		public FsmEvent finishEvent;

		// Token: 0x040025EC RID: 9708
		[Tooltip("Event to send when the animation loops. If you want to send this event to another FSM use Set Event Target. NOTE: This event is only sent with Loop and PingPong wrap modes.")]
		public FsmEvent loopEvent;

		// Token: 0x040025ED RID: 9709
		[Tooltip("Stop playing the animation when this state is exited.")]
		public bool stopOnExit;

		// Token: 0x040025EE RID: 9710
		private AnimationState anim;

		// Token: 0x040025EF RID: 9711
		private float prevAnimtTime;
	}
}
