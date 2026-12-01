using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x02000071 RID: 113
	[TaskCategory("Basic/Animator")]
	[TaskDescription("Sets a trigger parameter to active or inactive. Returns Success.")]
	public class SetTrigger : Action
	{
		// Token: 0x060002F6 RID: 758 RVA: 0x0000B968 File Offset: 0x00009B68
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0000B9AC File Offset: 0x00009BAC
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			this.animator.SetTrigger(this.paramaterName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x0000B9F0 File Offset: 0x00009BF0
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.paramaterName.Value = string.Empty;
		}

		// Token: 0x040001A0 RID: 416
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001A1 RID: 417
		[Tooltip("The name of the parameter")]
		public SharedString paramaterName;

		// Token: 0x040001A2 RID: 418
		private Animator animator;

		// Token: 0x040001A3 RID: 419
		private GameObject prevGameObject;
	}
}
