using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityGameObject
{
	// Token: 0x020000CA RID: 202
	[TaskDescription("Activates/Deactivates the GameObject. Returns Success.")]
	[TaskCategory("Basic/GameObject")]
	public class SetActive : Action
	{
		// Token: 0x06000449 RID: 1097 RVA: 0x0000EE64 File Offset: 0x0000D064
		public override TaskStatus OnUpdate()
		{
			base.GetDefaultGameObject(this.targetGameObject.Value).SetActive(this.active.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x0000EE94 File Offset: 0x0000D094
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.active = false;
		}

		// Token: 0x040002DA RID: 730
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040002DB RID: 731
		[Tooltip("Active state of the GameObject")]
		public SharedBool active;
	}
}
