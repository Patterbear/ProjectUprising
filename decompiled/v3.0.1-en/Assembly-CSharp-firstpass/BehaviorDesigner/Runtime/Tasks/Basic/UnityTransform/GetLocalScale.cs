using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001C2 RID: 450
	[TaskDescription("Stores the local scale of the Transform. Returns Success.")]
	[TaskCategory("Basic/Transform")]
	public class GetLocalScale : Action
	{
		// Token: 0x0600079F RID: 1951 RVA: 0x00017734 File Offset: 0x00015934
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x00017778 File Offset: 0x00015978
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.localScale;
			return TaskStatus.Success;
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x000177BC File Offset: 0x000159BC
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x0400060A RID: 1546
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400060B RID: 1547
		[Tooltip("The local scale of the Transform")]
		[RequiredField]
		public SharedVector3 storeValue;

		// Token: 0x0400060C RID: 1548
		private Transform targetTransform;

		// Token: 0x0400060D RID: 1549
		private GameObject prevGameObject;
	}
}
