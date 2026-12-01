using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimation
{
	// Token: 0x02000057 RID: 87
	[TaskDescription("Sets the wrap mode to the specified value. Returns Success.")]
	[TaskCategory("Basic/Animation")]
	public class SetWrapMode : Action
	{
		// Token: 0x0600028C RID: 652 RVA: 0x0000A518 File Offset: 0x00008718
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000A55C File Offset: 0x0000875C
		public override TaskStatus OnUpdate()
		{
			if (this.animation == null)
			{
				Debug.LogWarning("Animation is null");
				return TaskStatus.Failure;
			}
			this.animation.wrapMode = this.wrapMode;
			return TaskStatus.Success;
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000A590 File Offset: 0x00008790
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.wrapMode = WrapMode.Default;
		}

		// Token: 0x0400011D RID: 285
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400011E RID: 286
		[Tooltip("How should time beyond the playback range of the clip be treated?")]
		public WrapMode wrapMode;

		// Token: 0x0400011F RID: 287
		private Animation animation;

		// Token: 0x04000120 RID: 288
		private GameObject prevGameObject;
	}
}
