using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x02000154 RID: 340
	[TaskCategory("Basic/Rigidbody")]
	[TaskDescription("Stores the use gravity value of the Rigidbody. Returns Success.")]
	public class GetUseGravity : Action
	{
		// Token: 0x06000616 RID: 1558 RVA: 0x00013AB4 File Offset: 0x00011CB4
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00013AF8 File Offset: 0x00011CF8
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.useGravity;
			return TaskStatus.Success;
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00013B3C File Offset: 0x00011D3C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x040004B7 RID: 1207
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004B8 RID: 1208
		[Tooltip("The use gravity value of the Rigidbody")]
		[RequiredField]
		public SharedBool storeValue;

		// Token: 0x040004B9 RID: 1209
		private Rigidbody rigidbody;

		// Token: 0x040004BA RID: 1210
		private GameObject prevGameObject;
	}
}
