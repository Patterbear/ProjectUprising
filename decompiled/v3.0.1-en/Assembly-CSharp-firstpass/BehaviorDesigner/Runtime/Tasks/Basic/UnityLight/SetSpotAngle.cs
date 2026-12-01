using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityLight
{
	// Token: 0x020000EB RID: 235
	[TaskDescription("Sets the spot angle of the light.")]
	[TaskCategory("Basic/Light")]
	public class SetSpotAngle : Action
	{
		// Token: 0x060004BC RID: 1212 RVA: 0x0000FDEC File Offset: 0x0000DFEC
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0000FE30 File Offset: 0x0000E030
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning("Light is null");
				return TaskStatus.Failure;
			}
			this.light.spotAngle = this.spotAngle.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0000FE74 File Offset: 0x0000E074
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.spotAngle = 0f;
		}

		// Token: 0x04000336 RID: 822
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000337 RID: 823
		[Tooltip("The spot angle to set")]
		public SharedFloat spotAngle;

		// Token: 0x04000338 RID: 824
		private Light light;

		// Token: 0x04000339 RID: 825
		private GameObject prevGameObject;
	}
}
