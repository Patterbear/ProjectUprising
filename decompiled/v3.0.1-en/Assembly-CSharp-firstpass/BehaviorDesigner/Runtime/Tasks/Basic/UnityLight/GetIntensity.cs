using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityLight
{
	// Token: 0x020000DD RID: 221
	[TaskDescription("Stores the intensity of the light.")]
	[TaskCategory("Basic/Light")]
	public class GetIntensity : Action
	{
		// Token: 0x06000484 RID: 1156 RVA: 0x0000F4C4 File Offset: 0x0000D6C4
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0000F508 File Offset: 0x0000D708
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning("Light is null");
				return TaskStatus.Failure;
			}
			this.storeValue = this.light.intensity;
			return TaskStatus.Success;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0000F54C File Offset: 0x0000D74C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x040002FE RID: 766
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040002FF RID: 767
		[Tooltip("The intensity to store")]
		[RequiredField]
		public SharedFloat storeValue;

		// Token: 0x04000300 RID: 768
		private Light light;

		// Token: 0x04000301 RID: 769
		private GameObject prevGameObject;
	}
}
