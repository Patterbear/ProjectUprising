using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x0200014A RID: 330
	[TaskDescription("Applies a torque to the rigidbody. Returns Success.")]
	[TaskCategory("Basic/Rigidbody")]
	public class AddTorque : Action
	{
		// Token: 0x060005EE RID: 1518 RVA: 0x000133FC File Offset: 0x000115FC
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x00013440 File Offset: 0x00011640
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.rigidbody.AddTorque(this.torque.Value, this.forceMode);
			return TaskStatus.Success;
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x00013488 File Offset: 0x00011688
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.torque = Vector3.zero;
			this.forceMode = ForceMode.Force;
		}

		// Token: 0x0400048E RID: 1166
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400048F RID: 1167
		[Tooltip("The amount of torque to apply")]
		public SharedVector3 torque;

		// Token: 0x04000490 RID: 1168
		[Tooltip("The type of torque")]
		public ForceMode forceMode;

		// Token: 0x04000491 RID: 1169
		private Rigidbody rigidbody;

		// Token: 0x04000492 RID: 1170
		private GameObject prevGameObject;
	}
}
