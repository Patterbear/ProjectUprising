using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody2D
{
	// Token: 0x0200016A RID: 362
	[TaskCategory("Basic/Rigidbody2D")]
	[TaskDescription("Applies a force at the specified position to the Rigidbody2D. Returns Success.")]
	public class AddForceAtPosition : Action
	{
		// Token: 0x0600066E RID: 1646 RVA: 0x000148D0 File Offset: 0x00012AD0
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x00014914 File Offset: 0x00012B14
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning("Rigidbody2D is null");
				return TaskStatus.Failure;
			}
			this.rigidbody2D.AddForceAtPosition(this.force.Value, this.position.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x00014960 File Offset: 0x00012B60
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.force = Vector2.zero;
			this.position = Vector2.zero;
		}

		// Token: 0x0400050A RID: 1290
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400050B RID: 1291
		[Tooltip("The amount of force to apply")]
		public SharedVector2 force;

		// Token: 0x0400050C RID: 1292
		[Tooltip("The position of the force")]
		public SharedVector2 position;

		// Token: 0x0400050D RID: 1293
		private Rigidbody2D rigidbody2D;

		// Token: 0x0400050E RID: 1294
		private GameObject prevGameObject;
	}
}
