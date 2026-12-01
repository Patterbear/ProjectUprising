using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x02000148 RID: 328
	[TaskCategory("Basic/Rigidbody")]
	[TaskDescription("Applies a force to the rigidbody relative to its coordinate system. Returns Success.")]
	public class AddRelativeForce : Action
	{
		// Token: 0x060005E6 RID: 1510 RVA: 0x000132BC File Offset: 0x000114BC
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x00013300 File Offset: 0x00011500
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.rigidbody.AddRelativeForce(this.force.Value, this.forceMode);
			return TaskStatus.Success;
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x00013348 File Offset: 0x00011548
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.force = Vector3.zero;
			this.forceMode = ForceMode.Force;
		}

		// Token: 0x04000484 RID: 1156
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000485 RID: 1157
		[Tooltip("The amount of force to apply")]
		public SharedVector3 force;

		// Token: 0x04000486 RID: 1158
		[Tooltip("The type of force")]
		public ForceMode forceMode;

		// Token: 0x04000487 RID: 1159
		private Rigidbody rigidbody;

		// Token: 0x04000488 RID: 1160
		private GameObject prevGameObject;
	}
}
