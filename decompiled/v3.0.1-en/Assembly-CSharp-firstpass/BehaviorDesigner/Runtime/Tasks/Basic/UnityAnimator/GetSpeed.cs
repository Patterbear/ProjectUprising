using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x02000062 RID: 98
	[TaskCategory("Basic/Animator")]
	[TaskDescription("Stores the playback speed of the animator. 1 is normal playback speed. Returns Success.")]
	public class GetSpeed : Action
	{
		// Token: 0x060002B8 RID: 696 RVA: 0x0000AD20 File Offset: 0x00008F20
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000AD64 File Offset: 0x00008F64
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.speed;
			return TaskStatus.Success;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000ADA8 File Offset: 0x00008FA8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x04000150 RID: 336
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000151 RID: 337
		[RequiredField]
		[Tooltip("The playback speed of the Animator")]
		public SharedFloat storeValue;

		// Token: 0x04000152 RID: 338
		private Animator animator;

		// Token: 0x04000153 RID: 339
		private GameObject prevGameObject;
	}
}
