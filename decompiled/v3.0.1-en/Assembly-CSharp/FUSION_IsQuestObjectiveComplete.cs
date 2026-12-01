using System;
using HutongGames.PlayMaker;

// Token: 0x020006C8 RID: 1736
[ActionCategory("Fusion Quest")]
public class FUSION_IsQuestObjectiveComplete : FsmStateAction
{
	// Token: 0x06003481 RID: 13441 RVA: 0x00128C20 File Offset: 0x00126E20
	public override void OnEnter()
	{
		this.CheckForCondition();
		if (!this.everyFrame)
		{
			base.Finish();
		}
	}

	// Token: 0x06003482 RID: 13442 RVA: 0x00128C3C File Offset: 0x00126E3C
	public override void OnUpdate()
	{
		this.CheckForCondition();
	}

	// Token: 0x06003483 RID: 13443 RVA: 0x00128C44 File Offset: 0x00126E44
	public void CheckForCondition()
	{
		if (this.questObjectiveID == -1)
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
		else if (QuestLog.IsQuestObjectiveComplete(this.questID, this.questObjectiveID))
		{
			base.Fsm.Event(this.callIfComplete);
		}
		else if (!FsmEvent.IsNullOrEmpty(this.callIfNOTComplete))
		{
			base.Fsm.Event(this.callIfNOTComplete);
		}
	}

	// Token: 0x04003C92 RID: 15506
	public int questID = -1;

	// Token: 0x04003C93 RID: 15507
	public int questObjectiveID = -1;

	// Token: 0x04003C94 RID: 15508
	public FsmEvent callIfComplete;

	// Token: 0x04003C95 RID: 15509
	public FsmEvent callIfNOTComplete;

	// Token: 0x04003C96 RID: 15510
	public bool everyFrame;
}
