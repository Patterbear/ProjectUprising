using System;
using System.Collections;
using HutongGames.PlayMaker;

// Token: 0x020006AC RID: 1708
[ActionCategory("Fusion")]
public class FUSION_ShowSuccessDialogue : FsmStateAction
{
	// Token: 0x0600342F RID: 13359 RVA: 0x00127758 File Offset: 0x00125958
	public override void OnEnter()
	{
		base.OnEnter();
		Hashtable hashtable = new Hashtable();
		hashtable["exit_flow"] = "exit_stone";
		if (GameStateManager.Instance != null)
		{
			GameStateDungeon gameState = GameStateManager.Instance.GetGameState<GameStateDungeon>();
			if (gameState != null)
			{
				gameState.ShowEndSequenceAndExit(hashtable, new Action(this.OnCompleteExit));
			}
		}
	}

	// Token: 0x06003430 RID: 13360 RVA: 0x001277B8 File Offset: 0x001259B8
	private void OnCompleteExit()
	{
		base.Finish();
	}
}
