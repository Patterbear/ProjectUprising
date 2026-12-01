using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008E3 RID: 2275
	[ActionCategory(ActionCategory.Vector3)]
	[Tooltip("Performs most possible operations on 2 Vector3: Dot product, Cross product, Distance, Angle, Project, Reflect, Add, Subtract, Multiply, Divide, Min, Max")]
	public class Vector3Operator : FsmStateAction
	{
		// Token: 0x06003A60 RID: 14944 RVA: 0x000F55C8 File Offset: 0x000F37C8
		public override void Reset()
		{
			this.vector1 = null;
			this.vector2 = null;
			this.operation = Vector3Operator.Vector3Operation.Add;
			this.storeVector3Result = null;
			this.storeFloatResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003A61 RID: 14945 RVA: 0x000F5600 File Offset: 0x000F3800
		public override void OnEnter()
		{
			this.DoVector3Operator();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A62 RID: 14946 RVA: 0x000F561C File Offset: 0x000F381C
		public override void OnUpdate()
		{
			this.DoVector3Operator();
		}

		// Token: 0x06003A63 RID: 14947 RVA: 0x000F5624 File Offset: 0x000F3824
		private void DoVector3Operator()
		{
			Vector3 value = this.vector1.Value;
			Vector3 value2 = this.vector2.Value;
			switch (this.operation)
			{
			case Vector3Operator.Vector3Operation.DotProduct:
				this.storeFloatResult.Value = Vector3.Dot(value, value2);
				break;
			case Vector3Operator.Vector3Operation.CrossProduct:
				this.storeVector3Result.Value = Vector3.Cross(value, value2);
				break;
			case Vector3Operator.Vector3Operation.Distance:
				this.storeFloatResult.Value = Vector3.Distance(value, value2);
				break;
			case Vector3Operator.Vector3Operation.Angle:
				this.storeFloatResult.Value = Vector3.Angle(value, value2);
				break;
			case Vector3Operator.Vector3Operation.Project:
				this.storeVector3Result.Value = Vector3.Project(value, value2);
				break;
			case Vector3Operator.Vector3Operation.Reflect:
				this.storeVector3Result.Value = Vector3.Reflect(value, value2);
				break;
			case Vector3Operator.Vector3Operation.Add:
				this.storeVector3Result.Value = value + value2;
				break;
			case Vector3Operator.Vector3Operation.Subtract:
				this.storeVector3Result.Value = value - value2;
				break;
			case Vector3Operator.Vector3Operation.Multiply:
			{
				Vector3 zero = Vector3.zero;
				zero.x = value.x * value2.x;
				zero.y = value.y * value2.y;
				zero.z = value.z * value2.z;
				this.storeVector3Result.Value = zero;
				break;
			}
			case Vector3Operator.Vector3Operation.Divide:
			{
				Vector3 zero2 = Vector3.zero;
				zero2.x = value.x / value2.x;
				zero2.y = value.y / value2.y;
				zero2.z = value.z / value2.z;
				this.storeVector3Result.Value = zero2;
				break;
			}
			case Vector3Operator.Vector3Operation.Min:
				this.storeVector3Result.Value = Vector3.Min(value, value2);
				break;
			case Vector3Operator.Vector3Operation.Max:
				this.storeVector3Result.Value = Vector3.Max(value, value2);
				break;
			}
		}

		// Token: 0x040028EE RID: 10478
		[RequiredField]
		public FsmVector3 vector1;

		// Token: 0x040028EF RID: 10479
		[RequiredField]
		public FsmVector3 vector2;

		// Token: 0x040028F0 RID: 10480
		public Vector3Operator.Vector3Operation operation = Vector3Operator.Vector3Operation.Add;

		// Token: 0x040028F1 RID: 10481
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeVector3Result;

		// Token: 0x040028F2 RID: 10482
		[UIHint(UIHint.Variable)]
		public FsmFloat storeFloatResult;

		// Token: 0x040028F3 RID: 10483
		public bool everyFrame;

		// Token: 0x020008E4 RID: 2276
		public enum Vector3Operation
		{
			// Token: 0x040028F5 RID: 10485
			DotProduct,
			// Token: 0x040028F6 RID: 10486
			CrossProduct,
			// Token: 0x040028F7 RID: 10487
			Distance,
			// Token: 0x040028F8 RID: 10488
			Angle,
			// Token: 0x040028F9 RID: 10489
			Project,
			// Token: 0x040028FA RID: 10490
			Reflect,
			// Token: 0x040028FB RID: 10491
			Add,
			// Token: 0x040028FC RID: 10492
			Subtract,
			// Token: 0x040028FD RID: 10493
			Multiply,
			// Token: 0x040028FE RID: 10494
			Divide,
			// Token: 0x040028FF RID: 10495
			Min,
			// Token: 0x04002900 RID: 10496
			Max
		}
	}
}
