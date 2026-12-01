using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200075D RID: 1885
	[Tooltip("Sends an Event based on the value of a Float Variable. The float could represent distance, angle to a target, health left... The array sets up float ranges that correspond to Events.")]
	[ActionCategory(ActionCategory.Logic)]
	public class FloatSwitch : FsmStateAction
	{
		// Token: 0x0600340F RID: 13327 RVA: 0x000DFBA4 File Offset: 0x000DDDA4
		public override void Reset()
		{
			this.floatVariable = null;
			this.lessThan = new FsmFloat[1];
			this.sendEvent = new FsmEvent[1];
			this.everyFrame = false;
		}

		// Token: 0x06003410 RID: 13328 RVA: 0x000DFBD8 File Offset: 0x000DDDD8
		public override void OnEnter()
		{
			this.DoFloatSwitch();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003411 RID: 13329 RVA: 0x000DFBF4 File Offset: 0x000DDDF4
		public override void OnUpdate()
		{
			this.DoFloatSwitch();
		}

		// Token: 0x06003412 RID: 13330 RVA: 0x000DFBFC File Offset: 0x000DDDFC
		private void DoFloatSwitch()
		{
			if (this.floatVariable.IsNone)
			{
				return;
			}
			for (int i = 0; i < this.lessThan.Length; i++)
			{
				if (this.floatVariable.Value < this.lessThan[i].Value)
				{
					base.Fsm.Event(this.sendEvent[i]);
					return;
				}
			}
		}

		// Token: 0x0400222E RID: 8750
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The float variable to test.")]
		public FsmFloat floatVariable;

		// Token: 0x0400222F RID: 8751
		[CompoundArray("Float Switches", "Less Than", "Send Event")]
		public FsmFloat[] lessThan;

		// Token: 0x04002230 RID: 8752
		public FsmEvent[] sendEvent;

		// Token: 0x04002231 RID: 8753
		[Tooltip("Repeat every frame. Useful if the variable is changing.")]
		public bool everyFrame;
	}
}
