using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x0200006D RID: 109
	[TaskCategory("Basic/Animator")]
	[TaskDescription("Sets the layer's current weight. Returns Success.")]
	public class SetLayerWeight : Action
	{
		// Token: 0x060002E6 RID: 742 RVA: 0x0000B640 File Offset: 0x00009840
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000B684 File Offset: 0x00009884
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			this.animator.SetLayerWeight(this.index.Value, this.weight.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0000B6D0 File Offset: 0x000098D0
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.index = 0;
			this.weight = 0f;
		}

		// Token: 0x0400018B RID: 395
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400018C RID: 396
		[Tooltip("The layer's index")]
		public SharedInt index;

		// Token: 0x0400018D RID: 397
		[Tooltip("The weight of the layer")]
		public SharedFloat weight;

		// Token: 0x0400018E RID: 398
		private Animator animator;

		// Token: 0x0400018F RID: 399
		private GameObject prevGameObject;
	}
}
