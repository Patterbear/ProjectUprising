using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityLight
{
	// Token: 0x020000E8 RID: 232
	[TaskDescription("Sets the shadow bias of the light.")]
	[TaskCategory("Basic/Light")]
	public class SetShadowBias : Action
	{
		// Token: 0x060004B0 RID: 1200 RVA: 0x0000FC08 File Offset: 0x0000DE08
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x0000FC4C File Offset: 0x0000DE4C
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning("Light is null");
				return TaskStatus.Failure;
			}
			this.light.shadowBias = this.shadowBias.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x0000FC90 File Offset: 0x0000DE90
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.shadowBias = 0f;
		}

		// Token: 0x0400032A RID: 810
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400032B RID: 811
		[Tooltip("The shadow bias to set")]
		public SharedFloat shadowBias;

		// Token: 0x0400032C RID: 812
		private Light light;

		// Token: 0x0400032D RID: 813
		private GameObject prevGameObject;
	}
}
