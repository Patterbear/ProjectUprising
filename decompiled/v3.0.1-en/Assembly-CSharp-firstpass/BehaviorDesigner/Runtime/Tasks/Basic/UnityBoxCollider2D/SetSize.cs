using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityBoxCollider2D
{
	// Token: 0x020000A1 RID: 161
	[TaskDescription("Sets the size of the BoxCollider2D. Returns Success.")]
	[TaskCategory("Basic/BoxCollider2D")]
	public class SetSize : Action
	{
		// Token: 0x060003B3 RID: 947 RVA: 0x0000D770 File Offset: 0x0000B970
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.boxCollider2D = defaultGameObject.GetComponent<BoxCollider2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0000D7B4 File Offset: 0x0000B9B4
		public override TaskStatus OnUpdate()
		{
			if (this.boxCollider2D == null)
			{
				Debug.LogWarning("BoxCollider2D is null");
				return TaskStatus.Failure;
			}
			this.boxCollider2D.size = this.size.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x0000D7F8 File Offset: 0x0000B9F8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.size = Vector2.zero;
		}

		// Token: 0x04000253 RID: 595
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000254 RID: 596
		[Tooltip("The size of the BoxCollider2D")]
		public SharedVector2 size;

		// Token: 0x04000255 RID: 597
		private BoxCollider2D boxCollider2D;

		// Token: 0x04000256 RID: 598
		private GameObject prevGameObject;
	}
}
