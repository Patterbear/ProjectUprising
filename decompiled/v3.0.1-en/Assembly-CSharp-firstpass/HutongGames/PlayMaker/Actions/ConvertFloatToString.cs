using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000726 RID: 1830
	[Tooltip("Converts a Float value to a String value with optional format.")]
	[ActionCategory(ActionCategory.Convert)]
	public class ConvertFloatToString : FsmStateAction
	{
		// Token: 0x06003337 RID: 13111 RVA: 0x000DD424 File Offset: 0x000DB624
		public override void Reset()
		{
			this.floatVariable = null;
			this.stringVariable = null;
			this.everyFrame = false;
			this.format = null;
		}

		// Token: 0x06003338 RID: 13112 RVA: 0x000DD444 File Offset: 0x000DB644
		public override void OnEnter()
		{
			this.DoConvertFloatToString();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003339 RID: 13113 RVA: 0x000DD460 File Offset: 0x000DB660
		public override void OnUpdate()
		{
			this.DoConvertFloatToString();
		}

		// Token: 0x0600333A RID: 13114 RVA: 0x000DD468 File Offset: 0x000DB668
		private void DoConvertFloatToString()
		{
			if (this.format.IsNone || string.IsNullOrEmpty(this.format.Value))
			{
				this.stringVariable.Value = this.floatVariable.Value.ToString();
			}
			else
			{
				this.stringVariable.Value = this.floatVariable.Value.ToString(this.format.Value);
			}
		}

		// Token: 0x04002167 RID: 8551
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The float variable to convert.")]
		public FsmFloat floatVariable;

		// Token: 0x04002168 RID: 8552
		[RequiredField]
		[Tooltip("A string variable to store the converted value.")]
		[UIHint(UIHint.Variable)]
		public FsmString stringVariable;

		// Token: 0x04002169 RID: 8553
		[Tooltip("Optional Format, allows for leading zeroes. E.g., 0000")]
		public FsmString format;

		// Token: 0x0400216A RID: 8554
		[Tooltip("Repeat every frame. Useful if the float variable is changing.")]
		public bool everyFrame;
	}
}
