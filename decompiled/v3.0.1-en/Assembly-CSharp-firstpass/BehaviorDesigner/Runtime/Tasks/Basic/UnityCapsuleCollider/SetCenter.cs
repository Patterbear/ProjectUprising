using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCapsuleCollider
{
	// Token: 0x020000A6 RID: 166
	[TaskCategory("Basic/CapsuleCollider")]
	[TaskDescription("Sets the center of the CapsuleCollider. Returns Success.")]
	public class SetCenter : Action
	{
		// Token: 0x060003C7 RID: 967 RVA: 0x0000DAC8 File Offset: 0x0000BCC8
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.capsuleCollider = defaultGameObject.GetComponent<CapsuleCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0000DB0C File Offset: 0x0000BD0C
		public override TaskStatus OnUpdate()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning("CapsuleCollider is null");
				return TaskStatus.Failure;
			}
			this.capsuleCollider.center = this.center.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0000DB50 File Offset: 0x0000BD50
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.center = Vector3.zero;
		}

		// Token: 0x04000267 RID: 615
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000268 RID: 616
		[Tooltip("The center of the CapsuleCollider")]
		public SharedVector3 center;

		// Token: 0x04000269 RID: 617
		private CapsuleCollider capsuleCollider;

		// Token: 0x0400026A RID: 618
		private GameObject prevGameObject;
	}
}
