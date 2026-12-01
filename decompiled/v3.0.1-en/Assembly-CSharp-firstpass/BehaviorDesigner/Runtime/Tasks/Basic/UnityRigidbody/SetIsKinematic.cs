using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x02000160 RID: 352
	[TaskCategory("Basic/Rigidbody")]
	[TaskDescription("Sets the is kinematic value of the Rigidbody. Returns Success.")]
	public class SetIsKinematic : Action
	{
		// Token: 0x06000646 RID: 1606 RVA: 0x00014280 File Offset: 0x00012480
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x000142C4 File Offset: 0x000124C4
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.rigidbody.isKinematic = this.isKinematic.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x00014308 File Offset: 0x00012508
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.isKinematic = false;
		}

		// Token: 0x040004E5 RID: 1253
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004E6 RID: 1254
		[Tooltip("The is kinematic value of the Rigidbody")]
		public SharedBool isKinematic;

		// Token: 0x040004E7 RID: 1255
		private Rigidbody rigidbody;

		// Token: 0x040004E8 RID: 1256
		private GameObject prevGameObject;
	}
}
