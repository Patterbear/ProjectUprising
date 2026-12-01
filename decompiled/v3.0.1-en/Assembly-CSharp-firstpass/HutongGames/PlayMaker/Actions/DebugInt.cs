using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000735 RID: 1845
	[Tooltip("Logs the value of an Integer Variable in the PlayMaker Log Window.")]
	[ActionCategory(ActionCategory.Debug)]
	public class DebugInt : FsmStateAction
	{
		// Token: 0x06003371 RID: 13169 RVA: 0x000DDE24 File Offset: 0x000DC024
		public override void Reset()
		{
			this.logLevel = LogLevel.Info;
			this.intVariable = null;
		}

		// Token: 0x06003372 RID: 13170 RVA: 0x000DDE34 File Offset: 0x000DC034
		public override void OnEnter()
		{
			string text = "None";
			if (!this.intVariable.IsNone)
			{
				text = this.intVariable.Name + ": " + this.intVariable.Value;
			}
			ActionHelpers.DebugLog(base.Fsm, this.logLevel, text);
			base.Finish();
		}

		// Token: 0x0400219A RID: 8602
		[Tooltip("Info, Warning, or Error.")]
		public LogLevel logLevel;

		// Token: 0x0400219B RID: 8603
		[Tooltip("Prints the value of an Int variable in the PlayMaker log window.")]
		[UIHint(UIHint.Variable)]
		public FsmInt intVariable;
	}
}
