using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody2D
{
	// Token: 0x02000173 RID: 371
	[TaskCategory("Basic/Rigidbody2D")]
	[TaskDescription("Stores the rotation of the Rigidbody2D. Returns Success.")]
	public class GetRotation : Action
	{
		// Token: 0x06000692 RID: 1682 RVA: 0x00014EF0 File Offset: 0x000130F0
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x00014F34 File Offset: 0x00013134
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning("Rigidbody2D is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.rotation;
			return TaskStatus.Success;
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x00014F78 File Offset: 0x00013178
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x0400052F RID: 1327
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000530 RID: 1328
		[RequiredField]
		[Tooltip("The rotation of the Rigidbody2D")]
		public SharedFloat storeValue;

		// Token: 0x04000531 RID: 1329
		private Rigidbody2D rigidbody2D;

		// Token: 0x04000532 RID: 1330
		private GameObject prevGameObject;
	}
}
