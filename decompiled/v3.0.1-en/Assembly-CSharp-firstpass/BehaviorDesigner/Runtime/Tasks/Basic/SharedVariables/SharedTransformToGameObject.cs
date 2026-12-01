using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x020001A4 RID: 420
	[TaskDescription("Gets the GameObject from the Transform component. Returns Success.")]
	[TaskCategory("Basic/SharedVariable")]
	public class SharedTransformToGameObject : Action
	{
		// Token: 0x06000735 RID: 1845 RVA: 0x000166C4 File Offset: 0x000148C4
		public override TaskStatus OnUpdate()
		{
			if (this.sharedTransform.Value == null)
			{
				return TaskStatus.Failure;
			}
			this.sharedGameObject.Value = this.sharedTransform.Value.gameObject;
			return TaskStatus.Success;
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x00016708 File Offset: 0x00014908
		public override void OnReset()
		{
			this.sharedTransform = null;
			this.sharedGameObject = null;
		}

		// Token: 0x040005AB RID: 1451
		[Tooltip("The Transform component")]
		public SharedTransform sharedTransform;

		// Token: 0x040005AC RID: 1452
		[Tooltip("The GameObject to set")]
		[RequiredField]
		public SharedGameObject sharedGameObject;
	}
}
