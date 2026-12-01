using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.Math
{
	// Token: 0x020000F3 RID: 243
	[TaskCategory("Basic/Math")]
	[TaskDescription("Performs comparison between two floats: less than, less than or equal to, equal to, not equal to, greater than or equal to, or greater than.")]
	public class FloatComparison : Conditional
	{
		// Token: 0x060004D3 RID: 1235 RVA: 0x0001017C File Offset: 0x0000E37C
		public override TaskStatus OnUpdate()
		{
			switch (this.operation)
			{
			case FloatComparison.Operation.LessThan:
				return (this.float1.Value >= this.float2.Value) ? TaskStatus.Failure : TaskStatus.Success;
			case FloatComparison.Operation.LessThanOrEqualTo:
				return (this.float1.Value > this.float2.Value) ? TaskStatus.Failure : TaskStatus.Success;
			case FloatComparison.Operation.EqualTo:
				return (this.float1.Value != this.float2.Value) ? TaskStatus.Failure : TaskStatus.Success;
			case FloatComparison.Operation.NotEqualTo:
				return (this.float1.Value == this.float2.Value) ? TaskStatus.Failure : TaskStatus.Success;
			case FloatComparison.Operation.GreaterThanOrEqualTo:
				return (this.float1.Value < this.float2.Value) ? TaskStatus.Failure : TaskStatus.Success;
			case FloatComparison.Operation.GreaterThan:
				return (this.float1.Value <= this.float2.Value) ? TaskStatus.Failure : TaskStatus.Success;
			default:
				return TaskStatus.Failure;
			}
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00010288 File Offset: 0x0000E488
		public override void OnReset()
		{
			this.operation = FloatComparison.Operation.LessThan;
			this.float1.Value = 0f;
			this.float2.Value = 0f;
		}

		// Token: 0x0400034E RID: 846
		[Tooltip("The operation to perform")]
		public FloatComparison.Operation operation;

		// Token: 0x0400034F RID: 847
		[Tooltip("The first float")]
		public SharedFloat float1;

		// Token: 0x04000350 RID: 848
		[Tooltip("The second float")]
		public SharedFloat float2;

		// Token: 0x020000F4 RID: 244
		public enum Operation
		{
			// Token: 0x04000352 RID: 850
			LessThan,
			// Token: 0x04000353 RID: 851
			LessThanOrEqualTo,
			// Token: 0x04000354 RID: 852
			EqualTo,
			// Token: 0x04000355 RID: 853
			NotEqualTo,
			// Token: 0x04000356 RID: 854
			GreaterThanOrEqualTo,
			// Token: 0x04000357 RID: 855
			GreaterThan
		}
	}
}
