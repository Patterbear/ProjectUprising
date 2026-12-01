using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x0200014F RID: 335
	[TaskCategory("Basic/Rigidbody")]
	[TaskDescription("Stores the freeze rotation value of the Rigidbody. Returns Success.")]
	public class GetFreezeRotation : Action
	{
		// Token: 0x06000602 RID: 1538 RVA: 0x00013760 File Offset: 0x00011960
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x000137A4 File Offset: 0x000119A4
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.freezeRotation;
			return TaskStatus.Success;
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x000137E8 File Offset: 0x000119E8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x040004A3 RID: 1187
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004A4 RID: 1188
		[RequiredField]
		[Tooltip("The freeze rotation value of the Rigidbody")]
		public SharedBool storeValue;

		// Token: 0x040004A5 RID: 1189
		private Rigidbody rigidbody;

		// Token: 0x040004A6 RID: 1190
		private GameObject prevGameObject;
	}
}
