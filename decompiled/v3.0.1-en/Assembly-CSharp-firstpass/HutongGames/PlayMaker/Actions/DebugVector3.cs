using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000738 RID: 1848
	[Tooltip("Logs the value of a Vector3 Variable in the PlayMaker Log Window.")]
	[ActionCategory(ActionCategory.Debug)]
	public class DebugVector3 : FsmStateAction
	{
		// Token: 0x0600337A RID: 13178 RVA: 0x000DDF78 File Offset: 0x000DC178
		public override void Reset()
		{
			this.logLevel = LogLevel.Info;
			this.vector3Variable = null;
		}

		// Token: 0x0600337B RID: 13179 RVA: 0x000DDF88 File Offset: 0x000DC188
		public override void OnEnter()
		{
			string text = "None";
			if (!this.vector3Variable.IsNone)
			{
				text = this.vector3Variable.Name + ": " + this.vector3Variable.Value;
			}
			ActionHelpers.DebugLog(base.Fsm, this.logLevel, text);
			base.Finish();
		}

		// Token: 0x040021A0 RID: 8608
		[Tooltip("Info, Warning, or Error.")]
		public LogLevel logLevel;

		// Token: 0x040021A1 RID: 8609
		[UIHint(UIHint.Variable)]
		[Tooltip("Prints the value of a Vector3 variable in the PlayMaker log window.")]
		public FsmVector3 vector3Variable;
	}
}
