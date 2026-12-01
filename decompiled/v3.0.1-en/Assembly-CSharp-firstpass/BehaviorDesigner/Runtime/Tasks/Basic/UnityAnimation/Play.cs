using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimation
{
	// Token: 0x02000052 RID: 82
	[TaskCategory("Basic/Animation")]
	[TaskDescription("Plays animation without any blending. Returns Success.")]
	public class Play : Action
	{
		// Token: 0x06000278 RID: 632 RVA: 0x0000A17C File Offset: 0x0000837C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000A1C0 File Offset: 0x000083C0
		public override TaskStatus OnUpdate()
		{
			if (this.animation == null)
			{
				Debug.LogWarning("Animation is null");
				return TaskStatus.Failure;
			}
			if (string.IsNullOrEmpty(this.animationName.Value))
			{
				this.animation.Play();
			}
			else
			{
				this.animation.Play(this.animationName.Value, this.playMode);
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000A230 File Offset: 0x00008430
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.animationName.Value = string.Empty;
			this.playMode = PlayMode.StopSameLayer;
		}

		// Token: 0x04000107 RID: 263
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000108 RID: 264
		[Tooltip("The name of the animation")]
		public SharedString animationName;

		// Token: 0x04000109 RID: 265
		[Tooltip("The play mode of the animation")]
		public PlayMode playMode;

		// Token: 0x0400010A RID: 266
		private Animation animation;

		// Token: 0x0400010B RID: 267
		private GameObject prevGameObject;
	}
}
