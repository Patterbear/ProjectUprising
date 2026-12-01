using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityGameObject
{
	// Token: 0x020000C7 RID: 199
	[TaskCategory("Basic/GameObject")]
	[TaskDescription("Stores the GameObject tag. Returns Success.")]
	public class GetTag : Action
	{
		// Token: 0x06000440 RID: 1088 RVA: 0x0000ECE8 File Offset: 0x0000CEE8
		public override TaskStatus OnUpdate()
		{
			this.storeValue.Value = base.GetDefaultGameObject(this.targetGameObject.Value).tag;
			return TaskStatus.Success;
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0000ED18 File Offset: 0x0000CF18
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = string.Empty;
		}

		// Token: 0x040002D1 RID: 721
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040002D2 RID: 722
		[Tooltip("Active state of the GameObject")]
		[RequiredField]
		public SharedString storeValue;
	}
}
