using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody2D
{
	// Token: 0x0200016F RID: 367
	[TaskCategory("Basic/Rigidbody2D")]
	[TaskDescription("Stores the gravity scale of the Rigidbody2D. Returns Success.")]
	public class GetGravityScale : Action
	{
		// Token: 0x06000682 RID: 1666 RVA: 0x00014C44 File Offset: 0x00012E44
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00014C88 File Offset: 0x00012E88
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning("Rigidbody2D is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.gravityScale;
			return TaskStatus.Success;
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00014CCC File Offset: 0x00012ECC
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x0400051F RID: 1311
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000520 RID: 1312
		[RequiredField]
		[Tooltip("The gravity scale of the Rigidbody2D")]
		public SharedFloat storeValue;

		// Token: 0x04000521 RID: 1313
		private Rigidbody2D rigidbody2D;

		// Token: 0x04000522 RID: 1314
		private GameObject prevGameObject;
	}
}
