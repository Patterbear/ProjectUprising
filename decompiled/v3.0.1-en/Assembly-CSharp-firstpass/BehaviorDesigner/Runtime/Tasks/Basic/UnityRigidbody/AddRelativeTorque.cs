using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x02000149 RID: 329
	[TaskCategory("Basic/Rigidbody")]
	[TaskDescription("Applies a torque to the rigidbody relative to its coordinate system. Returns Success.")]
	public class AddRelativeTorque : Action
	{
		// Token: 0x060005EA RID: 1514 RVA: 0x00013370 File Offset: 0x00011570
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x000133B4 File Offset: 0x000115B4
		public override TaskStatus OnUpdate()
		{
			this.rigidbody.AddRelativeTorque(this.torque.Value, this.forceMode);
			return TaskStatus.Success;
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x000133D4 File Offset: 0x000115D4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.torque = Vector3.zero;
			this.forceMode = ForceMode.Force;
		}

		// Token: 0x04000489 RID: 1161
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400048A RID: 1162
		[Tooltip("The amount of torque to apply")]
		public SharedVector3 torque;

		// Token: 0x0400048B RID: 1163
		[Tooltip("The type of torque")]
		public ForceMode forceMode;

		// Token: 0x0400048C RID: 1164
		private Rigidbody rigidbody;

		// Token: 0x0400048D RID: 1165
		private GameObject prevGameObject;
	}
}
