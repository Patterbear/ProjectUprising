using System;
using UnityEngine;

// Token: 0x02000215 RID: 533
public class AudioEventListener : MonoBehaviour
{
	// Token: 0x0600125B RID: 4699 RVA: 0x0008C704 File Offset: 0x0008A904
	public void OnTitleSequenceSoundTrack()
	{
		FusionAudio.PostEvent(TitleSequence.currentTitleSequence.GetSequenceAudioEvent(), true);
	}

	// Token: 0x0600125C RID: 4700 RVA: 0x0008C718 File Offset: 0x0008A918
	public void OnTileSequenceShip()
	{
		FusionAudio.PostEvent(TitleSequence.currentTitleSequence.GetShipAudioEvent(), true);
	}

	// Token: 0x0600125D RID: 4701 RVA: 0x0008C72C File Offset: 0x0008A92C
	public void OnTitleSequenceCloudCityFallingIntro()
	{
		FusionAudio.PostEvent(FusionAudio.eEvent.Music_Cinematic_CloudCityFalling_Intro, true);
	}

	// Token: 0x0600125E RID: 4702 RVA: 0x0008C73C File Offset: 0x0008A93C
	public void OnTitleSequenceCloudCityFallingOrch()
	{
		FusionAudio.PostEvent(FusionAudio.eEvent.Music_Cinematic_CloudCityFalling_Orch, true);
	}
}
