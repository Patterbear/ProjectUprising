using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x0200005E RID: 94
	[TaskDescription("Stores the float parameter on an animator. Returns Success.")]
	[TaskCategory("Basic/Animator")]
	public class GetFloatParameter : Action
	{
		// Token: 0x060002A8 RID: 680 RVA: 0x0000AA30 File Offset: 0x00008C30
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000AA74 File Offset: 0x00008C74
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.GetFloat(this.paramaterName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000AAC0 File Offset: 0x00008CC0
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.paramaterName = string.Empty;
			this.storeValue = 0f;
		}

		// Token: 0x0400013D RID: 317
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400013E RID: 318
		[Tooltip("The name of the parameter")]
		public SharedString paramaterName;

		// Token: 0x0400013F RID: 319
		[Tooltip("The value of the float parameter")]
		[RequiredField]
		public SharedFloat storeValue;

		// Token: 0x04000140 RID: 320
		private Animator animator;

		// Token: 0x04000141 RID: 321
		private GameObject prevGameObject;
	}
}
