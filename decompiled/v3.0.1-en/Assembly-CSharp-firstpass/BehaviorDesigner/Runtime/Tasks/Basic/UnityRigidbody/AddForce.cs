using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x02000146 RID: 326
	[TaskCategory("Basic/Rigidbody")]
	[RequiredComponent(typeof(Rigidbody))]
	[TaskDescription("Applies a force to the rigidbody. Returns Success.")]
	public class AddForce : Action
	{
		// Token: 0x060005DE RID: 1502 RVA: 0x00013120 File Offset: 0x00011320
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00013164 File Offset: 0x00011364
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.rigidbody.AddForce(this.force.Value, this.forceMode);
			return TaskStatus.Success;
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x000131AC File Offset: 0x000113AC
		public override void OnReset()
		{
			this.targetGameObject = null;
			if (this.force != null)
			{
				this.force.Value = Vector3.zero;
			}
			this.forceMode = ForceMode.Force;
		}

		// Token: 0x04000479 RID: 1145
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400047A RID: 1146
		[Tooltip("The amount of force to apply")]
		public SharedVector3 force;

		// Token: 0x0400047B RID: 1147
		[Tooltip("The type of force")]
		public ForceMode forceMode;

		// Token: 0x0400047C RID: 1148
		private Rigidbody rigidbody;

		// Token: 0x0400047D RID: 1149
		private GameObject prevGameObject;
	}
}
