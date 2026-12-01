using System;
using EB;

// Token: 0x020003E0 RID: 992
public class MusicSetIntensityLevelEvent : GameEvent
{
	// Token: 0x06002130 RID: 8496 RVA: 0x000D0660 File Offset: 0x000CE860
	public MusicSetIntensityLevelEvent(FusionAudio.eDungeonMusicLevel level, bool doPlay)
	{
		this.Level = level;
		this.DoPlay = doPlay;
		Coroutines.Run(FusionAudio.PostMusicSoundEvent(level, doPlay));
	}

	// Token: 0x170004B2 RID: 1202
	// (get) Token: 0x06002131 RID: 8497 RVA: 0x000D0690 File Offset: 0x000CE890
	// (set) Token: 0x06002132 RID: 8498 RVA: 0x000D0698 File Offset: 0x000CE898
	public FusionAudio.eDungeonMusicLevel Level { get; private set; }

	// Token: 0x170004B3 RID: 1203
	// (get) Token: 0x06002133 RID: 8499 RVA: 0x000D06A4 File Offset: 0x000CE8A4
	// (set) Token: 0x06002134 RID: 8500 RVA: 0x000D06AC File Offset: 0x000CE8AC
	public bool DoPlay { get; private set; }
}
