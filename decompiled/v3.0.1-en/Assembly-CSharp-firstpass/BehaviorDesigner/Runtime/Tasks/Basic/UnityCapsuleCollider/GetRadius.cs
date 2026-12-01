using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCapsuleCollider
{
	// Token: 0x020000A5 RID: 165
	[TaskCategory("Basic/CapsuleCollider")]
	[TaskDescription("Stores the radius of the CapsuleCollider. Returns Success.")]
	public class GetRadius : Action
	{
		// Token: 0x060003C3 RID: 963 RVA: 0x0000DA1C File Offset: 0x0000BC1C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.capsuleCollider = defaultGameObject.GetComponent<CapsuleCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x0000DA60 File Offset: 0x0000BC60
		public override TaskStatus OnUpdate()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning("CapsuleCollider is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.capsuleCollider.radius;
			return TaskStatus.Success;
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x0000DAA4 File Offset: 0x0000BCA4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x04000263 RID: 611
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000264 RID: 612
		[RequiredField]
		[Tooltip("The radius of the CapsuleCollider")]
		public SharedFloat storeValue;

		// Token: 0x04000265 RID: 613
		private CapsuleCollider capsuleCollider;

		// Token: 0x04000266 RID: 614
		private GameObject prevGameObject;
	}
}
