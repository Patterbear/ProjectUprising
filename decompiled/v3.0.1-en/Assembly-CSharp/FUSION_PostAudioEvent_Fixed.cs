using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x0200069A RID: 1690
[ActionCategory("Fusion")]
public class FUSION_PostAudioEvent_Fixed : FsmStateAction
{
	// Token: 0x06003402 RID: 13314 RVA: 0x00126BEC File Offset: 0x00124DEC
	private void OnEnable()
	{
	}

	// Token: 0x06003403 RID: 13315 RVA: 0x00126BF0 File Offset: 0x00124DF0
	public override void OnEnter()
	{
		if (Enum.IsDefined(typeof(FusionAudio.eEvent), this.eventType))
		{
			if (this.gameObject.GameObject.Value == null)
			{
				FusionAudio.PostEvent(this.eventType, this.shouldPlay);
			}
			else
			{
				FusionAudio.PostEvent(this.eventType, this.gameObject.GameObject.Value, this.shouldPlay);
			}
		}
		else
		{
			Debug.LogWarning("FUSION_PostAudioEvent_Fixed.OnEnter() : eventType has undefined value: " + (int)this.eventType);
		}
		base.Finish();
	}

	// Token: 0x04003C12 RID: 15378
	public FusionAudio.eEvent eventType;

	// Token: 0x04003C13 RID: 15379
	public FsmOwnerDefault gameObject;

	// Token: 0x04003C14 RID: 15380
	public bool shouldPlay = true;

	// Token: 0x04003C15 RID: 15381
	public float drrp;
}
