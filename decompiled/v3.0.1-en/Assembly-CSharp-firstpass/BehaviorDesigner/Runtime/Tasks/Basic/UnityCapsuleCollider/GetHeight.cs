using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCapsuleCollider
{
	// Token: 0x020000A4 RID: 164
	[TaskCategory("Basic/CapsuleCollider")]
	[TaskDescription("Gets the height of the CapsuleCollider. Returns Success.")]
	public class GetHeight : Action
	{
		// Token: 0x060003BF RID: 959 RVA: 0x0000D970 File Offset: 0x0000BB70
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.capsuleCollider = defaultGameObject.GetComponent<CapsuleCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0000D9B4 File Offset: 0x0000BBB4
		public override TaskStatus OnUpdate()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning("CapsuleCollider is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.capsuleCollider.height;
			return TaskStatus.Success;
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x0000D9F8 File Offset: 0x0000BBF8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x0400025F RID: 607
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000260 RID: 608
		[RequiredField]
		[Tooltip("The height of the CapsuleCollider")]
		public SharedFloat storeValue;

		// Token: 0x04000261 RID: 609
		private CapsuleCollider capsuleCollider;

		// Token: 0x04000262 RID: 610
		private GameObject prevGameObject;
	}
}
