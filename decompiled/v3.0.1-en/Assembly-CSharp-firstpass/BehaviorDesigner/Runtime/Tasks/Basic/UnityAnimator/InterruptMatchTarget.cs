using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x02000064 RID: 100
	[TaskCategory("Basic/Animator")]
	[TaskDescription("Interrupts the automatic target matching. Returns Success.")]
	public class InterruptMatchTarget : Action
	{
		// Token: 0x060002BF RID: 703 RVA: 0x0000AE1C File Offset: 0x0000901C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000AE60 File Offset: 0x00009060
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			this.animator.InterruptMatchTarget(this.completeMatch);
			return TaskStatus.Success;
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000AE94 File Offset: 0x00009094
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.completeMatch = true;
		}

		// Token: 0x04000156 RID: 342
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000157 RID: 343
		[Tooltip("CompleteMatch will make the gameobject match the target completely at the next frame")]
		public bool completeMatch = true;

		// Token: 0x04000158 RID: 344
		private Animator animator;

		// Token: 0x04000159 RID: 345
		private GameObject prevGameObject;
	}
}
