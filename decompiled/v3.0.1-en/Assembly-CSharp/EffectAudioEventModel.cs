using System;
using UnityEngine;

// Token: 0x02000519 RID: 1305
[EffectModel(typeof(EffectAudioEvent), typeof(IEffectReceiverComponent), "Audio Event", "Send audio event(s) to trigger music and SFX", "B22222")]
[Serializable]
public class EffectAudioEventModel : EffectModel
{
	// Token: 0x06002AD1 RID: 10961 RVA: 0x000FC704 File Offset: 0x000FA904
	public static GameObject GetNewAudioLocatorAt(Vector3 position)
	{
		return (GameObject)ObjectManager.instance.GetNext("AudioLocator", position, Quaternion.identity, string.Empty);
	}

	// Token: 0x06002AD2 RID: 10962 RVA: 0x000FC734 File Offset: 0x000FA934
	public override void Preload()
	{
		ObjectManager.instance.Preload("AudioLocator", string.Empty);
	}

	// Token: 0x0400340E RID: 13326
	[Parameter("Event", "")]
	public FusionAudio.eEvent startEvent;

	// Token: 0x0400340F RID: 13327
	[Parameter("Is Gendered", "")]
	public bool isGendered;

	// Token: 0x04003410 RID: 13328
	[Parameter("Male Event", "")]
	public FusionAudio.eEvent maleEvent;

	// Token: 0x04003411 RID: 13329
	[Parameter("Female Event", "")]
	public FusionAudio.eEvent femaleEvent;

	// Token: 0x04003412 RID: 13330
	[Parameter("Is Class Specific", "")]
	public bool isClassSpecific;

	// Token: 0x04003413 RID: 13331
	[Parameter("Class", "")]
	public eClass charClass;

	// Token: 0x04003414 RID: 13332
	[Parameter("3D Position", "")]
	public EffectAudioEventModel.ePosition audioPosition;

	// Token: 0x0200051A RID: 1306
	public enum ePosition
	{
		// Token: 0x04003416 RID: 13334
		Not_3D,
		// Token: 0x04003417 RID: 13335
		Source,
		// Token: 0x04003418 RID: 13336
		Target
	}
}
