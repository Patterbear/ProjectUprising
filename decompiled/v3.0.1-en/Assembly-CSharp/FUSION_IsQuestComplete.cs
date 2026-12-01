using System;
using HutongGames.PlayMaker;

// Token: 0x020006C7 RID: 1735
[ActionCategory("Fusion Quest")]
public class FUSION_IsQuestComplete : FsmStateAction
{
	// Token: 0x0600347D RID: 13437 RVA: 0x00128B90 File Offset: 0x00126D90
	public override void OnEnter()
	{
		this.CheckForCondition();
		if (!this.everyFrame)
		{
			base.Finish();
		}
	}

	// Token: 0x0600347E RID: 13438 RVA: 0x00128BAC File Offset: 0x00126DAC
	public override void OnUpdate()
	{
		this.CheckForCondition();
	}

	// Token: 0x0600347F RID: 13439 RVA: 0x00128BB4 File Offset: 0x00126DB4
	public void CheckForCondition()
	{
		if (QuestLog.IsQuestComplete(this.questID))
		{
			base.Fsm.Event(this.callIfComplete);
		}
		else if (!FsmEvent.IsNullOrEmpty(this.callIfNOTComplete))
		{
			base.Fsm.Event(this.callIfNOTComplete);
		}
	}

	// Token: 0x04003C8D RID: 15501
	public string questName;

	// Token: 0x04003C8E RID: 15502
	public int questID = -1;

	// Token: 0x04003C8F RID: 15503
	public FsmEvent callIfComplete;

	// Token: 0x04003C90 RID: 15504
	public FsmEvent callIfNOTComplete;

	// Token: 0x04003C91 RID: 15505
	public bool everyFrame;
}
