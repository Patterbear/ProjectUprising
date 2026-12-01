using System;
using HutongGames.PlayMaker;

// Token: 0x020006DA RID: 1754
[ActionCategory("Tutorial")]
public class FUSION_PlayTutorial : FsmStateAction
{
	// Token: 0x060034B4 RID: 13492 RVA: 0x00129530 File Offset: 0x00127730
	public override void OnEnter()
	{
		base.OnEnter();
		FTETutorialManager.Instance.PlayTutorial(FTETutorialCatalog.Instance.GetModel(this.tutorialModelID), delegate
		{
			base.Finish();
		}, false);
	}

	// Token: 0x04003CC0 RID: 15552
	public int tutorialModelID;
}
