using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000699 RID: 1689
[ActionCategory("Fusion")]
public class FUSION_PostAudioEvent : FsmStateAction
{
	// Token: 0x060033FF RID: 13311 RVA: 0x00126B30 File Offset: 0x00124D30
	private void OnEnable()
	{
	}

	// Token: 0x06003400 RID: 13312 RVA: 0x00126B34 File Offset: 0x00124D34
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
			Debug.LogWarning("FUSION_PostAudioEvent.OnEnter() : eventType has undefined value: " + (int)this.eventType);
		}
		base.Finish();
	}

	// Token: 0x04003C0E RID: 15374
	public FusionAudio.eEvent eventType;

	// Token: 0x04003C0F RID: 15375
	public FsmOwnerDefault gameObject;

	// Token: 0x04003C10 RID: 15376
	public bool shouldPlay = true;

	// Token: 0x04003C11 RID: 15377
	public float drrp;
}
