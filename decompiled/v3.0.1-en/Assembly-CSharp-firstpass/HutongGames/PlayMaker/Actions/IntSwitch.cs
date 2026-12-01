using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007F4 RID: 2036
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Sends an Event based on the value of an Integer Variable.")]
	public class IntSwitch : FsmStateAction
	{
		// Token: 0x06003662 RID: 13922 RVA: 0x000E7520 File Offset: 0x000E5720
		public override void Reset()
		{
			this.intVariable = null;
			this.compareTo = new FsmInt[1];
			this.sendEvent = new FsmEvent[1];
			this.everyFrame = false;
		}

		// Token: 0x06003663 RID: 13923 RVA: 0x000E7554 File Offset: 0x000E5754
		public override void OnEnter()
		{
			this.DoIntSwitch();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003664 RID: 13924 RVA: 0x000E7570 File Offset: 0x000E5770
		public override void OnUpdate()
		{
			this.DoIntSwitch();
		}

		// Token: 0x06003665 RID: 13925 RVA: 0x000E7578 File Offset: 0x000E5778
		private void DoIntSwitch()
		{
			if (this.intVariable.IsNone)
			{
				return;
			}
			for (int i = 0; i < this.compareTo.Length; i++)
			{
				if (this.intVariable.Value == this.compareTo[i].Value)
				{
					base.Fsm.Event(this.sendEvent[i]);
					return;
				}
			}
		}

		// Token: 0x040024C5 RID: 9413
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmInt intVariable;

		// Token: 0x040024C6 RID: 9414
		[CompoundArray("Int Switches", "Compare Int", "Send Event")]
		public FsmInt[] compareTo;

		// Token: 0x040024C7 RID: 9415
		public FsmEvent[] sendEvent;

		// Token: 0x040024C8 RID: 9416
		public bool everyFrame;
	}
}
