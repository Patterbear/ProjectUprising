using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityGameObject
{
	// Token: 0x020000BF RID: 191
	[TaskCategory("Basic/GameObject")]
	[TaskDescription("Returns Success if the GameObject is active in the hierarchy, otherwise Failure.")]
	public class ActiveSelf : Conditional
	{
		// Token: 0x06000428 RID: 1064 RVA: 0x0000EA50 File Offset: 0x0000CC50
		public override TaskStatus OnUpdate()
		{
			return (!base.GetDefaultGameObject(this.targetGameObject.Value).activeSelf) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0000EA80 File Offset: 0x0000CC80
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040002C2 RID: 706
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;
	}
}
