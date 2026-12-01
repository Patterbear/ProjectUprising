using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x0200006E RID: 110
	[TaskCategory("Basic/Animator")]
	[TaskDescription("Sets the look at position. Returns Success.")]
	public class SetLookAtPosition : Action
	{
		// Token: 0x060002EA RID: 746 RVA: 0x0000B700 File Offset: 0x00009900
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0000B744 File Offset: 0x00009944
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			this.animator.SetLookAtPosition(this.position.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0000B788 File Offset: 0x00009988
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x04000190 RID: 400
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000191 RID: 401
		[Tooltip("The position to lookAt")]
		public SharedVector3 position;

		// Token: 0x04000192 RID: 402
		private Animator animator;

		// Token: 0x04000193 RID: 403
		private GameObject prevGameObject;
	}
}
