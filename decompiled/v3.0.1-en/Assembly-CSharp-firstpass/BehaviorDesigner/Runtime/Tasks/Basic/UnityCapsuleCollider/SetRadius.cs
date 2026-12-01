using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCapsuleCollider
{
	// Token: 0x020000A9 RID: 169
	[TaskCategory("Basic/CapsuleCollider")]
	[TaskDescription("Sets the radius of the CapsuleCollider. Returns Success.")]
	public class SetRadius : Action
	{
		// Token: 0x060003D3 RID: 979 RVA: 0x0000DCC8 File Offset: 0x0000BEC8
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.capsuleCollider = defaultGameObject.GetComponent<CapsuleCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x0000DD0C File Offset: 0x0000BF0C
		public override TaskStatus OnUpdate()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning("CapsuleCollider is null");
				return TaskStatus.Failure;
			}
			this.capsuleCollider.radius = this.radius.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0000DD50 File Offset: 0x0000BF50
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.radius = 0f;
		}

		// Token: 0x04000273 RID: 627
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000274 RID: 628
		[Tooltip("The radius of the CapsuleCollider")]
		public SharedFloat radius;

		// Token: 0x04000275 RID: 629
		private CapsuleCollider capsuleCollider;

		// Token: 0x04000276 RID: 630
		private GameObject prevGameObject;
	}
}
