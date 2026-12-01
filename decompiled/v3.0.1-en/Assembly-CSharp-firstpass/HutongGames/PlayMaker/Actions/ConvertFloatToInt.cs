using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000724 RID: 1828
	[Tooltip("Converts a Float value to an Integer value.")]
	[ActionCategory(ActionCategory.Convert)]
	public class ConvertFloatToInt : FsmStateAction
	{
		// Token: 0x06003332 RID: 13106 RVA: 0x000DD34C File Offset: 0x000DB54C
		public override void Reset()
		{
			this.floatVariable = null;
			this.intVariable = null;
			this.rounding = ConvertFloatToInt.FloatRounding.Nearest;
			this.everyFrame = false;
		}

		// Token: 0x06003333 RID: 13107 RVA: 0x000DD36C File Offset: 0x000DB56C
		public override void OnEnter()
		{
			this.DoConvertFloatToInt();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003334 RID: 13108 RVA: 0x000DD388 File Offset: 0x000DB588
		public override void OnUpdate()
		{
			this.DoConvertFloatToInt();
		}

		// Token: 0x06003335 RID: 13109 RVA: 0x000DD390 File Offset: 0x000DB590
		private void DoConvertFloatToInt()
		{
			switch (this.rounding)
			{
			case ConvertFloatToInt.FloatRounding.RoundDown:
				this.intVariable.Value = Mathf.FloorToInt(this.floatVariable.Value);
				break;
			case ConvertFloatToInt.FloatRounding.RoundUp:
				this.intVariable.Value = Mathf.CeilToInt(this.floatVariable.Value);
				break;
			case ConvertFloatToInt.FloatRounding.Nearest:
				this.intVariable.Value = Mathf.RoundToInt(this.floatVariable.Value);
				break;
			}
		}

		// Token: 0x0400215F RID: 8543
		[Tooltip("The Float variable to convert to an integer.")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmFloat floatVariable;

		// Token: 0x04002160 RID: 8544
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result in an Integer variable.")]
		public FsmInt intVariable;

		// Token: 0x04002161 RID: 8545
		public ConvertFloatToInt.FloatRounding rounding;

		// Token: 0x04002162 RID: 8546
		public bool everyFrame;

		// Token: 0x02000725 RID: 1829
		public enum FloatRounding
		{
			// Token: 0x04002164 RID: 8548
			RoundDown,
			// Token: 0x04002165 RID: 8549
			RoundUp,
			// Token: 0x04002166 RID: 8550
			Nearest
		}
	}
}
