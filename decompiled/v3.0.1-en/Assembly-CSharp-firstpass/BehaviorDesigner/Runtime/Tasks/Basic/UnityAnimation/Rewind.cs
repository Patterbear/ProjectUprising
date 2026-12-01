using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimation
{
	// Token: 0x02000054 RID: 84
	[TaskCategory("Basic/Animation")]
	[TaskDescription("Rewinds an animation. Rewinds all animations if animationName is blank. Returns Success.")]
	public class Rewind : Action
	{
		// Token: 0x06000280 RID: 640 RVA: 0x0000A31C File Offset: 0x0000851C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000A360 File Offset: 0x00008560
		public override TaskStatus OnUpdate()
		{
			if (this.animation == null)
			{
				Debug.LogWarning("Animation is null");
				return TaskStatus.Failure;
			}
			if (string.IsNullOrEmpty(this.animationName.Value))
			{
				this.animation.Rewind();
			}
			else
			{
				this.animation.Rewind(this.animationName.Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000A3C8 File Offset: 0x000085C8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.animationName.Value = string.Empty;
		}

		// Token: 0x04000112 RID: 274
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000113 RID: 275
		[Tooltip("The name of the animation")]
		public SharedString animationName;

		// Token: 0x04000114 RID: 276
		private Animation animation;

		// Token: 0x04000115 RID: 277
		private GameObject prevGameObject;
	}
}
