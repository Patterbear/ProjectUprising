using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimation
{
	// Token: 0x0200004F RID: 79
	[TaskDescription("Cross fades an animation after previous animations has finished playing. Returns Success.")]
	[TaskCategory("Basic/Animation")]
	public class CrossFadeQueued : Action
	{
		// Token: 0x0600026C RID: 620 RVA: 0x00009F10 File Offset: 0x00008110
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00009F54 File Offset: 0x00008154
		public override TaskStatus OnUpdate()
		{
			if (this.animation == null)
			{
				Debug.LogWarning("Animation is null");
				return TaskStatus.Failure;
			}
			this.animation.CrossFadeQueued(this.animationName.Value, this.fadeLength, this.queue, this.playMode);
			return TaskStatus.Success;
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00009FA8 File Offset: 0x000081A8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.animationName.Value = string.Empty;
			this.fadeLength = 0.3f;
			this.queue = QueueMode.CompleteOthers;
			this.playMode = PlayMode.StopSameLayer;
		}

		// Token: 0x040000F8 RID: 248
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040000F9 RID: 249
		[Tooltip("The name of the animation")]
		public SharedString animationName;

		// Token: 0x040000FA RID: 250
		[Tooltip("The amount of time it takes to blend")]
		public float fadeLength = 0.3f;

		// Token: 0x040000FB RID: 251
		[Tooltip("Specifies when the animation should start playing")]
		public QueueMode queue;

		// Token: 0x040000FC RID: 252
		[Tooltip("The play mode of the animation")]
		public PlayMode playMode;

		// Token: 0x040000FD RID: 253
		private Animation animation;

		// Token: 0x040000FE RID: 254
		private GameObject prevGameObject;
	}
}
