using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x02000070 RID: 112
	[TaskCategory("Basic/Animator")]
	[TaskDescription("Sets the playback speed of the Animator. 1 is normal playback speed. Returns Success.")]
	public class SetSpeed : Action
	{
		// Token: 0x060002F2 RID: 754 RVA: 0x0000B8BC File Offset: 0x00009ABC
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0000B900 File Offset: 0x00009B00
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			this.animator.speed = this.speed.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0000B944 File Offset: 0x00009B44
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.speed = 0f;
		}

		// Token: 0x0400019C RID: 412
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400019D RID: 413
		[Tooltip("The playback speed of the Animator")]
		public SharedFloat speed;

		// Token: 0x0400019E RID: 414
		private Animator animator;

		// Token: 0x0400019F RID: 415
		private GameObject prevGameObject;
	}
}
