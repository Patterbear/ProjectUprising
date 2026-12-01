using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityLight
{
	// Token: 0x020000DB RID: 219
	[TaskCategory("Basic/Light")]
	[TaskDescription("Stores the color of the light.")]
	public class GetColor : Action
	{
		// Token: 0x0600047C RID: 1148 RVA: 0x0000F36C File Offset: 0x0000D56C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0000F3B0 File Offset: 0x0000D5B0
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning("Light is null");
				return TaskStatus.Failure;
			}
			this.storeValue = this.light.color;
			return TaskStatus.Success;
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0000F3F4 File Offset: 0x0000D5F4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Color.white;
		}

		// Token: 0x040002F6 RID: 758
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040002F7 RID: 759
		[RequiredField]
		[Tooltip("The color to store")]
		public SharedColor storeValue;

		// Token: 0x040002F8 RID: 760
		private Light light;

		// Token: 0x040002F9 RID: 761
		private GameObject prevGameObject;
	}
}
