using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityString
{
	// Token: 0x020001B0 RID: 432
	[TaskCategory("Basic/String")]
	[TaskDescription("Returns success if the string is null or empty")]
	public class IsNullOrEmpty : Conditional
	{
		// Token: 0x0600075F RID: 1887 RVA: 0x00016D98 File Offset: 0x00014F98
		public override TaskStatus OnUpdate()
		{
			return (!string.IsNullOrEmpty(this.targetString.Value)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00016DB8 File Offset: 0x00014FB8
		public override void OnReset()
		{
			this.targetString = string.Empty;
		}

		// Token: 0x040005D0 RID: 1488
		[Tooltip("The target string")]
		public SharedString targetString;
	}
}
