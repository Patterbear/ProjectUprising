using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCapsuleCollider
{
	// Token: 0x020000A8 RID: 168
	[TaskDescription("Sets the height of the CapsuleCollider. Returns Success.")]
	[TaskCategory("Basic/CapsuleCollider")]
	public class SetHeight : Action
	{
		// Token: 0x060003CF RID: 975 RVA: 0x0000DC1C File Offset: 0x0000BE1C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.capsuleCollider = defaultGameObject.GetComponent<CapsuleCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0000DC60 File Offset: 0x0000BE60
		public override TaskStatus OnUpdate()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning("CapsuleCollider is null");
				return TaskStatus.Failure;
			}
			this.capsuleCollider.height = this.direction.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0000DCA4 File Offset: 0x0000BEA4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.direction = 0f;
		}

		// Token: 0x0400026F RID: 623
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000270 RID: 624
		[Tooltip("The height of the CapsuleCollider")]
		public SharedFloat direction;

		// Token: 0x04000271 RID: 625
		private CapsuleCollider capsuleCollider;

		// Token: 0x04000272 RID: 626
		private GameObject prevGameObject;
	}
}
