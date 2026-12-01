using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCapsuleCollider
{
	// Token: 0x020000A2 RID: 162
	[TaskCategory("Basic/CapsuleCollider")]
	[TaskDescription("Stores the center of the CapsuleCollider. Returns Success.")]
	public class GetCenter : Action
	{
		// Token: 0x060003B7 RID: 951 RVA: 0x0000D81C File Offset: 0x0000BA1C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.capsuleCollider = defaultGameObject.GetComponent<CapsuleCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x0000D860 File Offset: 0x0000BA60
		public override TaskStatus OnUpdate()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning("CapsuleCollider is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.capsuleCollider.center;
			return TaskStatus.Success;
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0000D8A4 File Offset: 0x0000BAA4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x04000257 RID: 599
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000258 RID: 600
		[RequiredField]
		[Tooltip("The center of the CapsuleCollider")]
		public SharedVector3 storeValue;

		// Token: 0x04000259 RID: 601
		private CapsuleCollider capsuleCollider;

		// Token: 0x0400025A RID: 602
		private GameObject prevGameObject;
	}
}
