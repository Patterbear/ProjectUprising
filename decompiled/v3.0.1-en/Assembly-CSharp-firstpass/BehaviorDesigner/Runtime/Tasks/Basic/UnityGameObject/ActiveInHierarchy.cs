using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityGameObject
{
	// Token: 0x020000BE RID: 190
	[TaskDescription("Returns Success if the GameObject is active in the hierarchy, otherwise Failure.")]
	[TaskCategory("Basic/GameObject")]
	public class ActiveInHierarchy : Conditional
	{
		// Token: 0x06000425 RID: 1061 RVA: 0x0000EA0C File Offset: 0x0000CC0C
		public override TaskStatus OnUpdate()
		{
			return (!base.GetDefaultGameObject(this.targetGameObject.Value).activeInHierarchy) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0000EA3C File Offset: 0x0000CC3C
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040002C1 RID: 705
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;
	}
}
