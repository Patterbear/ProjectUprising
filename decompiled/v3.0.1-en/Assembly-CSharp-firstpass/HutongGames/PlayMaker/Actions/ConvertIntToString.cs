using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000728 RID: 1832
	[ActionCategory(ActionCategory.Convert)]
	[Tooltip("Converts an Integer value to a String value with an optional format.")]
	public class ConvertIntToString : FsmStateAction
	{
		// Token: 0x06003341 RID: 13121 RVA: 0x000DD550 File Offset: 0x000DB750
		public override void Reset()
		{
			this.intVariable = null;
			this.stringVariable = null;
			this.everyFrame = false;
			this.format = null;
		}

		// Token: 0x06003342 RID: 13122 RVA: 0x000DD570 File Offset: 0x000DB770
		public override void OnEnter()
		{
			this.DoConvertIntToString();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003343 RID: 13123 RVA: 0x000DD58C File Offset: 0x000DB78C
		public override void OnUpdate()
		{
			this.DoConvertIntToString();
		}

		// Token: 0x06003344 RID: 13124 RVA: 0x000DD594 File Offset: 0x000DB794
		private void DoConvertIntToString()
		{
			if (this.format.IsNone || string.IsNullOrEmpty(this.format.Value))
			{
				this.stringVariable.Value = this.intVariable.Value.ToString();
			}
			else
			{
				this.stringVariable.Value = this.intVariable.Value.ToString(this.format.Value);
			}
		}

		// Token: 0x0400216E RID: 8558
		[Tooltip("The Int variable to convert.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmInt intVariable;

		// Token: 0x0400216F RID: 8559
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("A String variable to store the converted value.")]
		public FsmString stringVariable;

		// Token: 0x04002170 RID: 8560
		[Tooltip("Optional Format, allows for leading zeroes. E.g., 0000")]
		public FsmString format;

		// Token: 0x04002171 RID: 8561
		[Tooltip("Repeat every frame. Useful if the Int variable is changing.")]
		public bool everyFrame;
	}
}
