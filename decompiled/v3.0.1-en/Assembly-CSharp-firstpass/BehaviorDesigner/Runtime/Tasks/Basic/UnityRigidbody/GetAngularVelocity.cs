using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x0200014C RID: 332
	[TaskDescription("Stores the angular velocity of the Rigidbody. Returns Success.")]
	[TaskCategory("Basic/Rigidbody")]
	public class GetAngularVelocity : Action
	{
		// Token: 0x060005F6 RID: 1526 RVA: 0x0001355C File Offset: 0x0001175C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x000135A0 File Offset: 0x000117A0
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.angularVelocity;
			return TaskStatus.Success;
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x000135E4 File Offset: 0x000117E4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x04000497 RID: 1175
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000498 RID: 1176
		[RequiredField]
		[Tooltip("The angular velocity of the Rigidbody")]
		public SharedVector3 storeValue;

		// Token: 0x04000499 RID: 1177
		private Rigidbody rigidbody;

		// Token: 0x0400049A RID: 1178
		private GameObject prevGameObject;
	}
}
