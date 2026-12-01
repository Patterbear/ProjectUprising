using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimation
{
	// Token: 0x02000055 RID: 85
	[TaskCategory("Basic/Animation")]
	[TaskDescription("Samples animations at the current state. Returns Success.")]
	public class Sample : Action
	{
		// Token: 0x06000284 RID: 644 RVA: 0x0000A3EC File Offset: 0x000085EC
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000A430 File Offset: 0x00008630
		public override TaskStatus OnUpdate()
		{
			if (this.animation == null)
			{
				Debug.LogWarning("Animation is null");
				return TaskStatus.Failure;
			}
			this.animation.Sample();
			return TaskStatus.Success;
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000A45C File Offset: 0x0000865C
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x04000116 RID: 278
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000117 RID: 279
		private Animation animation;

		// Token: 0x04000118 RID: 280
		private GameObject prevGameObject;
	}
}
