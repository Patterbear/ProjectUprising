using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001C3 RID: 451
	[TaskCategory("Basic/Transform")]
	[TaskDescription("Stores the parent of the Transform. Returns Success.")]
	public class GetParent : Action
	{
		// Token: 0x060007A3 RID: 1955 RVA: 0x000177E0 File Offset: 0x000159E0
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x00017824 File Offset: 0x00015A24
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.parent;
			return TaskStatus.Success;
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x00017868 File Offset: 0x00015A68
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = null;
		}

		// Token: 0x0400060E RID: 1550
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400060F RID: 1551
		[RequiredField]
		[Tooltip("The parent of the Transform")]
		public SharedTransform storeValue;

		// Token: 0x04000610 RID: 1552
		private Transform targetTransform;

		// Token: 0x04000611 RID: 1553
		private GameObject prevGameObject;
	}
}
