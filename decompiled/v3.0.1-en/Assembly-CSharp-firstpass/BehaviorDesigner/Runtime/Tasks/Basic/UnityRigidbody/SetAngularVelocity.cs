using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x0200015B RID: 347
	[TaskCategory("Basic/Rigidbody")]
	[TaskDescription("Sets the angular velocity of the Rigidbody. Returns Success.")]
	public class SetAngularVelocity : Action
	{
		// Token: 0x06000632 RID: 1586 RVA: 0x00013F44 File Offset: 0x00012144
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00013F88 File Offset: 0x00012188
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.rigidbody.angularVelocity = this.angularVelocity.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00013FCC File Offset: 0x000121CC
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.angularVelocity = Vector3.zero;
		}

		// Token: 0x040004D1 RID: 1233
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004D2 RID: 1234
		[Tooltip("The angular velocity of the Rigidbody")]
		public SharedVector3 angularVelocity;

		// Token: 0x040004D3 RID: 1235
		private Rigidbody rigidbody;

		// Token: 0x040004D4 RID: 1236
		private GameObject prevGameObject;
	}
}
