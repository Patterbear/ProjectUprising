using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody2D
{
	// Token: 0x02000170 RID: 368
	[TaskCategory("Basic/Rigidbody2D")]
	[TaskDescription("Stores the is kinematic value of the Rigidbody2D. Returns Success.")]
	public class GetIsKinematic : Action
	{
		// Token: 0x06000686 RID: 1670 RVA: 0x00014CF0 File Offset: 0x00012EF0
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x00014D34 File Offset: 0x00012F34
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning("Rigidbody2D is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.isKinematic;
			return TaskStatus.Success;
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x00014D78 File Offset: 0x00012F78
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x04000523 RID: 1315
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000524 RID: 1316
		[RequiredField]
		[Tooltip("The is kinematic value of the Rigidbody2D")]
		public SharedBool storeValue;

		// Token: 0x04000525 RID: 1317
		private Rigidbody2D rigidbody2D;

		// Token: 0x04000526 RID: 1318
		private GameObject prevGameObject;
	}
}
