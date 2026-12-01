using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001CF RID: 463
	[TaskCategory("Basic/Transform")]
	[TaskDescription("Sets the local position of the Transform. Returns Success.")]
	public class SetLocalPosition : Action
	{
		// Token: 0x060007D3 RID: 2003 RVA: 0x0001803C File Offset: 0x0001623C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x00018080 File Offset: 0x00016280
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.targetTransform.localPosition = this.localPosition.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x000180C4 File Offset: 0x000162C4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.localPosition = Vector3.zero;
		}

		// Token: 0x04000642 RID: 1602
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000643 RID: 1603
		[Tooltip("The local position of the Transform")]
		public SharedVector3 localPosition;

		// Token: 0x04000644 RID: 1604
		private Transform targetTransform;

		// Token: 0x04000645 RID: 1605
		private GameObject prevGameObject;
	}
}
