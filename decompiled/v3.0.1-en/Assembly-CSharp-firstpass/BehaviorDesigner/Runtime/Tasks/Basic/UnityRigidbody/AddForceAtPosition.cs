using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x02000147 RID: 327
	[TaskCategory("Basic/Rigidbody")]
	[TaskDescription("Applies a force at the specified position to the rigidbody. Returns Success.")]
	public class AddForceAtPosition : Action
	{
		// Token: 0x060005E2 RID: 1506 RVA: 0x000131E0 File Offset: 0x000113E0
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00013224 File Offset: 0x00011424
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.rigidbody.AddForceAtPosition(this.force.Value, this.position.Value, this.forceMode);
			return TaskStatus.Success;
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00013278 File Offset: 0x00011478
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.force = Vector3.zero;
			this.position = Vector3.zero;
			this.forceMode = ForceMode.Force;
		}

		// Token: 0x0400047E RID: 1150
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400047F RID: 1151
		[Tooltip("The amount of force to apply")]
		public SharedVector3 force;

		// Token: 0x04000480 RID: 1152
		[Tooltip("The position of the force")]
		public SharedVector3 position;

		// Token: 0x04000481 RID: 1153
		[Tooltip("The type of force")]
		public ForceMode forceMode;

		// Token: 0x04000482 RID: 1154
		private Rigidbody rigidbody;

		// Token: 0x04000483 RID: 1155
		private GameObject prevGameObject;
	}
}
