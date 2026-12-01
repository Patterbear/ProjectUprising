using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody2D
{
	// Token: 0x0200017C RID: 380
	[TaskCategory("Basic/Rigidbody2D")]
	[TaskDescription("Sets the gravity scale of the Rigidbody2D. Returns Success.")]
	public class SetGravityScale : Action
	{
		// Token: 0x060006B6 RID: 1718 RVA: 0x000154DC File Offset: 0x000136DC
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x00015520 File Offset: 0x00013720
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning("Rigidbody2D is null");
				return TaskStatus.Failure;
			}
			this.rigidbody2D.gravityScale = this.gravityScale.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x00015564 File Offset: 0x00013764
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.gravityScale = 0f;
		}

		// Token: 0x04000551 RID: 1361
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000552 RID: 1362
		[Tooltip("The gravity scale of the Rigidbody2D")]
		public SharedFloat gravityScale;

		// Token: 0x04000553 RID: 1363
		private Rigidbody2D rigidbody2D;

		// Token: 0x04000554 RID: 1364
		private GameObject prevGameObject;
	}
}
