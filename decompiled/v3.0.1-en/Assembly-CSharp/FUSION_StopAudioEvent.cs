using System;
using HutongGames.PlayMaker;

// Token: 0x020006BC RID: 1724
[ActionCategory("Fusion")]
public class FUSION_StopAudioEvent : FsmStateAction
{
	// Token: 0x06003462 RID: 13410 RVA: 0x001283E4 File Offset: 0x001265E4
	private void OnEnable()
	{
	}

	// Token: 0x06003463 RID: 13411 RVA: 0x001283E8 File Offset: 0x001265E8
	public override void OnEnter()
	{
		FusionAudio.PostEvent(this.eventType, this.gameObject.GameObject.Value, false);
		base.Finish();
	}

	// Token: 0x04003C75 RID: 15477
	public FusionAudio.eEvent eventType;

	// Token: 0x04003C76 RID: 15478
	public FsmOwnerDefault gameObject;
}
