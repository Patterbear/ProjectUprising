using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnitySphereCollider
{
	// Token: 0x020001A6 RID: 422
	[TaskCategory("Basic/SphereCollider")]
	[TaskDescription("Stores the center of the SphereCollider. Returns Success.")]
	public class GetCenter : Action
	{
		// Token: 0x0600073C RID: 1852 RVA: 0x000167BC File Offset: 0x000149BC
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.sphereCollider = defaultGameObject.GetComponent<SphereCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x00016800 File Offset: 0x00014A00
		public override TaskStatus OnUpdate()
		{
			if (this.sphereCollider == null)
			{
				Debug.LogWarning("SphereCollider is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.sphereCollider.center;
			return TaskStatus.Success;
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x00016844 File Offset: 0x00014A44
		public override void OnReset()
		{
			this.storeValue = Vector3.zero;
		}

		// Token: 0x040005AF RID: 1455
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040005B0 RID: 1456
		[Tooltip("The center of the SphereCollider")]
		[RequiredField]
		public SharedVector3 storeValue;

		// Token: 0x040005B1 RID: 1457
		private SphereCollider sphereCollider;

		// Token: 0x040005B2 RID: 1458
		private GameObject prevGameObject;
	}
}
