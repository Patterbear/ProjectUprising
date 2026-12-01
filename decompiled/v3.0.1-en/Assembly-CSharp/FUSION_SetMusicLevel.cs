using System;
using EB;
using HutongGames.PlayMaker;

// Token: 0x020006A3 RID: 1699
[ActionCategory("Fusion")]
public class FUSION_SetMusicLevel : FsmStateAction
{
	// Token: 0x0600341D RID: 13341 RVA: 0x001272F4 File Offset: 0x001254F4
	public override void OnEnter()
	{
		Coroutines.Run(FusionAudio.PostMusicSoundEvent(this.level, true));
		base.Finish();
	}

	// Token: 0x04003C31 RID: 15409
	public FusionAudio.eDungeonMusicLevel level;

	// Token: 0x04003C32 RID: 15410
	public bool doPlay = true;
}
