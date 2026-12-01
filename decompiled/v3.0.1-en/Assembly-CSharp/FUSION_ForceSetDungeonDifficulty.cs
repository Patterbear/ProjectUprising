using System;
using EB.Sparx;
using HutongGames.PlayMaker;

// Token: 0x020006D2 RID: 1746
[ActionCategory("Fusion Tutorial")]
public class FUSION_ForceSetDungeonDifficulty : FsmStateAction
{
	// Token: 0x0600349E RID: 13470 RVA: 0x001291EC File Offset: 0x001273EC
	public override void OnEnter()
	{
		base.OnEnter();
		this.OnUpdate();
	}

	// Token: 0x0600349F RID: 13471 RVA: 0x001291FC File Offset: 0x001273FC
	public override void OnUpdate()
	{
		base.OnUpdate();
		if (this._dready == null)
		{
			this._dready = UIWindowingSystem.Instance.FindTopmostWindowable<DungeonReadyUI>();
			if (this._dready == null)
			{
				return;
			}
		}
		if (this._ddiff == null)
		{
			this._ddiff = this._dready.GetComponent<DungeonDifficultyHUDLogic>();
			if (this._ddiff == null)
			{
				return;
			}
		}
		if (this._ddiff.Task == null)
		{
			return;
		}
		this._ddiff.difficultySelectionHUDLogic.ChangeDifficulty = this.difficulty;
		base.Finish();
	}

	// Token: 0x04003CB5 RID: 15541
	public QuestDifficulty.QuestDifficultyType difficulty;

	// Token: 0x04003CB6 RID: 15542
	private DungeonReadyUI _dready;

	// Token: 0x04003CB7 RID: 15543
	private DungeonDifficultyHUDLogic _ddiff;
}
