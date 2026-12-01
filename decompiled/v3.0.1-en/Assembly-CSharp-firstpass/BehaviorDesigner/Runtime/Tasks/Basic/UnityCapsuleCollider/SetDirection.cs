using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCapsuleCollider
{
	// Token: 0x020000A7 RID: 167
	[TaskCategory("Basic/CapsuleCollider")]
	[TaskDescription("Sets the direction of the CapsuleCollider. Returns Success.")]
	public class SetDirection : Action
	{
		// Token: 0x060003CB RID: 971 RVA: 0x0000DB74 File Offset: 0x0000BD74
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.capsuleCollider = defaultGameObject.GetComponent<CapsuleCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0000DBB8 File Offset: 0x0000BDB8
		public override TaskStatus OnUpdate()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning("CapsuleCollider is null");
				return TaskStatus.Failure;
			}
			this.capsuleCollider.direction = this.direction.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0000DBFC File Offset: 0x0000BDFC
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.direction = 0;
		}

		// Token: 0x0400026B RID: 619
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400026C RID: 620
		[Tooltip("The direction of the CapsuleCollider")]
		public SharedInt direction;

		// Token: 0x0400026D RID: 621
		private CapsuleCollider capsuleCollider;

		// Token: 0x0400026E RID: 622
		private GameObject prevGameObject;
	}
}
