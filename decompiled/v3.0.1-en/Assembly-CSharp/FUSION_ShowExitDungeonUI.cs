using System;
using HutongGames.PlayMaker;

// Token: 0x020006A9 RID: 1705
[ActionCategory("Fusion")]
public class FUSION_ShowExitDungeonUI : FsmStateAction
{
	// Token: 0x06003428 RID: 13352 RVA: 0x0012765C File Offset: 0x0012585C
	public override void OnEnter()
	{
		base.OnEnter();
		GameStateDungeon gameState = GameStateManager.Instance.GetGameState<GameStateDungeon>();
		if (gameState != null)
		{
			gameState.ShowExitDungeonUI(delegate
			{
				base.Finish();
			});
		}
		EventManager.instance.Raise(new ExitStoneAppearedEvent());
		DungeonStatsCollector.Instance.UpdatePlayerStatuses();
	}
}
