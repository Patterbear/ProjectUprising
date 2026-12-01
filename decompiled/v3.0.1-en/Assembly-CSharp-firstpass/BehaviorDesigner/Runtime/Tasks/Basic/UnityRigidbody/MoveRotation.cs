using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x02000159 RID: 345
	[TaskCategory("Basic/Rigidbody")]
	[TaskDescription("Rotates the Rigidbody to the specified rotation. Returns Success.")]
	public class MoveRotation : Action
	{
		// Token: 0x0600062A RID: 1578 RVA: 0x00013DEC File Offset: 0x00011FEC
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x00013E30 File Offset: 0x00012030
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.rigidbody.MoveRotation(this.rotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00013E74 File Offset: 0x00012074
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.rotation = Quaternion.identity;
		}

		// Token: 0x040004C9 RID: 1225
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004CA RID: 1226
		[Tooltip("The new rotation of the Rigidbody")]
		public SharedQuaternion rotation;

		// Token: 0x040004CB RID: 1227
		private Rigidbody rigidbody;

		// Token: 0x040004CC RID: 1228
		private GameObject prevGameObject;
	}
}
