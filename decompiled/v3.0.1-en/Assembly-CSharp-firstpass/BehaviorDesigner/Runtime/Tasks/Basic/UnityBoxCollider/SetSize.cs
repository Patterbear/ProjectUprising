using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityBoxCollider
{
	// Token: 0x0200009F RID: 159
	[TaskDescription("Sets the size of the BoxCollider. Returns Success.")]
	[TaskCategory("Basic/BoxCollider")]
	public class SetSize : Action
	{
		// Token: 0x060003AB RID: 939 RVA: 0x0000D618 File Offset: 0x0000B818
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.boxCollider = defaultGameObject.GetComponent<BoxCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0000D65C File Offset: 0x0000B85C
		public override TaskStatus OnUpdate()
		{
			if (this.boxCollider == null)
			{
				Debug.LogWarning("BoxCollider is null");
				return TaskStatus.Failure;
			}
			this.boxCollider.size = this.size.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0000D6A0 File Offset: 0x0000B8A0
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.size = Vector3.zero;
		}

		// Token: 0x0400024B RID: 587
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400024C RID: 588
		[Tooltip("The size of the BoxCollider")]
		public SharedVector3 size;

		// Token: 0x0400024D RID: 589
		private BoxCollider boxCollider;

		// Token: 0x0400024E RID: 590
		private GameObject prevGameObject;
	}
}
