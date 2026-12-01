using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody2D
{
	// Token: 0x02000178 RID: 376
	[TaskDescription("Rotates the Rigidbody to the specified rotation. Returns Success.")]
	[TaskCategory("Basic/Rigidbody")]
	public class MoveRotation : Action
	{
		// Token: 0x060006A6 RID: 1702 RVA: 0x0001522C File Offset: 0x0001342C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00015270 File Offset: 0x00013470
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.rigidbody2D.MoveRotation(this.rotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x000152B4 File Offset: 0x000134B4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.rotation = 0f;
		}

		// Token: 0x04000541 RID: 1345
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000542 RID: 1346
		[Tooltip("The new rotation of the Rigidbody")]
		public SharedFloat rotation;

		// Token: 0x04000543 RID: 1347
		private Rigidbody2D rigidbody2D;

		// Token: 0x04000544 RID: 1348
		private GameObject prevGameObject;
	}
}
