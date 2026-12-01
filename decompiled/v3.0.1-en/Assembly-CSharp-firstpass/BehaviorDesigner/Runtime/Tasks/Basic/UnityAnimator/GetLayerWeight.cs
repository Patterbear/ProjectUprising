using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x02000061 RID: 97
	[TaskDescription("Stores the layer's weight. Returns Success.")]
	[TaskCategory("Basic/Animator")]
	public class GetLayerWeight : Action
	{
		// Token: 0x060002B4 RID: 692 RVA: 0x0000AC60 File Offset: 0x00008E60
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000ACA4 File Offset: 0x00008EA4
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.GetLayerWeight(this.index.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000ACF0 File Offset: 0x00008EF0
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.index = 0;
			this.storeValue = 0f;
		}

		// Token: 0x0400014B RID: 331
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400014C RID: 332
		[Tooltip("The index of the layer")]
		public SharedInt index;

		// Token: 0x0400014D RID: 333
		[Tooltip("The value of the float parameter")]
		[RequiredField]
		public SharedFloat storeValue;

		// Token: 0x0400014E RID: 334
		private Animator animator;

		// Token: 0x0400014F RID: 335
		private GameObject prevGameObject;
	}
}
