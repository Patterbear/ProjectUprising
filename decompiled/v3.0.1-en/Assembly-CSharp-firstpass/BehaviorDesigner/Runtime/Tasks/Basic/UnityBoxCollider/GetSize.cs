using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityBoxCollider
{
	// Token: 0x0200009D RID: 157
	[TaskDescription("Stores the size of the BoxCollider. Returns Success.")]
	[TaskCategory("Basic/BoxCollider")]
	public class GetSize : Action
	{
		// Token: 0x060003A3 RID: 931 RVA: 0x0000D4C0 File Offset: 0x0000B6C0
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.boxCollider = defaultGameObject.GetComponent<BoxCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0000D504 File Offset: 0x0000B704
		public override TaskStatus OnUpdate()
		{
			if (this.boxCollider == null)
			{
				Debug.LogWarning("BoxCollider is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.boxCollider.size;
			return TaskStatus.Success;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0000D548 File Offset: 0x0000B748
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x04000243 RID: 579
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000244 RID: 580
		[RequiredField]
		[Tooltip("The size of the BoxCollider")]
		public SharedVector3 storeValue;

		// Token: 0x04000245 RID: 581
		private BoxCollider boxCollider;

		// Token: 0x04000246 RID: 582
		private GameObject prevGameObject;
	}
}
