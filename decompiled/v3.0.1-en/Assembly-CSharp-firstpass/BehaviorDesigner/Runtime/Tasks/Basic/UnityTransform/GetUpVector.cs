using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001C7 RID: 455
	[TaskCategory("Basic/Transform")]
	[TaskDescription("Stores the up vector of the Transform. Returns Success.")]
	public class GetUpVector : Action
	{
		// Token: 0x060007B3 RID: 1971 RVA: 0x00017A84 File Offset: 0x00015C84
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x00017AC8 File Offset: 0x00015CC8
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.up;
			return TaskStatus.Success;
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00017B0C File Offset: 0x00015D0C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x0400061E RID: 1566
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400061F RID: 1567
		[Tooltip("The position of the Transform")]
		[RequiredField]
		public SharedVector3 storeValue;

		// Token: 0x04000620 RID: 1568
		private Transform targetTransform;

		// Token: 0x04000621 RID: 1569
		private GameObject prevGameObject;
	}
}
