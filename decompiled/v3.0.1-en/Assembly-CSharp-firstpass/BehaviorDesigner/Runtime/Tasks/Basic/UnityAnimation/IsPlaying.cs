using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimation
{
	// Token: 0x02000051 RID: 81
	[TaskDescription("Returns Success if the animation is currently playing.")]
	[TaskCategory("Basic/Animation")]
	public class IsPlaying : Conditional
	{
		// Token: 0x06000274 RID: 628 RVA: 0x0000A098 File Offset: 0x00008298
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000A0DC File Offset: 0x000082DC
		public override TaskStatus OnUpdate()
		{
			if (this.animation == null)
			{
				Debug.LogWarning("Animation is null");
				return TaskStatus.Failure;
			}
			if (string.IsNullOrEmpty(this.animationName.Value))
			{
				return (!this.animation.isPlaying) ? TaskStatus.Failure : TaskStatus.Success;
			}
			return (!this.animation.IsPlaying(this.animationName.Value)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000A158 File Offset: 0x00008358
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.animationName.Value = string.Empty;
		}

		// Token: 0x04000103 RID: 259
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000104 RID: 260
		[Tooltip("The name of the animation")]
		public SharedString animationName;

		// Token: 0x04000105 RID: 261
		private Animation animation;

		// Token: 0x04000106 RID: 262
		private GameObject prevGameObject;
	}
}
