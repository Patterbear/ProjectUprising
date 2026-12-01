using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody2D
{
	// Token: 0x0200017D RID: 381
	[TaskDescription("Sets the is kinematic value of the Rigidbody2D. Returns Success.")]
	[TaskCategory("Basic/Rigidbody2D")]
	public class SetIsKinematic : Action
	{
		// Token: 0x060006BA RID: 1722 RVA: 0x00015588 File Offset: 0x00013788
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x000155CC File Offset: 0x000137CC
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning("Rigidbody2D is null");
				return TaskStatus.Failure;
			}
			this.rigidbody2D.isKinematic = this.isKinematic.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x00015610 File Offset: 0x00013810
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.isKinematic = false;
		}

		// Token: 0x04000555 RID: 1365
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000556 RID: 1366
		[Tooltip("The is kinematic value of the Rigidbody2D")]
		public SharedBool isKinematic;

		// Token: 0x04000557 RID: 1367
		private Rigidbody2D rigidbody2D;

		// Token: 0x04000558 RID: 1368
		private GameObject prevGameObject;
	}
}
