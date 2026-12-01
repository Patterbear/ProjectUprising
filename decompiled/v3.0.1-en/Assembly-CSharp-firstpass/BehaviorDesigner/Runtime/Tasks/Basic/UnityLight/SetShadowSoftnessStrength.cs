using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityLight
{
	// Token: 0x020000E9 RID: 233
	[TaskCategory("Basic/Light")]
	[TaskDescription("Sets the shadow strength of the light.")]
	public class SetShadowSoftnessStrength : Action
	{
		// Token: 0x060004B4 RID: 1204 RVA: 0x0000FCB4 File Offset: 0x0000DEB4
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x0000FCF8 File Offset: 0x0000DEF8
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning("Light is null");
				return TaskStatus.Failure;
			}
			this.light.shadowStrength = this.shadowStrength.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0000FD3C File Offset: 0x0000DF3C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.shadowStrength = 0f;
		}

		// Token: 0x0400032E RID: 814
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400032F RID: 815
		[Tooltip("The shadow strength to set")]
		public SharedFloat shadowStrength;

		// Token: 0x04000330 RID: 816
		private Light light;

		// Token: 0x04000331 RID: 817
		private GameObject prevGameObject;
	}
}
