using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000737 RID: 1847
	[Tooltip("Logs the value of an Object Variable in the PlayMaker Log Window.")]
	[ActionCategory(ActionCategory.Debug)]
	public class DebugObject : FsmStateAction
	{
		// Token: 0x06003377 RID: 13175 RVA: 0x000DDF08 File Offset: 0x000DC108
		public override void Reset()
		{
			this.logLevel = LogLevel.Info;
			this.fsmObject = null;
		}

		// Token: 0x06003378 RID: 13176 RVA: 0x000DDF18 File Offset: 0x000DC118
		public override void OnEnter()
		{
			string text = "None";
			if (!this.fsmObject.IsNone)
			{
				text = this.fsmObject.Name + ": " + this.fsmObject;
			}
			ActionHelpers.DebugLog(base.Fsm, this.logLevel, text);
			base.Finish();
		}

		// Token: 0x0400219E RID: 8606
		[Tooltip("Info, Warning, or Error.")]
		public LogLevel logLevel;

		// Token: 0x0400219F RID: 8607
		[UIHint(UIHint.Variable)]
		[Tooltip("Prints the value of an Object variable in the PlayMaker log window.")]
		public FsmObject fsmObject;
	}
}
