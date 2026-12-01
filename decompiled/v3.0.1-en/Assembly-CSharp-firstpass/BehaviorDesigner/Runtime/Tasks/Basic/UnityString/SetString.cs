using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityString
{
	// Token: 0x020001B2 RID: 434
	[TaskDescription("Sets the variable string to the value string.")]
	[TaskCategory("Basic/String")]
	public class SetString : Action
	{
		// Token: 0x06000765 RID: 1893 RVA: 0x00016E6C File Offset: 0x0001506C
		public override TaskStatus OnUpdate()
		{
			this.variable.Value = this.value.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x00016E88 File Offset: 0x00015088
		public override void OnReset()
		{
			this.variable = string.Empty;
			this.value = string.Empty;
		}

		// Token: 0x040005D5 RID: 1493
		[RequiredField]
		[Tooltip("The target string")]
		public SharedString variable;

		// Token: 0x040005D6 RID: 1494
		[Tooltip("The value string")]
		public SharedString value;
	}
}
