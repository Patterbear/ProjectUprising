using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200072A RID: 1834
	[Tooltip("Converts an String value to an Int value.")]
	[ActionCategory(ActionCategory.Convert)]
	public class ConvertStringToInt : FsmStateAction
	{
		// Token: 0x0600334B RID: 13131 RVA: 0x000DD678 File Offset: 0x000DB878
		public override void Reset()
		{
			this.intVariable = null;
			this.stringVariable = null;
			this.everyFrame = false;
		}

		// Token: 0x0600334C RID: 13132 RVA: 0x000DD690 File Offset: 0x000DB890
		public override void OnEnter()
		{
			this.DoConvertStringToInt();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600334D RID: 13133 RVA: 0x000DD6AC File Offset: 0x000DB8AC
		public override void OnUpdate()
		{
			this.DoConvertStringToInt();
		}

		// Token: 0x0600334E RID: 13134 RVA: 0x000DD6B4 File Offset: 0x000DB8B4
		private void DoConvertStringToInt()
		{
			this.intVariable.Value = int.Parse(this.stringVariable.Value);
		}

		// Token: 0x04002175 RID: 8565
		[Tooltip("The String variable to convert to an integer.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmString stringVariable;

		// Token: 0x04002176 RID: 8566
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result in an Int variable.")]
		public FsmInt intVariable;

		// Token: 0x04002177 RID: 8567
		[Tooltip("Repeat every frame. Useful if the String variable is changing.")]
		public bool everyFrame;
	}
}
