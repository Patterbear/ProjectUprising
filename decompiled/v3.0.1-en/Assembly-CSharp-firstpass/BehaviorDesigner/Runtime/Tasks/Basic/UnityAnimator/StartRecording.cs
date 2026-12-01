using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x02000073 RID: 115
	[TaskCategory("Basic/Animator")]
	[TaskDescription("Sets the animator in recording mode. Returns Success.")]
	public class StartRecording : Action
	{
		// Token: 0x060002FE RID: 766 RVA: 0x0000BA98 File Offset: 0x00009C98
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000BADC File Offset: 0x00009CDC
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			this.animator.StartRecording(this.frameCount);
			return TaskStatus.Success;
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0000BB10 File Offset: 0x00009D10
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.frameCount = 0;
		}

		// Token: 0x040001A7 RID: 423
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001A8 RID: 424
		[Tooltip("The number of frames (updates) that will be recorded")]
		public int frameCount;

		// Token: 0x040001A9 RID: 425
		private Animator animator;

		// Token: 0x040001AA RID: 426
		private GameObject prevGameObject;
	}
}
