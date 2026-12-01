using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000759 RID: 1881
	[Tooltip("Performs math operations on 2 Floats: Add, Subtract, Multiply, Divide, Min, Max.")]
	[ActionCategory(ActionCategory.Math)]
	public class FloatOperator : FsmStateAction
	{
		// Token: 0x060033FF RID: 13311 RVA: 0x000DF914 File Offset: 0x000DDB14
		public override void Reset()
		{
			this.float1 = null;
			this.float2 = null;
			this.operation = FloatOperator.Operation.Add;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003400 RID: 13312 RVA: 0x000DF93C File Offset: 0x000DDB3C
		public override void OnEnter()
		{
			this.DoFloatOperator();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003401 RID: 13313 RVA: 0x000DF958 File Offset: 0x000DDB58
		public override void OnUpdate()
		{
			this.DoFloatOperator();
		}

		// Token: 0x06003402 RID: 13314 RVA: 0x000DF960 File Offset: 0x000DDB60
		private void DoFloatOperator()
		{
			float value = this.float1.Value;
			float value2 = this.float2.Value;
			switch (this.operation)
			{
			case FloatOperator.Operation.Add:
				this.storeResult.Value = value + value2;
				break;
			case FloatOperator.Operation.Subtract:
				this.storeResult.Value = value - value2;
				break;
			case FloatOperator.Operation.Multiply:
				this.storeResult.Value = value * value2;
				break;
			case FloatOperator.Operation.Divide:
				this.storeResult.Value = value / value2;
				break;
			case FloatOperator.Operation.Min:
				this.storeResult.Value = Mathf.Min(value, value2);
				break;
			case FloatOperator.Operation.Max:
				this.storeResult.Value = Mathf.Max(value, value2);
				break;
			}
		}

		// Token: 0x0400221A RID: 8730
		[Tooltip("The first float.")]
		[RequiredField]
		public FsmFloat float1;

		// Token: 0x0400221B RID: 8731
		[Tooltip("The second float.")]
		[RequiredField]
		public FsmFloat float2;

		// Token: 0x0400221C RID: 8732
		[Tooltip("The math operation to perform on the floats.")]
		public FloatOperator.Operation operation;

		// Token: 0x0400221D RID: 8733
		[Tooltip("Store the result of the operation in a float variable.")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmFloat storeResult;

		// Token: 0x0400221E RID: 8734
		[Tooltip("Repeat every frame. Useful if the variables are changing.")]
		public bool everyFrame;

		// Token: 0x0200075A RID: 1882
		public enum Operation
		{
			// Token: 0x04002220 RID: 8736
			Add,
			// Token: 0x04002221 RID: 8737
			Subtract,
			// Token: 0x04002222 RID: 8738
			Multiply,
			// Token: 0x04002223 RID: 8739
			Divide,
			// Token: 0x04002224 RID: 8740
			Min,
			// Token: 0x04002225 RID: 8741
			Max
		}
	}
}
