using System;
using UnityEngine;

// Token: 0x02000493 RID: 1171
public class FusionButtonSound : MonoBehaviour
{
	// Token: 0x060025F8 RID: 9720 RVA: 0x000E44F4 File Offset: 0x000E26F4
	private void OnClick()
	{
		if (this.trigger == FusionButtonSound.Trigger.OnClick)
		{
			this.PostEvent();
		}
	}

	// Token: 0x060025F9 RID: 9721 RVA: 0x000E4508 File Offset: 0x000E2708
	private void OnPress(bool pressed)
	{
		if (pressed && this.trigger == FusionButtonSound.Trigger.OnPress)
		{
			this.PostEvent();
		}
		if (!pressed && this.trigger == FusionButtonSound.Trigger.OnRelease)
		{
			this.PostEvent();
		}
	}

	// Token: 0x060025FA RID: 9722 RVA: 0x000E4548 File Offset: 0x000E2748
	private void PostEvent()
	{
		FusionAudio.PostEvent(this.audioEvent, base.gameObject);
	}

	// Token: 0x040030E0 RID: 12512
	public FusionButtonSound.Trigger trigger;

	// Token: 0x040030E1 RID: 12513
	[HideInInspector]
	public FusionAudio.eEvent audioEvent = FusionAudio.eEvent.SFX_UI_ButtonClick;

	// Token: 0x02000494 RID: 1172
	public enum Trigger
	{
		// Token: 0x040030E3 RID: 12515
		OnClick,
		// Token: 0x040030E4 RID: 12516
		OnPress,
		// Token: 0x040030E5 RID: 12517
		OnRelease
	}
}
