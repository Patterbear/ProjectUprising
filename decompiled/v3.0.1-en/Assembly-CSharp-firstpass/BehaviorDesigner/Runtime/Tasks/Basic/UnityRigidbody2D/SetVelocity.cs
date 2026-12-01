using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody2D
{
	// Token: 0x0200017F RID: 383
	[TaskDescription("Sets the velocity of the Rigidbody2D. Returns Success.")]
	[TaskCategory("Basic/Rigidbody2D")]
	public class SetVelocity : Action
	{
		// Token: 0x060006C2 RID: 1730 RVA: 0x000156DC File Offset: 0x000138DC
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x00015720 File Offset: 0x00013920
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning("Rigidbody2D is null");
				return TaskStatus.Failure;
			}
			this.rigidbody2D.velocity = this.velocity.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x00015764 File Offset: 0x00013964
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.velocity = Vector2.zero;
		}

		// Token: 0x0400055D RID: 1373
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400055E RID: 1374
		[Tooltip("The velocity of the Rigidbody2D")]
		public SharedVector2 velocity;

		// Token: 0x0400055F RID: 1375
		private Rigidbody2D rigidbody2D;

		// Token: 0x04000560 RID: 1376
		private GameObject prevGameObject;
	}
}
