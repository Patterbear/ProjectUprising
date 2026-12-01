using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x02000060 RID: 96
	[TaskCategory("Basic/Animator")]
	[TaskDescription("Stores the integer parameter on an animator. Returns Success.")]
	public class GetIntegerParameter : Action
	{
		// Token: 0x060002B0 RID: 688 RVA: 0x0000ABA0 File Offset: 0x00008DA0
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000ABE4 File Offset: 0x00008DE4
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.GetInteger(this.paramaterName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000AC30 File Offset: 0x00008E30
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.paramaterName = string.Empty;
			this.storeValue = 0;
		}

		// Token: 0x04000146 RID: 326
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000147 RID: 327
		[Tooltip("The name of the parameter")]
		public SharedString paramaterName;

		// Token: 0x04000148 RID: 328
		[Tooltip("The value of the integer parameter")]
		[RequiredField]
		public SharedInt storeValue;

		// Token: 0x04000149 RID: 329
		private Animator animator;

		// Token: 0x0400014A RID: 330
		private GameObject prevGameObject;
	}
}
