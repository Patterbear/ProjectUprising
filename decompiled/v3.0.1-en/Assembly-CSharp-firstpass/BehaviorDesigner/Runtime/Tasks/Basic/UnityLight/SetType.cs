using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityLight
{
	// Token: 0x020000EC RID: 236
	[TaskDescription("Sets the type of the light.")]
	[TaskCategory("Basic/Light")]
	public class SetType : Action
	{
		// Token: 0x060004C0 RID: 1216 RVA: 0x0000FE98 File Offset: 0x0000E098
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x0000FEDC File Offset: 0x0000E0DC
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning("Light is null");
				return TaskStatus.Failure;
			}
			this.light.type = this.type;
			return TaskStatus.Success;
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x0000FF10 File Offset: 0x0000E110
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0400033A RID: 826
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400033B RID: 827
		[Tooltip("The type to set")]
		public LightType type;

		// Token: 0x0400033C RID: 828
		private Light light;

		// Token: 0x0400033D RID: 829
		private GameObject prevGameObject;
	}
}
