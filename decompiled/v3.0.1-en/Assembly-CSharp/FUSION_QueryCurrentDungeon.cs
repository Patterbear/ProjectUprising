using System;
using HutongGames.PlayMaker;

// Token: 0x0200069C RID: 1692
[ActionCategory("Fusion")]
public class FUSION_QueryCurrentDungeon : FsmStateAction
{
	// Token: 0x06003406 RID: 13318 RVA: 0x00126CA8 File Offset: 0x00124EA8
	public override void OnEnter()
	{
		this.CheckForCondition();
		if (!this.everyFrame)
		{
			base.Finish();
		}
	}

	// Token: 0x06003407 RID: 13319 RVA: 0x00126CC4 File Offset: 0x00124EC4
	public override void OnUpdate()
	{
		this.CheckForCondition();
	}

	// Token: 0x06003408 RID: 13320 RVA: 0x00126CCC File Offset: 0x00124ECC
	public void CheckForCondition()
	{
		DungeonModel currentDungeon = GameStateManager.Instance.GetCurrentDungeon();
		if (currentDungeon != null && currentDungeon.id == this.dungeonId)
		{
			this.CallFSMEvent(true);
		}
		else
		{
			this.CallFSMEvent(false);
		}
	}

	// Token: 0x06003409 RID: 13321 RVA: 0x00126D14 File Offset: 0x00124F14
	public void CallFSMEvent(bool queryVal)
	{
		if (queryVal)
		{
			base.Fsm.Event(this.callIfTrue);
		}
		else
		{
			base.Fsm.Event(this.callIfFalse);
		}
	}

	// Token: 0x04003C16 RID: 15382
	public int dungeonId;

	// Token: 0x04003C17 RID: 15383
	public FsmEvent callIfTrue;

	// Token: 0x04003C18 RID: 15384
	public FsmEvent callIfFalse;

	// Token: 0x04003C19 RID: 15385
	public bool everyFrame;
}
