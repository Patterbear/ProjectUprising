using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityBoxCollider2D
{
	// Token: 0x020000A0 RID: 160
	[TaskDescription("Stores the size of the BoxCollider2D. Returns Success.")]
	[TaskCategory("Basic/BoxCollider2D")]
	public class GetSize : Action
	{
		// Token: 0x060003AF RID: 943 RVA: 0x0000D6C4 File Offset: 0x0000B8C4
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.boxCollider2D = defaultGameObject.GetComponent<BoxCollider2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0000D708 File Offset: 0x0000B908
		public override TaskStatus OnUpdate()
		{
			if (this.boxCollider2D == null)
			{
				Debug.LogWarning("BoxCollider2D is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.boxCollider2D.size;
			return TaskStatus.Success;
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0000D74C File Offset: 0x0000B94C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector2.zero;
		}

		// Token: 0x0400024F RID: 591
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000250 RID: 592
		[RequiredField]
		[Tooltip("The size of the BoxCollider2D")]
		public SharedVector2 storeValue;

		// Token: 0x04000251 RID: 593
		private BoxCollider2D boxCollider2D;

		// Token: 0x04000252 RID: 594
		private GameObject prevGameObject;
	}
}
