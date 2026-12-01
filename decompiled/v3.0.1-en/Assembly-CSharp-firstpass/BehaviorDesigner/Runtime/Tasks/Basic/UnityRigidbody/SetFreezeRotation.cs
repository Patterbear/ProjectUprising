using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x0200015F RID: 351
	[TaskDescription("Sets the freeze rotation value of the Rigidbody. Returns Success.")]
	[TaskCategory("Basic/Rigidbody")]
	public class SetFreezeRotation : Action
	{
		// Token: 0x06000642 RID: 1602 RVA: 0x000141D8 File Offset: 0x000123D8
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x0001421C File Offset: 0x0001241C
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.rigidbody.freezeRotation = this.freezeRotation.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00014260 File Offset: 0x00012460
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.freezeRotation = false;
		}

		// Token: 0x040004E1 RID: 1249
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004E2 RID: 1250
		[Tooltip("The freeze rotation value of the Rigidbody")]
		public SharedBool freezeRotation;

		// Token: 0x040004E3 RID: 1251
		private Rigidbody rigidbody;

		// Token: 0x040004E4 RID: 1252
		private GameObject prevGameObject;
	}
}
