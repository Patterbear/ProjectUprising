using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x0200014B RID: 331
	[TaskDescription("Stores the angular drag of the Rigidbody. Returns Success.")]
	[TaskCategory("Basic/Rigidbody")]
	public class GetAngularDrag : Action
	{
		// Token: 0x060005F2 RID: 1522 RVA: 0x000134B0 File Offset: 0x000116B0
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x000134F4 File Offset: 0x000116F4
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.angularDrag;
			return TaskStatus.Success;
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x00013538 File Offset: 0x00011738
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x04000493 RID: 1171
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000494 RID: 1172
		[Tooltip("The angular drag of the Rigidbody")]
		[RequiredField]
		public SharedFloat storeValue;

		// Token: 0x04000495 RID: 1173
		private Rigidbody rigidbody;

		// Token: 0x04000496 RID: 1174
		private GameObject prevGameObject;
	}
}
