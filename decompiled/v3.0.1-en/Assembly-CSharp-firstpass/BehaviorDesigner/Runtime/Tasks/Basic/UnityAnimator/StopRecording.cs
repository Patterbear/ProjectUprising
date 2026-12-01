using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x02000075 RID: 117
	[TaskDescription("Stops animator record mode. Returns Success.")]
	[TaskCategory("Basic/Animator")]
	public class StopRecording : Action
	{
		// Token: 0x06000306 RID: 774 RVA: 0x0000BBAC File Offset: 0x00009DAC
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0000BBF0 File Offset: 0x00009DF0
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			this.animator.StopRecording();
			return TaskStatus.Success;
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0000BC1C File Offset: 0x00009E1C
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040001AE RID: 430
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001AF RID: 431
		private Animator animator;

		// Token: 0x040001B0 RID: 432
		private GameObject prevGameObject;
	}
}
