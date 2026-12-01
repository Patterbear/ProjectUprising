using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.Math
{
	// Token: 0x020000F5 RID: 245
	[TaskCategory("Basic/Math")]
	[TaskDescription("Performs a math operation on two floats: Add, Subtract, Multiply, Divide, Min, or Max.")]
	public class FloatOperator : Action
	{
		// Token: 0x060004D6 RID: 1238 RVA: 0x000102BC File Offset: 0x0000E4BC
		public override TaskStatus OnUpdate()
		{
			switch (this.operation)
			{
			case FloatOperator.Operation.Add:
				this.storeResult.Value = this.float1.Value + this.float2.Value;
				break;
			case FloatOperator.Operation.Subtract:
				this.storeResult.Value = this.float1.Value - this.float2.Value;
				break;
			case FloatOperator.Operation.Multiply:
				this.storeResult.Value = this.float1.Value * this.float2.Value;
				break;
			case FloatOperator.Operation.Divide:
				this.storeResult.Value = this.float1.Value / this.float2.Value;
				break;
			case FloatOperator.Operation.Min:
				this.storeResult.Value = Mathf.Min(this.float1.Value, this.float2.Value);
				break;
			case FloatOperator.Operation.Max:
				this.storeResult.Value = Mathf.Max(this.float1.Value, this.float2.Value);
				break;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x000103E8 File Offset: 0x0000E5E8
		public override void OnReset()
		{
			this.operation = FloatOperator.Operation.Add;
			this.float1.Value = 0f;
			this.float2.Value = 0f;
			this.storeResult.Value = 0f;
		}

		// Token: 0x04000358 RID: 856
		[Tooltip("The operation to perform")]
		public FloatOperator.Operation operation;

		// Token: 0x04000359 RID: 857
		[Tooltip("The first float")]
		public SharedFloat float1;

		// Token: 0x0400035A RID: 858
		[Tooltip("The second float")]
		public SharedFloat float2;

		// Token: 0x0400035B RID: 859
		[Tooltip("The variable to store the result")]
		public SharedFloat storeResult;

		// Token: 0x020000F6 RID: 246
		public enum Operation
		{
			// Token: 0x0400035D RID: 861
			Add,
			// Token: 0x0400035E RID: 862
			Subtract,
			// Token: 0x0400035F RID: 863
			Multiply,
			// Token: 0x04000360 RID: 864
			Divide,
			// Token: 0x04000361 RID: 865
			Min,
			// Token: 0x04000362 RID: 866
			Max
		}
	}
}
