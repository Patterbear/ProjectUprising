using System;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x0200004A RID: 74
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=20")]
	[TaskDescription("Start a new behavior tree and return success after it has been started.")]
	[TaskIcon("{SkinColor}StartBehaviorTreeIcon.png")]
	public class StartBehaviorTree : Action
	{
		// Token: 0x06000255 RID: 597 RVA: 0x00009914 File Offset: 0x00007B14
		public override void OnStart()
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
			if (this.behavior != null)
			{
				List<SharedVariable> allVariables = base.Owner.GetAllVariables();
				for (int j = 0; j < allVariables.Count; j++)
				{
					this.behavior.SetVariable(allVariables[j].Name, allVariables[j]);
				}
				this.behavior.EnableBehavior();
				if (this.waitForCompletion.Value)
				{
					this.behaviorComplete = false;
					this.behavior.OnBehaviorEnd += this.BehaviorEnded;
				}
			}
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00009A38 File Offset: 0x00007C38
		public override TaskStatus OnUpdate()
		{
			if (this.behavior == null)
			{
				return TaskStatus.Failure;
			}
			if (this.waitForCompletion.Value && !this.behaviorComplete)
			{
				return TaskStatus.Running;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00009A6C File Offset: 0x00007C6C
		private void BehaviorEnded()
		{
			this.behaviorComplete = true;
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00009A78 File Offset: 0x00007C78
		public override void OnEnd()
		{
			if (this.behavior != null && this.waitForCompletion.Value)
			{
				this.behavior.OnBehaviorEnd -= this.BehaviorEnded;
			}
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00009AC0 File Offset: 0x00007CC0
		public override void OnReset()
		{
			this.behaviorGameObject = null;
			this.group = 0;
			this.waitForCompletion = false;
			this.synchronizeVariables = false;
		}

		// Token: 0x040000DB RID: 219
		[Tooltip("The GameObject of the behavior tree that should be started. If null use the current behavior")]
		public SharedGameObject behaviorGameObject;

		// Token: 0x040000DC RID: 220
		[Tooltip("The group of the behavior tree that should be started")]
		public SharedInt group;

		// Token: 0x040000DD RID: 221
		[Tooltip("Should this task wait for the behavior tree to complete?")]
		public SharedBool waitForCompletion = false;

		// Token: 0x040000DE RID: 222
		[Tooltip("Should the variables be synchronized?")]
		public SharedBool synchronizeVariables;

		// Token: 0x040000DF RID: 223
		private bool behaviorComplete;

		// Token: 0x040000E0 RID: 224
		private Behavior behavior;
	}
}
