using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody2D
{
	// Token: 0x02000179 RID: 377
	[TaskDescription("Sets the angular drag of the Rigidbody2D. Returns Success.")]
	[TaskCategory("Basic/Rigidbody2D")]
	public class SetAngularDrag : Action
	{
		// Token: 0x060006AA RID: 1706 RVA: 0x000152D8 File Offset: 0x000134D8
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x0001531C File Offset: 0x0001351C
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning("Rigidbody2D is null");
				return TaskStatus.Failure;
			}
			this.rigidbody2D.angularDrag = this.angularDrag.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x00015360 File Offset: 0x00013560
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.angularDrag = 0f;
		}

		// Token: 0x04000545 RID: 1349
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000546 RID: 1350
		[Tooltip("The angular drag of the Rigidbody2D")]
		public SharedFloat angularDrag;

		// Token: 0x04000547 RID: 1351
		private Rigidbody2D rigidbody2D;

		// Token: 0x04000548 RID: 1352
		private GameObject prevGameObject;
	}
}
