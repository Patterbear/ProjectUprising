using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityLight
{
	// Token: 0x020000E2 RID: 226
	[TaskDescription("Sets the color of the light.")]
	[TaskCategory("Basic/Light")]
	public class SetColor : Action
	{
		// Token: 0x06000498 RID: 1176 RVA: 0x0000F820 File Offset: 0x0000DA20
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x0000F864 File Offset: 0x0000DA64
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning("Light is null");
				return TaskStatus.Failure;
			}
			this.light.color = this.color.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0000F8A8 File Offset: 0x0000DAA8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.color = Color.white;
		}

		// Token: 0x04000312 RID: 786
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000313 RID: 787
		[Tooltip("The color to set")]
		public SharedColor color;

		// Token: 0x04000314 RID: 788
		private Light light;

		// Token: 0x04000315 RID: 789
		private GameObject prevGameObject;
	}
}
