using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody2D
{
	// Token: 0x02000177 RID: 375
	[TaskCategory("Basic/Rigidbody")]
	[TaskDescription("Moves the Rigidbody to the specified position. Returns Success.")]
	public class MovePosition : Action
	{
		// Token: 0x060006A2 RID: 1698 RVA: 0x00015180 File Offset: 0x00013380
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x000151C4 File Offset: 0x000133C4
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.rigidbody2D.MovePosition(this.position.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x00015208 File Offset: 0x00013408
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.position = Vector2.zero;
		}

		// Token: 0x0400053D RID: 1341
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400053E RID: 1342
		[Tooltip("The new position of the Rigidbody")]
		public SharedVector2 position;

		// Token: 0x0400053F RID: 1343
		private Rigidbody2D rigidbody2D;

		// Token: 0x04000540 RID: 1344
		private GameObject prevGameObject;
	}
}
