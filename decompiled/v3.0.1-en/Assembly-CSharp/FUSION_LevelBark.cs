using System;
using HutongGames.PlayMaker;

// Token: 0x020006F1 RID: 1777
[ActionCategory("Fusion UI")]
public class FUSION_LevelBark : FsmStateAction
{
	// Token: 0x060034E7 RID: 13543 RVA: 0x00129AB0 File Offset: 0x00127CB0
	public override void OnEnter()
	{
		base.OnEnter();
		float num = this.delayTime.Value;
		if (num == 0f)
		{
			num = 3f;
		}
		GeneralBarkLogic.CreateLevelBark(this.textID.Value, num);
		base.Finish();
	}

	// Token: 0x04003CE3 RID: 15587
	public FsmString textID;

	// Token: 0x04003CE4 RID: 15588
	public FsmFloat delayTime;
}
