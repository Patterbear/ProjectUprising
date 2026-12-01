using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001C5 RID: 453
	[TaskDescription("Stores the right vector of the Transform. Returns Success.")]
	[TaskCategory("Basic/Transform")]
	public class GetRightVector : Action
	{
		// Token: 0x060007AB RID: 1963 RVA: 0x0001792C File Offset: 0x00015B2C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x00017970 File Offset: 0x00015B70
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.right;
			return TaskStatus.Success;
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x000179B4 File Offset: 0x00015BB4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x04000616 RID: 1558
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000617 RID: 1559
		[RequiredField]
		[Tooltip("The position of the Transform")]
		public SharedVector3 storeValue;

		// Token: 0x04000618 RID: 1560
		private Transform targetTransform;

		// Token: 0x04000619 RID: 1561
		private GameObject prevGameObject;
	}
}
