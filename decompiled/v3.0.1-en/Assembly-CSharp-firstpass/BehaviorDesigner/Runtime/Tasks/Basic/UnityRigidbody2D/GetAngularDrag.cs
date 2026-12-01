using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody2D
{
	// Token: 0x0200016C RID: 364
	[TaskCategory("Basic/Rigidbody2D")]
	[TaskDescription("Stores the angular drag of the Rigidbody2D. Returns Success.")]
	public class GetAngularDrag : Action
	{
		// Token: 0x06000676 RID: 1654 RVA: 0x00014A40 File Offset: 0x00012C40
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x00014A84 File Offset: 0x00012C84
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning("Rigidbody2D is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.angularDrag;
			return TaskStatus.Success;
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x00014AC8 File Offset: 0x00012CC8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x04000513 RID: 1299
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000514 RID: 1300
		[RequiredField]
		[Tooltip("The angular drag of the Rigidbody2D")]
		public SharedFloat storeValue;

		// Token: 0x04000515 RID: 1301
		private Rigidbody2D rigidbody2D;

		// Token: 0x04000516 RID: 1302
		private GameObject prevGameObject;
	}
}
