using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001D7 RID: 471
	[TaskDescription("Moves the transform in the direction and distance of translation. Returns Success.")]
	[TaskCategory("Basic/Transform")]
	public class Translate : Action
	{
		// Token: 0x060007F3 RID: 2035 RVA: 0x00018598 File Offset: 0x00016798
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x000185DC File Offset: 0x000167DC
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.targetTransform.Translate(this.translation.Value, this.relativeTo);
			return TaskStatus.Success;
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x00018624 File Offset: 0x00016824
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.translation = Vector3.zero;
			this.relativeTo = Space.Self;
		}

		// Token: 0x04000662 RID: 1634
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000663 RID: 1635
		[Tooltip("Move direction and distance")]
		public SharedVector3 translation;

		// Token: 0x04000664 RID: 1636
		[Tooltip("Specifies which axis the rotation is relative to")]
		public Space relativeTo = Space.Self;

		// Token: 0x04000665 RID: 1637
		private Transform targetTransform;

		// Token: 0x04000666 RID: 1638
		private GameObject prevGameObject;
	}
}
