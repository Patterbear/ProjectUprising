using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001D1 RID: 465
	[TaskCategory("Basic/Transform")]
	[TaskDescription("Sets the local scale of the Transform. Returns Success.")]
	public class SetLocalScale : Action
	{
		// Token: 0x060007DB RID: 2011 RVA: 0x00018194 File Offset: 0x00016394
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x000181D8 File Offset: 0x000163D8
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.targetTransform.localScale = this.localScale.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x0001821C File Offset: 0x0001641C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.localScale = Vector3.zero;
		}

		// Token: 0x0400064A RID: 1610
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400064B RID: 1611
		[Tooltip("The local scale of the Transform")]
		public SharedVector3 localScale;

		// Token: 0x0400064C RID: 1612
		private Transform targetTransform;

		// Token: 0x0400064D RID: 1613
		private GameObject prevGameObject;
	}
}
