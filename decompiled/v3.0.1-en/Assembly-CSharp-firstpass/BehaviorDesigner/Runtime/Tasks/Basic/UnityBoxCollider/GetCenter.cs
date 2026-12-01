using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityBoxCollider
{
	// Token: 0x0200009C RID: 156
	[TaskDescription("Stores the center of the BoxCollider. Returns Success.")]
	[TaskCategory("Basic/BoxCollider")]
	public class GetCenter : Action
	{
		// Token: 0x0600039F RID: 927 RVA: 0x0000D414 File Offset: 0x0000B614
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.boxCollider = defaultGameObject.GetComponent<BoxCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0000D458 File Offset: 0x0000B658
		public override TaskStatus OnUpdate()
		{
			if (this.boxCollider == null)
			{
				Debug.LogWarning("BoxCollider is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.boxCollider.center;
			return TaskStatus.Success;
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0000D49C File Offset: 0x0000B69C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x0400023F RID: 575
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000240 RID: 576
		[RequiredField]
		[Tooltip("The center of the BoxCollider")]
		public SharedVector3 storeValue;

		// Token: 0x04000241 RID: 577
		private BoxCollider boxCollider;

		// Token: 0x04000242 RID: 578
		private GameObject prevGameObject;
	}
}
