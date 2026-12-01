using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody2D
{
	// Token: 0x0200016E RID: 366
	[TaskDescription("Stores the drag of the Rigidbody2D. Returns Success.")]
	[TaskCategory("Basic/Rigidbody2D")]
	public class GetDrag : Action
	{
		// Token: 0x0600067E RID: 1662 RVA: 0x00014B98 File Offset: 0x00012D98
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x00014BDC File Offset: 0x00012DDC
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning("Rigidbody2D is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.drag;
			return TaskStatus.Success;
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x00014C20 File Offset: 0x00012E20
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x0400051B RID: 1307
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400051C RID: 1308
		[Tooltip("The drag of the Rigidbody2D")]
		[RequiredField]
		public SharedFloat storeValue;

		// Token: 0x0400051D RID: 1309
		private Rigidbody2D rigidbody2D;

		// Token: 0x0400051E RID: 1310
		private GameObject prevGameObject;
	}
}
