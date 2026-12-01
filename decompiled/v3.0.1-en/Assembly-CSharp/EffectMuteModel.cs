using System;

// Token: 0x02000530 RID: 1328
[EffectModel(typeof(EffectMute), typeof(IEffectReceiverComponent), "Mute Effect", "Mutes specified audio on owner.", "F64A8A")]
[Serializable]
public class EffectMuteModel : EffectModel
{
	// Token: 0x04003457 RID: 13399
	[Parameter("Mute Auto-Attacks", "")]
	public bool muteAutoAttacks;
}
