using System;
using HutongGames.PlayMaker;

// Token: 0x020006D0 RID: 1744
[ActionCategory("Tutorial")]
public class FUSION_CheckTutorialAvailability : FsmStateAction
{
	// Token: 0x0600349A RID: 13466 RVA: 0x00129168 File Offset: 0x00127368
	public override void OnEnter()
	{
		base.OnEnter();
		FTETutorialModel model = FTETutorialCatalog.Instance.GetModel(this.tutorialModelID);
		if (model != null)
		{
			base.Fsm.Event((!model.CanShow) ? this.callIfFalse : this.callIfTrue);
		}
		base.Finish();
	}

	// Token: 0x04003CB1 RID: 15537
	public FsmEvent callIfTrue;

	// Token: 0x04003CB2 RID: 15538
	public FsmEvent callIfFalse;

	// Token: 0x04003CB3 RID: 15539
	public int tutorialModelID;
}
