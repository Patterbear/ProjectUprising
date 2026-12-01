using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody2D
{
	// Token: 0x0200017A RID: 378
	[TaskDescription("Sets the angular velocity of the Rigidbody2D. Returns Success.")]
	[TaskCategory("Basic/Rigidbody2D")]
	public class SetAngularVelocity : Action
	{
		// Token: 0x060006AE RID: 1710 RVA: 0x00015384 File Offset: 0x00013584
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x000153C8 File Offset: 0x000135C8
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning("Rigidbody2D is null");
				return TaskStatus.Failure;
			}
			this.rigidbody2D.angularVelocity = this.angularVelocity.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x0001540C File Offset: 0x0001360C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.angularVelocity = 0f;
		}

		// Token: 0x04000549 RID: 1353
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400054A RID: 1354
		[Tooltip("The angular velocity of the Rigidbody2D")]
		public SharedFloat angularVelocity;

		// Token: 0x0400054B RID: 1355
		private Rigidbody2D rigidbody2D;

		// Token: 0x0400054C RID: 1356
		private GameObject prevGameObject;
	}
}
