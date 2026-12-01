using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x02000153 RID: 339
	[TaskDescription("Stores the rotation of the Rigidbody. Returns Success.")]
	[TaskCategory("Basic/Rigidbody")]
	public class GetRotation : Action
	{
		// Token: 0x06000612 RID: 1554 RVA: 0x00013A08 File Offset: 0x00011C08
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x00013A4C File Offset: 0x00011C4C
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.rotation;
			return TaskStatus.Success;
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x00013A90 File Offset: 0x00011C90
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Quaternion.identity;
		}

		// Token: 0x040004B3 RID: 1203
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004B4 RID: 1204
		[RequiredField]
		[Tooltip("The rotation of the Rigidbody")]
		public SharedQuaternion storeValue;

		// Token: 0x040004B5 RID: 1205
		private Rigidbody rigidbody;

		// Token: 0x040004B6 RID: 1206
		private GameObject prevGameObject;
	}
}
