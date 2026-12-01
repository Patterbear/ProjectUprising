using System;
using EB.Sparx;
using HutongGames.PlayMaker;

// Token: 0x020006CB RID: 1739
[ActionCategory("Fusion Story Manager")]
public class FUSION_SM_QueryStatus : FsmStateAction
{
	// Token: 0x0600348B RID: 13451 RVA: 0x00128DB0 File Offset: 0x00126FB0
	public override void OnEnter()
	{
		this.CacheVariablesForConditionChecks();
		this.CheckForCondition();
		if (!this.everyFrame)
		{
			base.Finish();
		}
	}

	// Token: 0x0600348C RID: 13452 RVA: 0x00128DD0 File Offset: 0x00126FD0
	public override void OnUpdate()
	{
		this.CheckForCondition();
	}

	// Token: 0x0600348D RID: 13453 RVA: 0x00128DD8 File Offset: 0x00126FD8
	public void CheckForCondition()
	{
		switch (this.query)
		{
		case FUSION_SM_QueryStatus.eQueryType.Task_Active:
			this.CallFSMEvent(StoryLogQuery.IsTaskInProgress(this.id) && this.IsInAcceptableDungeonForInProgressTask(this._task));
			break;
		case FUSION_SM_QueryStatus.eQueryType.Task_Complete:
			this.CallFSMEvent(StoryLogQuery.HasTaskBeenCompleted(this.id));
			break;
		case FUSION_SM_QueryStatus.eQueryType.Quest_Line_Active:
			this.CallFSMEvent(StoryLogQuery.IsQuestLineInLog(this.id) && this.IsInAcceptableDungeonForInProgressQuestLine());
			break;
		case FUSION_SM_QueryStatus.eQueryType.Quest_Line_Complete:
			this.CallFSMEvent(StoryLogQuery.HasQuestLineEverBeenCompleted(this.id));
			break;
		}
	}

	// Token: 0x0600348E RID: 13454 RVA: 0x00128E84 File Offset: 0x00127084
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

	// Token: 0x0600348F RID: 13455 RVA: 0x00128EC0 File Offset: 0x001270C0
	private void CacheVariablesForConditionChecks()
	{
		if (this.checkForActiveDungeon)
		{
			GameStateDungeon gameState = GameStateManager.Instance.GetGameState<GameStateDungeon>();
			if (gameState != null)
			{
				DungeonModel currentDungeon = GameStateManager.Instance.GetCurrentDungeon();
				if (null != currentDungeon)
				{
					this._currentDungeonId = currentDungeon.GetId();
				}
			}
			switch (this.query)
			{
			case FUSION_SM_QueryStatus.eQueryType.Task_Active:
				this._task = StoryDataInterface.FindTaskBase(this.id);
				break;
			case FUSION_SM_QueryStatus.eQueryType.Quest_Line_Active:
				this._quest = StoryDataInterface.FindQuestLine(this.id);
				break;
			}
		}
	}

	// Token: 0x06003490 RID: 13456 RVA: 0x00128F5C File Offset: 0x0012715C
	private void FindAcceptableTask(TaskBase task)
	{
		if (this._wasAcceptableTaskFound || task == null)
		{
			return;
		}
		this._wasAcceptableTaskFound = (StoryLogQuery.IsTaskInProgress(task.Id) && this.IsInAcceptableDungeonForInProgressTask(task));
	}

	// Token: 0x06003491 RID: 13457 RVA: 0x00128F9C File Offset: 0x0012719C
	private bool IsInAcceptableDungeonForInProgressQuestLine()
	{
		if (!this.checkForActiveDungeon)
		{
			return true;
		}
		if (null == this._quest)
		{
			return false;
		}
		this._wasAcceptableTaskFound = false;
		StoryDataInterface.ForEachQuestLineTask(this._quest, new Action<TaskBase>(this.FindAcceptableTask));
		return this._wasAcceptableTaskFound;
	}

	// Token: 0x06003492 RID: 13458 RVA: 0x00128FF0 File Offset: 0x001271F0
	private bool IsInAcceptableDungeonForInProgressTask(TaskBase task)
	{
		if (!this.checkForActiveDungeon)
		{
			return true;
		}
		if (this._currentDungeonId == 0)
		{
			return false;
		}
		if (task != null)
		{
			QuestDifficulty.QuestDifficultyType? difficultyForTask = StoryLogQuery.GetDifficultyForTask(task);
			return task.GetDungeonIdForDifficulty(difficultyForTask) == this._currentDungeonId;
		}
		return false;
	}

	// Token: 0x04003C99 RID: 15513
	public FUSION_SM_QueryStatus.eQueryType query;

	// Token: 0x04003C9A RID: 15514
	public string id;

	// Token: 0x04003C9B RID: 15515
	public bool checkForActiveDungeon;

	// Token: 0x04003C9C RID: 15516
	public FsmEvent callIfTrue;

	// Token: 0x04003C9D RID: 15517
	public FsmEvent callIfFalse;

	// Token: 0x04003C9E RID: 15518
	public bool everyFrame;

	// Token: 0x04003C9F RID: 15519
	private int _currentDungeonId;

	// Token: 0x04003CA0 RID: 15520
	private QuestLine _quest;

	// Token: 0x04003CA1 RID: 15521
	private TaskBase _task;

	// Token: 0x04003CA2 RID: 15522
	private bool _wasAcceptableTaskFound;

	// Token: 0x020006CC RID: 1740
	public enum eQueryType
	{
		// Token: 0x04003CA4 RID: 15524
		Task_Active,
		// Token: 0x04003CA5 RID: 15525
		Task_Complete,
		// Token: 0x04003CA6 RID: 15526
		Quest_Line_Active,
		// Token: 0x04003CA7 RID: 15527
		Quest_Line_Complete
	}
}
