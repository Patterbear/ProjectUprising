using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001C6 RID: 454
	[TaskCategory("Basic/Transform")]
	[TaskDescription("Stores the rotation of the Transform. Returns Success.")]
	public class GetRotation : Action
	{
		// Token: 0x060007AF RID: 1967 RVA: 0x000179D8 File Offset: 0x00015BD8
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x00017A1C File Offset: 0x00015C1C
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.rotation;
			return TaskStatus.Success;
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00017A60 File Offset: 0x00015C60
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Quaternion.identity;
		}

		// Token: 0x0400061A RID: 1562
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400061B RID: 1563
		[RequiredField]
		[Tooltip("The rotation of the Transform")]
		public SharedQuaternion storeValue;

		// Token: 0x0400061C RID: 1564
		private Transform targetTransform;

		// Token: 0x0400061D RID: 1565
		private GameObject prevGameObject;
	}
}
