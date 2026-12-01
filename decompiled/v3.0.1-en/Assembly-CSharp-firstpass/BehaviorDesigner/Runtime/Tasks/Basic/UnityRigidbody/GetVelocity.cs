using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x02000155 RID: 341
	[TaskDescription("Stores the velocity of the Rigidbody. Returns Success.")]
	[TaskCategory("Basic/Rigidbody")]
	public class GetVelocity : Action
	{
		// Token: 0x0600061A RID: 1562 RVA: 0x00013B5C File Offset: 0x00011D5C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00013BA0 File Offset: 0x00011DA0
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.velocity;
			return TaskStatus.Success;
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00013BE4 File Offset: 0x00011DE4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x040004BB RID: 1211
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004BC RID: 1212
		[Tooltip("The velocity of the Rigidbody")]
		[RequiredField]
		public SharedVector3 storeValue;

		// Token: 0x040004BD RID: 1213
		private Rigidbody rigidbody;

		// Token: 0x040004BE RID: 1214
		private GameObject prevGameObject;
	}
}
