using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityLight
{
	// Token: 0x020000DE RID: 222
	[TaskDescription("Stores the range of the light.")]
	[TaskCategory("Basic/Light")]
	public class GetRange : Action
	{
		// Token: 0x06000488 RID: 1160 RVA: 0x0000F570 File Offset: 0x0000D770
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x0000F5B4 File Offset: 0x0000D7B4
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning("Light is null");
				return TaskStatus.Failure;
			}
			this.storeValue = this.light.range;
			return TaskStatus.Success;
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0000F5F8 File Offset: 0x0000D7F8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x04000302 RID: 770
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000303 RID: 771
		[RequiredField]
		[Tooltip("The range to store")]
		public SharedFloat storeValue;

		// Token: 0x04000304 RID: 772
		private Light light;

		// Token: 0x04000305 RID: 773
		private GameObject prevGameObject;
	}
}
