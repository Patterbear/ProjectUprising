using System;
using HutongGames.PlayMaker;

// Token: 0x020006F0 RID: 1776
[ActionCategory("Fusion UI")]
public class FUSION_HideLevelBark : FsmStateAction
{
	// Token: 0x060034E5 RID: 13541 RVA: 0x00129A88 File Offset: 0x00127C88
	public override void OnEnter()
	{
		base.OnEnter();
		GeneralBarkLogic.HideCurrentBark(this.skipFadeOut.Value);
		base.Finish();
	}

	// Token: 0x04003CE2 RID: 15586
	public FsmBool skipFadeOut;
}
