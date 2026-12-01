using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x02000074 RID: 116
	[TaskDescription("Stops the animator playback mode. Returns Success.")]
	[TaskCategory("Basic/Animator")]
	public class StopPlayback : Action
	{
		// Token: 0x06000302 RID: 770 RVA: 0x0000BB28 File Offset: 0x00009D28
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000BB6C File Offset: 0x00009D6C
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			this.animator.StopPlayback();
			return TaskStatus.Success;
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000BB98 File Offset: 0x00009D98
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040001AB RID: 427
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001AC RID: 428
		private Animator animator;

		// Token: 0x040001AD RID: 429
		private GameObject prevGameObject;
	}
}
