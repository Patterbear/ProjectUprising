using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnitySphereCollider
{
	// Token: 0x020001A8 RID: 424
	[TaskDescription("Sets the center of the SphereCollider. Returns Success.")]
	[TaskCategory("Basic/SphereCollider")]
	public class SetCenter : Action
	{
		// Token: 0x06000744 RID: 1860 RVA: 0x0001690C File Offset: 0x00014B0C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.sphereCollider = defaultGameObject.GetComponent<SphereCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x00016950 File Offset: 0x00014B50
		public override TaskStatus OnUpdate()
		{
			if (this.sphereCollider == null)
			{
				Debug.LogWarning("SphereCollider is null");
				return TaskStatus.Failure;
			}
			this.sphereCollider.center = this.center.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x00016994 File Offset: 0x00014B94
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.center = Vector3.zero;
		}

		// Token: 0x040005B7 RID: 1463
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040005B8 RID: 1464
		[Tooltip("The center of the SphereCollider")]
		public SharedVector3 center;

		// Token: 0x040005B9 RID: 1465
		private SphereCollider sphereCollider;

		// Token: 0x040005BA RID: 1466
		private GameObject prevGameObject;
	}
}
