using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnitySphereCollider
{
	// Token: 0x020001A9 RID: 425
	[TaskDescription("Sets the radius of the SphereCollider. Returns Success.")]
	[TaskCategory("Basic/SphereCollider")]
	public class SetRadius : Action
	{
		// Token: 0x06000748 RID: 1864 RVA: 0x000169B8 File Offset: 0x00014BB8
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.sphereCollider = defaultGameObject.GetComponent<SphereCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x000169FC File Offset: 0x00014BFC
		public override TaskStatus OnUpdate()
		{
			if (this.sphereCollider == null)
			{
				Debug.LogWarning("SphereCollider is null");
				return TaskStatus.Failure;
			}
			this.sphereCollider.radius = this.radius.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x00016A40 File Offset: 0x00014C40
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.radius = 0f;
		}

		// Token: 0x040005BB RID: 1467
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040005BC RID: 1468
		[Tooltip("The radius of the SphereCollider")]
		public SharedFloat radius;

		// Token: 0x040005BD RID: 1469
		private SphereCollider sphereCollider;

		// Token: 0x040005BE RID: 1470
		private GameObject prevGameObject;
	}
}
