using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityGameObject
{
	// Token: 0x020000C9 RID: 201
	[TaskDescription("Sends a message to the target GameObject. Returns Success.")]
	[TaskCategory("Basic/GameObject")]
	public class SendMessage : Action
	{
		// Token: 0x06000446 RID: 1094 RVA: 0x0000EDC4 File Offset: 0x0000CFC4
		public override TaskStatus OnUpdate()
		{
			if (this.value.Value != null)
			{
				base.GetDefaultGameObject(this.targetGameObject.Value).SendMessage(this.message.Value, this.value.Value.value.GetValue());
			}
			else
			{
				base.GetDefaultGameObject(this.targetGameObject.Value).SendMessage(this.message.Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0000EE40 File Offset: 0x0000D040
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.message = string.Empty;
		}

		// Token: 0x040002D7 RID: 727
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040002D8 RID: 728
		[Tooltip("The message to send")]
		public SharedString message;

		// Token: 0x040002D9 RID: 729
		[Tooltip("The value to send")]
		public SharedGenericVariable value;
	}
}
