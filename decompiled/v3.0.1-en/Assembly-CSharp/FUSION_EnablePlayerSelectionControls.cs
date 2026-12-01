using System;
using HutongGames.PlayMaker;

// Token: 0x0200066E RID: 1646
[ActionCategory("Fusion")]
public class FUSION_EnablePlayerSelectionControls : FsmStateAction
{
	// Token: 0x06003390 RID: 13200 RVA: 0x001250D8 File Offset: 0x001232D8
	public override void OnEnter()
	{
		if (this.enable)
		{
			PlayerController.LocalPlayerEnableNavigation();
		}
		else
		{
			PlayerController.LocalPlayerDisableNavigation();
		}
		base.Finish();
	}

	// Token: 0x04003B89 RID: 15241
	public bool enable = true;
}
