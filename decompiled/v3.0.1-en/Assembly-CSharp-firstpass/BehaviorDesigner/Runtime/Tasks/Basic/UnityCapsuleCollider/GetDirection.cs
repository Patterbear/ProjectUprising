using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCapsuleCollider
{
	// Token: 0x020000A3 RID: 163
	[TaskCategory("Basic/CapsuleCollider")]
	[TaskDescription("Stores the direction of the CapsuleCollider. Returns Success.")]
	public class GetDirection : Action
	{
		// Token: 0x060003BB RID: 955 RVA: 0x0000D8C8 File Offset: 0x0000BAC8
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.capsuleCollider = defaultGameObject.GetComponent<CapsuleCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060003BC RID: 956 RVA: 0x0000D90C File Offset: 0x0000BB0C
		public override TaskStatus OnUpdate()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning("CapsuleCollider is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.capsuleCollider.direction;
			return TaskStatus.Success;
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0000D950 File Offset: 0x0000BB50
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0;
		}

		// Token: 0x0400025B RID: 603
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400025C RID: 604
		[Tooltip("The direction of the CapsuleCollider")]
		[RequiredField]
		public SharedInt storeValue;

		// Token: 0x0400025D RID: 605
		private CapsuleCollider capsuleCollider;

		// Token: 0x0400025E RID: 606
		private GameObject prevGameObject;
	}
}
