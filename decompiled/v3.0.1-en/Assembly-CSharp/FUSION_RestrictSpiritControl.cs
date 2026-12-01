using System;
using HutongGames.PlayMaker;

// Token: 0x020006DF RID: 1759
[ActionCategory("Fusion Tutorial")]
public class FUSION_RestrictSpiritControl : FsmStateAction
{
	// Token: 0x060034BF RID: 13503 RVA: 0x00129630 File Offset: 0x00127830
	public override void OnEnter()
	{
		base.OnEnter();
	}

	// Token: 0x060034C0 RID: 13504 RVA: 0x00129638 File Offset: 0x00127838
	public override void OnUpdate()
	{
		if (this._numberOfFrames < 2)
		{
			this._numberOfFrames++;
			return;
		}
		base.Finish();
	}

	// Token: 0x04003CC9 RID: 15561
	public bool preventClick;

	// Token: 0x04003CCA RID: 15562
	public bool preventDrag;

	// Token: 0x04003CCB RID: 15563
	public bool preventDoubleClick;

	// Token: 0x04003CCC RID: 15564
	private int _numberOfFrames;
}
