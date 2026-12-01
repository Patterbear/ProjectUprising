using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityLight
{
	// Token: 0x020000E1 RID: 225
	[TaskDescription("Stores the spot angle of the light.")]
	[TaskCategory("Basic/Light")]
	public class GetSpotAngle : Action
	{
		// Token: 0x06000494 RID: 1172 RVA: 0x0000F774 File Offset: 0x0000D974
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0000F7B8 File Offset: 0x0000D9B8
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning("Light is null");
				return TaskStatus.Failure;
			}
			this.storeValue = this.light.spotAngle;
			return TaskStatus.Success;
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x0000F7FC File Offset: 0x0000D9FC
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x0400030E RID: 782
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400030F RID: 783
		[RequiredField]
		[Tooltip("The spot angle to store")]
		public SharedFloat storeValue;

		// Token: 0x04000310 RID: 784
		private Light light;

		// Token: 0x04000311 RID: 785
		private GameObject prevGameObject;
	}
}
