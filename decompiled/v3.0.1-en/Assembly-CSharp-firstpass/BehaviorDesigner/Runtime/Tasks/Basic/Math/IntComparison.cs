using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.Math
{
	// Token: 0x020000F9 RID: 249
	[TaskDescription("Performs comparison between two integers: less than, less than or equal to, equal to, not equal to, greater than or equal to, or greater than.")]
	[TaskCategory("Basic/Math")]
	public class IntComparison : Conditional
	{
		// Token: 0x060004DF RID: 1247 RVA: 0x000104D8 File Offset: 0x0000E6D8
		public override TaskStatus OnUpdate()
		{
			switch (this.operation)
			{
			case IntComparison.Operation.LessThan:
				return (this.integer1.Value >= this.integer2.Value) ? TaskStatus.Failure : TaskStatus.Success;
			case IntComparison.Operation.LessThanOrEqualTo:
				return (this.integer1.Value > this.integer2.Value) ? TaskStatus.Failure : TaskStatus.Success;
			case IntComparison.Operation.EqualTo:
				return (this.integer1.Value != this.integer2.Value) ? TaskStatus.Failure : TaskStatus.Success;
			case IntComparison.Operation.NotEqualTo:
				return (this.integer1.Value == this.integer2.Value) ? TaskStatus.Failure : TaskStatus.Success;
			case IntComparison.Operation.GreaterThanOrEqualTo:
				return (this.integer1.Value < this.integer2.Value) ? TaskStatus.Failure : TaskStatus.Success;
			case IntComparison.Operation.GreaterThan:
				return (this.integer1.Value <= this.integer2.Value) ? TaskStatus.Failure : TaskStatus.Success;
			default:
				return TaskStatus.Failure;
			}
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x000105E4 File Offset: 0x0000E7E4
		public override void OnReset()
		{
			this.operation = IntComparison.Operation.LessThan;
			this.integer1.Value = 0;
			this.integer2.Value = 0;
		}

		// Token: 0x04000367 RID: 871
		[Tooltip("The operation to perform")]
		public IntComparison.Operation operation;

		// Token: 0x04000368 RID: 872
		[Tooltip("The first integer")]
		public SharedInt integer1;

		// Token: 0x04000369 RID: 873
		[Tooltip("The second integer")]
		public SharedInt integer2;

		// Token: 0x020000FA RID: 250
		public enum Operation
		{
			// Token: 0x0400036B RID: 875
			LessThan,
			// Token: 0x0400036C RID: 876
			LessThanOrEqualTo,
			// Token: 0x0400036D RID: 877
			EqualTo,
			// Token: 0x0400036E RID: 878
			NotEqualTo,
			// Token: 0x0400036F RID: 879
			GreaterThanOrEqualTo,
			// Token: 0x04000370 RID: 880
			GreaterThan
		}
	}
}
