using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000733 RID: 1843
	[Tooltip("Print the value of an FSM Variable in the PlayMaker Log Window.")]
	[ActionCategory(ActionCategory.Debug)]
	public class DebugFsmVariable : FsmStateAction
	{
		// Token: 0x0600336B RID: 13163 RVA: 0x000DDD6C File Offset: 0x000DBF6C
		public override void Reset()
		{
			this.logLevel = LogLevel.Info;
			this.fsmVar = null;
		}

		// Token: 0x0600336C RID: 13164 RVA: 0x000DDD7C File Offset: 0x000DBF7C
		public override void OnEnter()
		{
			ActionHelpers.DebugLog(base.Fsm, this.logLevel, this.fsmVar.DebugString());
			base.Finish();
		}

		// Token: 0x04002196 RID: 8598
		[Tooltip("Info, Warning, or Error.")]
		public LogLevel logLevel;

		// Token: 0x04002197 RID: 8599
		[Tooltip("Variable to print to the PlayMaker log window.")]
		[UIHint(UIHint.Variable)]
		[HideTypeFilter]
		public FsmVar fsmVar;
	}
}
