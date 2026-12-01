using System;
using HutongGames.PlayMaker;

// Token: 0x02000670 RID: 1648
[ActionCategory("Fusion")]
public class FUSION_EndTextScroll : FsmStateAction
{
	// Token: 0x06003394 RID: 13204 RVA: 0x00125174 File Offset: 0x00123374
	public override void OnEnter()
	{
		if (ScrollingTextHUDLogic.Instance())
		{
			ScrollingTextHUDLogic.Instance().EndScroll(this.fadeOutTime);
		}
		base.Finish();
	}

	// Token: 0x04003B8B RID: 15243
	public float fadeOutTime;
}
