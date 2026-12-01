using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001D3 RID: 467
	[TaskDescription("Sets the position of the Transform. Returns Success.")]
	[TaskCategory("Basic/Transform")]
	public class SetPosition : Action
	{
		// Token: 0x060007E3 RID: 2019 RVA: 0x000182E0 File Offset: 0x000164E0
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x00018324 File Offset: 0x00016524
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.targetTransform.position = this.position.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x00018368 File Offset: 0x00016568
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x04000652 RID: 1618
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000653 RID: 1619
		[Tooltip("The position of the Transform")]
		public SharedVector3 position;

		// Token: 0x04000654 RID: 1620
		private Transform targetTransform;

		// Token: 0x04000655 RID: 1621
		private GameObject prevGameObject;
	}
}
