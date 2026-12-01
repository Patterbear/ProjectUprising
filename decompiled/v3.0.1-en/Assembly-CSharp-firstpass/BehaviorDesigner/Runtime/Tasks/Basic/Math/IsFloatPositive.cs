using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.Math
{
	// Token: 0x020000FD RID: 253
	[TaskDescription("Is the float a positive value?")]
	[TaskCategory("Basic/Math")]
	public class IsFloatPositive : Conditional
	{
		// Token: 0x060004E5 RID: 1253 RVA: 0x00010774 File Offset: 0x0000E974
		public override TaskStatus OnUpdate()
		{
			return (this.floatVariable.Value <= 0f) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x00010794 File Offset: 0x0000E994
		public override void OnReset()
		{
			this.floatVariable = 0f;
		}

		// Token: 0x0400037C RID: 892
		[Tooltip("The float to check if positive")]
		public SharedFloat floatVariable;
	}
}
