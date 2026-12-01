using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x0200005A RID: 90
	[TaskDescription("Stores if root motion is applied. Returns Success.")]
	[TaskCategory("Basic/Animator")]
	public class GetApplyRootMotion : Action
	{
		// Token: 0x06000298 RID: 664 RVA: 0x0000A76C File Offset: 0x0000896C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000A7B0 File Offset: 0x000089B0
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.applyRootMotion;
			return TaskStatus.Success;
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000A7F4 File Offset: 0x000089F4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x0400012C RID: 300
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400012D RID: 301
		[RequiredField]
		[Tooltip("Is root motion applied?")]
		public SharedBool storeValue;

		// Token: 0x0400012E RID: 302
		private Animator animator;

		// Token: 0x0400012F RID: 303
		private GameObject prevGameObject;
	}
}
