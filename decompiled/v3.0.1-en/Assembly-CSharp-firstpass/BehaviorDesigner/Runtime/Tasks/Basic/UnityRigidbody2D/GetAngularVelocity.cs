using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody2D
{
	// Token: 0x0200016D RID: 365
	[TaskCategory("Basic/Rigidbody2D")]
	[TaskDescription("Stores the angular velocity of the Rigidbody2D. Returns Success.")]
	public class GetAngularVelocity : Action
	{
		// Token: 0x0600067A RID: 1658 RVA: 0x00014AEC File Offset: 0x00012CEC
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x00014B30 File Offset: 0x00012D30
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning("Rigidbody2D is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.angularVelocity;
			return TaskStatus.Success;
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x00014B74 File Offset: 0x00012D74
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x04000517 RID: 1303
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000518 RID: 1304
		[RequiredField]
		[Tooltip("The angular velocity of the Rigidbody2D")]
		public SharedFloat storeValue;

		// Token: 0x04000519 RID: 1305
		private Rigidbody2D rigidbody2D;

		// Token: 0x0400051A RID: 1306
		private GameObject prevGameObject;
	}
}
