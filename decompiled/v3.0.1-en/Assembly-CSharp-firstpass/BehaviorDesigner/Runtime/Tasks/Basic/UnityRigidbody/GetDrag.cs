using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x0200014E RID: 334
	[TaskDescription("Stores the drag of the Rigidbody. Returns Success.")]
	[TaskCategory("Basic/Rigidbody")]
	public class GetDrag : Action
	{
		// Token: 0x060005FE RID: 1534 RVA: 0x000136B4 File Offset: 0x000118B4
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x000136F8 File Offset: 0x000118F8
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.drag;
			return TaskStatus.Success;
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0001373C File Offset: 0x0001193C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x0400049F RID: 1183
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004A0 RID: 1184
		[Tooltip("The drag of the Rigidbody")]
		[RequiredField]
		public SharedFloat storeValue;

		// Token: 0x040004A1 RID: 1185
		private Rigidbody rigidbody;

		// Token: 0x040004A2 RID: 1186
		private GameObject prevGameObject;
	}
}
