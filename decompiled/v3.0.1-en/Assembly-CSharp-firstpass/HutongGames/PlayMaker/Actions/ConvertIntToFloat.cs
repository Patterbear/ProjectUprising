using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000727 RID: 1831
	[Tooltip("Converts an Integer value to a Float value.")]
	[ActionCategory(ActionCategory.Convert)]
	public class ConvertIntToFloat : FsmStateAction
	{
		// Token: 0x0600333C RID: 13116 RVA: 0x000DD4F0 File Offset: 0x000DB6F0
		public override void Reset()
		{
			this.intVariable = null;
			this.floatVariable = null;
			this.everyFrame = false;
		}

		// Token: 0x0600333D RID: 13117 RVA: 0x000DD508 File Offset: 0x000DB708
		public override void OnEnter()
		{
			this.DoConvertIntToFloat();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600333E RID: 13118 RVA: 0x000DD524 File Offset: 0x000DB724
		public override void OnUpdate()
		{
			this.DoConvertIntToFloat();
		}

		// Token: 0x0600333F RID: 13119 RVA: 0x000DD52C File Offset: 0x000DB72C
		private void DoConvertIntToFloat()
		{
			this.floatVariable.Value = (float)this.intVariable.Value;
		}

		// Token: 0x0400216B RID: 8555
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("The Integer variable to convert to a float.")]
		public FsmInt intVariable;

		// Token: 0x0400216C RID: 8556
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result in a Float variable.")]
		public FsmFloat floatVariable;

		// Token: 0x0400216D RID: 8557
		[Tooltip("Repeat every frame. Useful if the Integer variable is changing.")]
		public bool everyFrame;
	}
}
