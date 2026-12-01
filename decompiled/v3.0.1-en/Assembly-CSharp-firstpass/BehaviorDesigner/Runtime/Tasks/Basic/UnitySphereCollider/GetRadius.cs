using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnitySphereCollider
{
	// Token: 0x020001A7 RID: 423
	[TaskCategory("Basic/SphereCollider")]
	[TaskDescription("Stores the radius of the SphereCollider. Returns Success.")]
	public class GetRadius : Action
	{
		// Token: 0x06000740 RID: 1856 RVA: 0x00016860 File Offset: 0x00014A60
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.sphereCollider = defaultGameObject.GetComponent<SphereCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x000168A4 File Offset: 0x00014AA4
		public override TaskStatus OnUpdate()
		{
			if (this.sphereCollider == null)
			{
				Debug.LogWarning("SphereCollider is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.sphereCollider.radius;
			return TaskStatus.Success;
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x000168E8 File Offset: 0x00014AE8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x040005B3 RID: 1459
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040005B4 RID: 1460
		[RequiredField]
		[Tooltip("The radius of the SphereCollider")]
		public SharedFloat storeValue;

		// Token: 0x040005B5 RID: 1461
		private SphereCollider sphereCollider;

		// Token: 0x040005B6 RID: 1462
		private GameObject prevGameObject;
	}
}
