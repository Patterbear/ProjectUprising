using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x02000152 RID: 338
	[TaskCategory("Basic/Rigidbody")]
	[TaskDescription("Stores the position of the Rigidbody. Returns Success.")]
	public class GetPosition : Action
	{
		// Token: 0x0600060E RID: 1550 RVA: 0x0001395C File Offset: 0x00011B5C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x000139A0 File Offset: 0x00011BA0
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.position;
			return TaskStatus.Success;
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x000139E4 File Offset: 0x00011BE4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x040004AF RID: 1199
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004B0 RID: 1200
		[RequiredField]
		[Tooltip("The position of the Rigidbody")]
		public SharedVector3 storeValue;

		// Token: 0x040004B1 RID: 1201
		private Rigidbody rigidbody;

		// Token: 0x040004B2 RID: 1202
		private GameObject prevGameObject;
	}
}
