using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x0200015C RID: 348
	[TaskDescription("Sets the center of mass of the Rigidbody. Returns Success.")]
	[TaskCategory("Basic/Rigidbody")]
	public class SetCenterOfMass : Action
	{
		// Token: 0x06000636 RID: 1590 RVA: 0x00013FF0 File Offset: 0x000121F0
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x00014034 File Offset: 0x00012234
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.rigidbody.centerOfMass = this.centerOfMass.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x00014078 File Offset: 0x00012278
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.centerOfMass = Vector3.zero;
		}

		// Token: 0x040004D5 RID: 1237
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004D6 RID: 1238
		[Tooltip("The center of mass of the Rigidbody")]
		public SharedVector3 centerOfMass;

		// Token: 0x040004D7 RID: 1239
		private Rigidbody rigidbody;

		// Token: 0x040004D8 RID: 1240
		private GameObject prevGameObject;
	}
}
