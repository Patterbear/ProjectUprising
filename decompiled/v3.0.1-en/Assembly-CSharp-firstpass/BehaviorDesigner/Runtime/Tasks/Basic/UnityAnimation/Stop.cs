using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimation
{
	// Token: 0x02000058 RID: 88
	[TaskDescription("Stops an animation. Stops all animations if animationName is blank. Returns Success.")]
	[TaskCategory("Basic/Animation")]
	public class Stop : Action
	{
		// Token: 0x06000290 RID: 656 RVA: 0x0000A5A8 File Offset: 0x000087A8
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000A5EC File Offset: 0x000087EC
		public override TaskStatus OnUpdate()
		{
			if (this.animation == null)
			{
				Debug.LogWarning("Animation is null");
				return TaskStatus.Failure;
			}
			if (string.IsNullOrEmpty(this.animationName.Value))
			{
				this.animation.Stop();
			}
			else
			{
				this.animation.Stop(this.animationName.Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0000A654 File Offset: 0x00008854
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.animationName = string.Empty;
		}

		// Token: 0x04000121 RID: 289
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000122 RID: 290
		[Tooltip("The name of the animation")]
		public SharedString animationName;

		// Token: 0x04000123 RID: 291
		private Animation animation;

		// Token: 0x04000124 RID: 292
		private GameObject prevGameObject;
	}
}
