using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody2D
{
	// Token: 0x0200016B RID: 363
	[TaskDescription("Applies a torque to the Rigidbody2D. Returns Success.")]
	[TaskCategory("Basic/Rigidbody2D")]
	public class AddTorque : Action
	{
		// Token: 0x06000672 RID: 1650 RVA: 0x00014994 File Offset: 0x00012B94
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x000149D8 File Offset: 0x00012BD8
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning("Rigidbody2D is null");
				return TaskStatus.Failure;
			}
			this.rigidbody2D.AddTorque(this.torque.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00014A1C File Offset: 0x00012C1C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.torque = 0f;
		}

		// Token: 0x0400050F RID: 1295
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000510 RID: 1296
		[Tooltip("The amount of torque to apply")]
		public SharedFloat torque;

		// Token: 0x04000511 RID: 1297
		private Rigidbody2D rigidbody2D;

		// Token: 0x04000512 RID: 1298
		private GameObject prevGameObject;
	}
}
