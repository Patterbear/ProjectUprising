using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityLight
{
	// Token: 0x020000E6 RID: 230
	[TaskDescription("Sets the intensity of the light.")]
	[TaskCategory("Basic/Light")]
	public class SetIntensity : Action
	{
		// Token: 0x060004A8 RID: 1192 RVA: 0x0000FAB0 File Offset: 0x0000DCB0
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0000FAF4 File Offset: 0x0000DCF4
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning("Light is null");
				return TaskStatus.Failure;
			}
			this.light.intensity = this.intensity.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x0000FB38 File Offset: 0x0000DD38
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.intensity = 0f;
		}

		// Token: 0x04000322 RID: 802
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000323 RID: 803
		[Tooltip("The intensity to set")]
		public SharedFloat intensity;

		// Token: 0x04000324 RID: 804
		private Light light;

		// Token: 0x04000325 RID: 805
		private GameObject prevGameObject;
	}
}
