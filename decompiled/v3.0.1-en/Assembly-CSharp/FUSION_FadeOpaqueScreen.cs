using System;
using HutongGames.PlayMaker;

// Token: 0x02000673 RID: 1651
[ActionCategory("Fusion")]
public class FUSION_FadeOpaqueScreen : FsmStateAction
{
	// Token: 0x0600339D RID: 13213 RVA: 0x001252D4 File Offset: 0x001234D4
	public override void OnEnter()
	{
		if (OpaqueScreenHUDLogic.Instance())
		{
			FUSION_FadeOpaqueScreen.eFadeAction eFadeAction = this.fadeAction;
			if (eFadeAction != FUSION_FadeOpaqueScreen.eFadeAction.fadeToTransparent)
			{
				if (eFadeAction == FUSION_FadeOpaqueScreen.eFadeAction.fadeToOpaque)
				{
					OpaqueScreenHUDLogic.Instance().FadeToOpaque(this.fadeTimeSeconds, this.autoSetPreferredUIAlpha);
				}
			}
			else
			{
				OpaqueScreenHUDLogic.Instance().FadeToTransparent(this.fadeTimeSeconds, this.autoSetPreferredUIAlpha);
			}
		}
		base.Finish();
	}

	// Token: 0x04003B91 RID: 15249
	public FUSION_FadeOpaqueScreen.eFadeAction fadeAction = FUSION_FadeOpaqueScreen.eFadeAction.fadeToOpaque;

	// Token: 0x04003B92 RID: 15250
	public float fadeTimeSeconds = 0.5f;

	// Token: 0x04003B93 RID: 15251
	public bool autoSetPreferredUIAlpha = true;

	// Token: 0x02000674 RID: 1652
	public enum eFadeAction
	{
		// Token: 0x04003B95 RID: 15253
		fadeToTransparent,
		// Token: 0x04003B96 RID: 15254
		fadeToOpaque
	}
}
