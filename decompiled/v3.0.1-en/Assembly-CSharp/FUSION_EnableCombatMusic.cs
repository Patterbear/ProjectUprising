using System;
using HutongGames.PlayMaker;

// Token: 0x0200066D RID: 1645
[ActionCategory("Fusion")]
public class FUSION_EnableCombatMusic : FsmStateAction
{
	// Token: 0x0600338E RID: 13198 RVA: 0x00125098 File Offset: 0x00123298
	public override void OnEnter()
	{
		FusionAudio.EnableCombatMusic = this.doPlay;
		if (!this.doPlay && FusionAudio.LastDungeonMusicEvent != FusionAudio.eEvent.None)
		{
			FusionAudio.ResetAudio();
		}
		base.Finish();
	}

	// Token: 0x04003B88 RID: 15240
	public bool doPlay = true;
}
