using System;
using HutongGames.PlayMaker;

// Token: 0x020006AB RID: 1707
[ActionCategory("Fusion")]
public class FUSION_ShowRegularHUD : FsmStateAction
{
	// Token: 0x0600342D RID: 13357 RVA: 0x00127720 File Offset: 0x00125920
	public override void OnEnter()
	{
		if (UIHierarchyHelper.Instance)
		{
			UIHierarchyHelper.Instance.ShowRegularHUD(this.show, this.fadeTime);
		}
		base.Finish();
	}

	// Token: 0x04003C48 RID: 15432
	public bool show = true;

	// Token: 0x04003C49 RID: 15433
	public float fadeTime = 1f;
}
