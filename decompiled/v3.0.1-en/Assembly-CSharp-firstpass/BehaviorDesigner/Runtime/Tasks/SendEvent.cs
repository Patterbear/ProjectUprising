using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000049 RID: 73
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=121")]
	[TaskDescription("Sends an event to the behavior tree, returns success after sending the event.")]
	[TaskIcon("{SkinColor}SendEventIcon.png")]
	public class SendEvent : Action
	{
		// Token: 0x06000251 RID: 593 RVA: 0x000097BC File Offset: 0x000079BC
		public override void OnStart()
		{
			this.behaviorTree = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent<BehaviorTree>();
		}

		// Token: 0x06000252 RID: 594 RVA: 0x000097DC File Offset: 0x000079DC
		public override TaskStatus OnUpdate()
		{
			if (this.argument1 == null || this.argument1.IsNone)
			{
				this.behaviorTree.SendEvent(this.eventName.Value);
			}
			else if (this.argument2 == null || this.argument2.IsNone)
			{
				this.behaviorTree.SendEvent<object>(this.eventName.Value, this.argument1.GetValue());
			}
			else if (this.argument3 == null || this.argument3.IsNone)
			{
				this.behaviorTree.SendEvent<object, object>(this.eventName.Value, this.argument1.GetValue(), this.argument2.GetValue());
			}
			else
			{
				this.behaviorTree.SendEvent<object, object, object>(this.eventName.Value, this.argument1.GetValue(), this.argument2.GetValue(), this.argument3.GetValue());
			}
			return TaskStatus.Success;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x000098E4 File Offset: 0x00007AE4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.eventName = string.Empty;
		}

		// Token: 0x040000D5 RID: 213
		[Tooltip("The GameObject of the behavior tree that should have the event sent to it. If null use the current behavior")]
		public SharedGameObject targetGameObject;

		// Token: 0x040000D6 RID: 214
		[Tooltip("The event to send")]
		public SharedString eventName;

		// Token: 0x040000D7 RID: 215
		[Tooltip("Optionally specify a first argument to send")]
		[SharedRequired]
		public SharedVariable argument1;

		// Token: 0x040000D8 RID: 216
		[SharedRequired]
		[Tooltip("Optionally specify a second argument to send")]
		public SharedVariable argument2;

		// Token: 0x040000D9 RID: 217
		[Tooltip("Optionally specify a third argument to send")]
		[SharedRequired]
		public SharedVariable argument3;

		// Token: 0x040000DA RID: 218
		private BehaviorTree behaviorTree;
	}
}
