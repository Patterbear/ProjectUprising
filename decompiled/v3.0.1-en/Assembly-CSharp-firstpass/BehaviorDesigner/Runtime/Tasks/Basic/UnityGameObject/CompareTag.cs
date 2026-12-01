using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityGameObject
{
	// Token: 0x020000C0 RID: 192
	[TaskCategory("Basic/GameObject")]
	[TaskDescription("Returns Success if tags match, otherwise Failure.")]
	public class CompareTag : Conditional
	{
		// Token: 0x0600042B RID: 1067 RVA: 0x0000EA94 File Offset: 0x0000CC94
		public override TaskStatus OnUpdate()
		{
			return (!base.GetDefaultGameObject(this.targetGameObject.Value).CompareTag(this.tag.Value)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0000EAD0 File Offset: 0x0000CCD0
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.tag = string.Empty;
		}

		// Token: 0x040002C3 RID: 707
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040002C4 RID: 708
		[Tooltip("The tag to compare against")]
		public SharedString tag;
	}
}
