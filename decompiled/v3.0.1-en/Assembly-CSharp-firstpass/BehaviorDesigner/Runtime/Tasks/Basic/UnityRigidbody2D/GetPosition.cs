using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody2D
{
	// Token: 0x02000172 RID: 370
	[TaskCategory("Basic/Rigidbody2D")]
	[TaskDescription("Stores the position of the Rigidbody2D. Returns Success.")]
	public class GetPosition : Action
	{
		// Token: 0x0600068E RID: 1678 RVA: 0x00014E44 File Offset: 0x00013044
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00014E88 File Offset: 0x00013088
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning("Rigidbody2D is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.position;
			return TaskStatus.Success;
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x00014ECC File Offset: 0x000130CC
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector2.zero;
		}

		// Token: 0x0400052B RID: 1323
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400052C RID: 1324
		[RequiredField]
		[Tooltip("The velocity of the Rigidbody2D")]
		public SharedVector2 storeValue;

		// Token: 0x0400052D RID: 1325
		private Rigidbody2D rigidbody2D;

		// Token: 0x0400052E RID: 1326
		private GameObject prevGameObject;
	}
}
