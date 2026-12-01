using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000048 RID: 72
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=66")]
	[TaskDescription("Restarts a behavior tree, returns success after it has been restarted.")]
	[TaskIcon("{SkinColor}RestartBehaviorTreeIcon.png")]
	public class RestartBehaviorTree : Action
	{
		// Token: 0x0600024D RID: 589 RVA: 0x000096D8 File Offset: 0x000078D8
		public override void OnAwake()
		{
			Behavior[] components = base.GetDefaultGameObject(this.behaviorGameObject.Value).GetComponents<Behavior>();
			if (components.Length == 1)
			{
				this.behavior = components[0];
			}
			else if (components.Length > 1)
			{
				for (int i = 0; i < components.Length; i++)
				{
					if (components[i].Group == this.group.Value)
					{
						this.behavior = components[i];
						break;
					}
				}
				if (this.behavior == null)
				{
					this.behavior = components[0];
				}
			}
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00009770 File Offset: 0x00007970
		public override TaskStatus OnUpdate()
		{
			if (this.behavior == null)
			{
				return TaskStatus.Failure;
			}
			this.behavior.DisableBehavior();
			this.behavior.EnableBehavior();
			return TaskStatus.Success;
		}

		// Token: 0x0600024F RID: 591 RVA: 0x000097A8 File Offset: 0x000079A8
		public override void OnReset()
		{
			this.behavior = null;
		}

		// Token: 0x040000D2 RID: 210
		[Tooltip("The GameObject of the behavior tree that should be restarted. If null use the current behavior")]
		public SharedGameObject behaviorGameObject;

		// Token: 0x040000D3 RID: 211
		[Tooltip("The group of the behavior tree that should be restarted")]
		public SharedInt group;

		// Token: 0x040000D4 RID: 212
		private Behavior behavior;
	}
}
