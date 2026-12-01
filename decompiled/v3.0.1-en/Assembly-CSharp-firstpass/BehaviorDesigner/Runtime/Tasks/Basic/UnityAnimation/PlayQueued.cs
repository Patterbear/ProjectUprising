using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimation
{
	// Token: 0x02000053 RID: 83
	[TaskDescription("Plays an animation after previous animations has finished playing. Returns Success.")]
	[TaskCategory("Basic/Animation")]
	public class PlayQueued : Action
	{
		// Token: 0x0600027C RID: 636 RVA: 0x0000A258 File Offset: 0x00008458
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000A29C File Offset: 0x0000849C
		public override TaskStatus OnUpdate()
		{
			if (this.animation == null)
			{
				Debug.LogWarning("Animation is null");
				return TaskStatus.Failure;
			}
			this.animation.PlayQueued(this.animationName.Value, this.queue, this.playMode);
			return TaskStatus.Success;
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000A2EC File Offset: 0x000084EC
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.animationName.Value = string.Empty;
			this.queue = QueueMode.CompleteOthers;
			this.playMode = PlayMode.StopSameLayer;
		}

		// Token: 0x0400010C RID: 268
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400010D RID: 269
		[Tooltip("The name of the animation")]
		public SharedString animationName;

		// Token: 0x0400010E RID: 270
		[Tooltip("Specifies when the animation should start playing")]
		public QueueMode queue;

		// Token: 0x0400010F RID: 271
		[Tooltip("The play mode of the animation")]
		public PlayMode playMode;

		// Token: 0x04000110 RID: 272
		private Animation animation;

		// Token: 0x04000111 RID: 273
		private GameObject prevGameObject;
	}
}
