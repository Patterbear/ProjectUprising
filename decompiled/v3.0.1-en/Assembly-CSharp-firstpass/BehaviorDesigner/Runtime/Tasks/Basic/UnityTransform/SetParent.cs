using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001D2 RID: 466
	[TaskDescription("Sets the parent of the Transform. Returns Success.")]
	[TaskCategory("Basic/Transform")]
	public class SetParent : Action
	{
		// Token: 0x060007DF RID: 2015 RVA: 0x00018240 File Offset: 0x00016440
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00018284 File Offset: 0x00016484
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.targetTransform.parent = this.parent.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x000182C8 File Offset: 0x000164C8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.parent = null;
		}

		// Token: 0x0400064E RID: 1614
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400064F RID: 1615
		[Tooltip("The parent of the Transform")]
		public SharedTransform parent;

		// Token: 0x04000650 RID: 1616
		private Transform targetTransform;

		// Token: 0x04000651 RID: 1617
		private GameObject prevGameObject;
	}
}
