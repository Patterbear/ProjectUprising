using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector2
{
	// Token: 0x020001E5 RID: 485
	[TaskCategory("Basic/Vector2")]
	[TaskDescription("Performs a math operation on two Vector2s: Add, Subtract, Multiply, Divide, Min, or Max.")]
	public class Operator : Action
	{
		// Token: 0x0600081E RID: 2078 RVA: 0x00018B7C File Offset: 0x00016D7C
		public override TaskStatus OnUpdate()
		{
			switch (this.operation)
			{
			case Operator.Operation.Add:
				this.storeResult.Value = this.firstVector2.Value + this.secondVector2.Value;
				break;
			case Operator.Operation.Subtract:
				this.storeResult.Value = this.firstVector2.Value - this.secondVector2.Value;
				break;
			case Operator.Operation.Scale:
				this.storeResult.Value = Vector2.Scale(this.firstVector2.Value, this.secondVector2.Value);
				break;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x00018C2C File Offset: 0x00016E2C
		public override void OnReset()
		{
			this.operation = Operator.Operation.Add;
			this.firstVector2 = (this.secondVector2 = (this.storeResult = Vector2.zero));
		}

		// Token: 0x04000688 RID: 1672
		[Tooltip("The operation to perform")]
		public Operator.Operation operation;

		// Token: 0x04000689 RID: 1673
		[Tooltip("The first Vector2")]
		public SharedVector2 firstVector2;

		// Token: 0x0400068A RID: 1674
		[Tooltip("The second Vector2")]
		public SharedVector2 secondVector2;

		// Token: 0x0400068B RID: 1675
		[Tooltip("The variable to store the result")]
		public SharedVector2 storeResult;

		// Token: 0x020001E6 RID: 486
		public enum Operation
		{
			// Token: 0x0400068D RID: 1677
			Add,
			// Token: 0x0400068E RID: 1678
			Subtract,
			// Token: 0x0400068F RID: 1679
			Scale
		}
	}
}
