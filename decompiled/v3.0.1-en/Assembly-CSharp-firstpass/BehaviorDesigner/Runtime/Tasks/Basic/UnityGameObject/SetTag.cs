using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityGameObject
{
	// Token: 0x020000CB RID: 203
	[TaskCategory("Basic/GameObject")]
	[TaskDescription("Sets the GameObject tag. Returns Success.")]
	public class SetTag : Action
	{
		// Token: 0x0600044C RID: 1100 RVA: 0x0000EEB4 File Offset: 0x0000D0B4
		public override TaskStatus OnUpdate()
		{
			base.GetDefaultGameObject(this.targetGameObject.Value).tag = this.tag.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0000EEE4 File Offset: 0x0000D0E4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.tag = string.Empty;
		}

		// Token: 0x040002DC RID: 732
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040002DD RID: 733
		[Tooltip("The GameObject tag")]
		public SharedString tag;
	}
}
