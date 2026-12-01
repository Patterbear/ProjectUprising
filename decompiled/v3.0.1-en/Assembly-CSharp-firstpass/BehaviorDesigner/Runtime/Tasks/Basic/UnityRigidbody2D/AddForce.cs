using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody2D
{
	// Token: 0x02000169 RID: 361
	[TaskCategory("Basic/Rigidbody2D")]
	[TaskDescription("Applies a force to the Rigidbody2D. Returns Success.")]
	public class AddForce : Action
	{
		// Token: 0x0600066A RID: 1642 RVA: 0x00014824 File Offset: 0x00012A24
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x00014868 File Offset: 0x00012A68
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning("Rigidbody2D is null");
				return TaskStatus.Failure;
			}
			this.rigidbody2D.AddForce(this.force.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x000148AC File Offset: 0x00012AAC
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.force = Vector2.zero;
		}

		// Token: 0x04000506 RID: 1286
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000507 RID: 1287
		[Tooltip("The amount of force to apply")]
		public SharedVector2 force;

		// Token: 0x04000508 RID: 1288
		private Rigidbody2D rigidbody2D;

		// Token: 0x04000509 RID: 1289
		private GameObject prevGameObject;
	}
}
