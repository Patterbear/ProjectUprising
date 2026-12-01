using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008C9 RID: 2249
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Sends an Event based on the value of a String Variable.")]
	public class StringSwitch : FsmStateAction
	{
		// Token: 0x060039F3 RID: 14835 RVA: 0x000F3978 File Offset: 0x000F1B78
		public override void Reset()
		{
			this.stringVariable = null;
			this.compareTo = new FsmString[1];
			this.sendEvent = new FsmEvent[1];
			this.everyFrame = false;
		}

		// Token: 0x060039F4 RID: 14836 RVA: 0x000F39AC File Offset: 0x000F1BAC
		public override void OnEnter()
		{
			this.DoStringSwitch();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060039F5 RID: 14837 RVA: 0x000F39C8 File Offset: 0x000F1BC8
		public override void OnUpdate()
		{
			this.DoStringSwitch();
		}

		// Token: 0x060039F6 RID: 14838 RVA: 0x000F39D0 File Offset: 0x000F1BD0
		private void DoStringSwitch()
		{
			if (this.stringVariable.IsNone)
			{
				return;
			}
			for (int i = 0; i < this.compareTo.Length; i++)
			{
				if (this.stringVariable.Value == this.compareTo[i].Value)
				{
					base.Fsm.Event(this.sendEvent[i]);
					return;
				}
			}
		}

		// Token: 0x0400286E RID: 10350
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmString stringVariable;

		// Token: 0x0400286F RID: 10351
		[CompoundArray("String Switches", "Compare String", "Send Event")]
		public FsmString[] compareTo;

		// Token: 0x04002870 RID: 10352
		public FsmEvent[] sendEvent;

		// Token: 0x04002871 RID: 10353
		public bool everyFrame;
	}
}
