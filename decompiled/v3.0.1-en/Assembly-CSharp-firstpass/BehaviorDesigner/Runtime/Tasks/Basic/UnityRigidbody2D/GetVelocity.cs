using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody2D
{
	// Token: 0x02000174 RID: 372
	[TaskCategory("Basic/Rigidbody2D")]
	[TaskDescription("Stores the velocity of the Rigidbody2D. Returns Success.")]
	public class GetVelocity : Action
	{
		// Token: 0x06000696 RID: 1686 RVA: 0x00014F9C File Offset: 0x0001319C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x00014FE0 File Offset: 0x000131E0
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning("Rigidbody2D is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.velocity;
			return TaskStatus.Success;
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x00015024 File Offset: 0x00013224
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector2.zero;
		}

		// Token: 0x04000533 RID: 1331
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000534 RID: 1332
		[RequiredField]
		[Tooltip("The velocity of the Rigidbody2D")]
		public SharedVector2 storeValue;

		// Token: 0x04000535 RID: 1333
		private Rigidbody2D rigidbody2D;

		// Token: 0x04000536 RID: 1334
		private GameObject prevGameObject;
	}
}
