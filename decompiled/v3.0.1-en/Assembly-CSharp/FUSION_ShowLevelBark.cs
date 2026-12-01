using System;
using HutongGames.PlayMaker;

// Token: 0x020006F6 RID: 1782
[ActionCategory("Fusion UI")]
public class FUSION_ShowLevelBark : FsmStateAction
{
	// Token: 0x060034F4 RID: 13556 RVA: 0x00129CF0 File Offset: 0x00127EF0
	public override void OnEnter()
	{
		base.OnEnter();
		UIWindowingSystem.Instance.CloseAllWindows(true);
		GeneralBarkLogic.CreateLevelBark(this.message.Value, -1f);
		base.Finish();
	}

	// Token: 0x04003CEB RID: 15595
	public FsmString message;
}
