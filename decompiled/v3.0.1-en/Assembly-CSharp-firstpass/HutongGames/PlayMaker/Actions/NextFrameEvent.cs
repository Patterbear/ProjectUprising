using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000830 RID: 2096
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Sends an Event in the next frame. Useful if you want to loop states every frame.")]
	public class NextFrameEvent : FsmStateAction
	{
		// Token: 0x06003750 RID: 14160 RVA: 0x000EA7FC File Offset: 0x000E89FC
		public override void Reset()
		{
			this.sendEvent = null;
		}

		// Token: 0x06003751 RID: 14161 RVA: 0x000EA808 File Offset: 0x000E8A08
		public override void OnEnter()
		{
		}

		// Token: 0x06003752 RID: 14162 RVA: 0x000EA80C File Offset: 0x000E8A0C
		public override void OnUpdate()
		{
			base.Finish();
			base.Fsm.Event(this.sendEvent);
		}

		// Token: 0x040025DD RID: 9693
		[RequiredField]
		public FsmEvent sendEvent;
	}
}
