using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x0200014D RID: 333
	[TaskDescription("Stores the center of mass of the Rigidbody. Returns Success.")]
	[TaskCategory("Basic/Rigidbody")]
	public class GetCenterOfMass : Action
	{
		// Token: 0x060005FA RID: 1530 RVA: 0x00013608 File Offset: 0x00011808
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x0001364C File Offset: 0x0001184C
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.centerOfMass;
			return TaskStatus.Success;
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x00013690 File Offset: 0x00011890
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x0400049B RID: 1179
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400049C RID: 1180
		[Tooltip("The center of mass of the Rigidbody")]
		[RequiredField]
		public SharedVector3 storeValue;

		// Token: 0x0400049D RID: 1181
		private Rigidbody rigidbody;

		// Token: 0x0400049E RID: 1182
		private GameObject prevGameObject;
	}
}
