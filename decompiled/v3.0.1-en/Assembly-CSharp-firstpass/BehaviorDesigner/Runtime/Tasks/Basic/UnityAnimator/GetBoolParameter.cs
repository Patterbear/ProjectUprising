using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x0200005B RID: 91
	[TaskCategory("Basic/Animator")]
	[TaskDescription("Stores the bool parameter on an animator. Returns Success.")]
	public class GetBoolParameter : Action
	{
		// Token: 0x0600029C RID: 668 RVA: 0x0000A814 File Offset: 0x00008A14
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000A858 File Offset: 0x00008A58
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.GetBool(this.paramaterName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000A8A4 File Offset: 0x00008AA4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.paramaterName = string.Empty;
			this.storeValue = false;
		}

		// Token: 0x04000130 RID: 304
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000131 RID: 305
		[Tooltip("The name of the parameter")]
		public SharedString paramaterName;

		// Token: 0x04000132 RID: 306
		[Tooltip("The value of the bool parameter")]
		[RequiredField]
		public SharedBool storeValue;

		// Token: 0x04000133 RID: 307
		private Animator animator;

		// Token: 0x04000134 RID: 308
		private GameObject prevGameObject;
	}
}
