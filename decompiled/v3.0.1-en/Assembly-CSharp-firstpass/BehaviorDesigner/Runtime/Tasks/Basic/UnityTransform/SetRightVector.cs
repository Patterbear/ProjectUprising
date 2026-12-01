using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001D4 RID: 468
	[TaskCategory("Basic/Transform")]
	[TaskDescription("Sets the right vector of the Transform. Returns Success.")]
	public class SetRightVector : Action
	{
		// Token: 0x060007E7 RID: 2023 RVA: 0x0001838C File Offset: 0x0001658C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x000183D0 File Offset: 0x000165D0
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.targetTransform.right = this.position.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x00018414 File Offset: 0x00016614
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x04000656 RID: 1622
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000657 RID: 1623
		[Tooltip("The position of the Transform")]
		public SharedVector3 position;

		// Token: 0x04000658 RID: 1624
		private Transform targetTransform;

		// Token: 0x04000659 RID: 1625
		private GameObject prevGameObject;
	}
}
