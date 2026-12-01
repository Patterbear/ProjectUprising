using System;
using HutongGames.PlayMaker;

// Token: 0x020006C9 RID: 1737
[ActionCategory("Fusion Quest")]
public class Fusion_PostQuestVolumeEntered : FsmStateAction
{
	// Token: 0x06003485 RID: 13445 RVA: 0x00128D0C File Offset: 0x00126F0C
	public override void OnEnter()
	{
		EventManager.instance.Raise(new QuestVolumeEnteredEvent(this.volumeName));
		base.Finish();
	}

	// Token: 0x04003C97 RID: 15511
	public string volumeName = string.Empty;
}
