using System;
using HutongGames.PlayMaker;

// Token: 0x0200066F RID: 1647
[ActionCategory("Fusion AI")]
public class FUSION_EndLevel : FsmStateAction
{
	// Token: 0x06003392 RID: 13202 RVA: 0x00125118 File Offset: 0x00123318
	public override void OnEnter()
	{
		if (GameStateManager.Instance.State == eGameState.Dungeon || GameStateManager.Instance.State == eGameState.Town)
		{
			GameStateManager.ToOverworld(this.success, CharacterManager.Instance.GetCurrentCharacterRegion(), -1, null, null);
		}
		base.Finish();
	}

	// Token: 0x04003B8A RID: 15242
	public bool success = true;
}
