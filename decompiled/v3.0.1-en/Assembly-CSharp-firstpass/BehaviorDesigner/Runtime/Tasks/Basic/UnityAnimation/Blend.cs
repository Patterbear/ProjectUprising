using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimation
{
	// Token: 0x0200004D RID: 77
	[TaskDescription("Blends the animation. Returns Success.")]
	[TaskCategory("Basic/Animation")]
	public class Blend : Action
	{
		// Token: 0x06000264 RID: 612 RVA: 0x00009D64 File Offset: 0x00007F64
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00009DA8 File Offset: 0x00007FA8
		public override TaskStatus OnUpdate()
		{
			if (this.animation == null)
			{
				Debug.LogWarning("Animation is null");
				return TaskStatus.Failure;
			}
			this.animation.Blend(this.animationName.Value, this.targetWeight, this.fadeLength);
			return TaskStatus.Success;
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00009DF8 File Offset: 0x00007FF8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.animationName = string.Empty;
			this.targetWeight = 1f;
			this.fadeLength = 0.3f;
		}

		// Token: 0x040000EC RID: 236
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040000ED RID: 237
		[Tooltip("The name of the animation")]
		public SharedString animationName;

		// Token: 0x040000EE RID: 238
		[Tooltip("The weight the animation should blend to")]
		public float targetWeight = 1f;

		// Token: 0x040000EF RID: 239
		[Tooltip("The amount of time it takes to blend")]
		public float fadeLength = 0.3f;

		// Token: 0x040000F0 RID: 240
		private Animation animation;

		// Token: 0x040000F1 RID: 241
		private GameObject prevGameObject;
	}
}
