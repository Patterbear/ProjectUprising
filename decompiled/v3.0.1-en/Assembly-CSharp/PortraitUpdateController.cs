using System;
using UnityEngine;

// Token: 0x02000A4C RID: 2636
public class PortraitUpdateController : MonoBehaviour
{
	// Token: 0x0600502A RID: 20522 RVA: 0x0019BE20 File Offset: 0x0019A020
	private void Awake()
	{
		EventManager.instance.AddListener<PlayerPortraitChangedEvent>(new EventManager.EventDelegate<PlayerPortraitChangedEvent>(this.OnPlayerPortraitChanged), 0);
	}

	// Token: 0x0600502B RID: 20523 RVA: 0x0019BE3C File Offset: 0x0019A03C
	private void OnPlayerPortraitChanged(PlayerPortraitChangedEvent evt)
	{
		if (this._waitingForUpdate)
		{
			this.takePortraitButton.isEnabled = true;
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_CameraButton, true);
			this.portraitOverlay.SetActive(true);
			this.portraitOverlayTween.Play(true);
			if (this.portraitUpdateLabel != null)
			{
				this.portraitUpdateLabel.SetActive(true);
			}
			if (this.portraitUpdateLabelTween != null)
			{
				this.portraitUpdateLabelTween.Play(true);
			}
			this._waitingForUpdate = false;
		}
	}

	// Token: 0x0600502C RID: 20524 RVA: 0x0019BEC8 File Offset: 0x0019A0C8
	public void CreateNewPortrait()
	{
		if (this.takePortraitButton.isEnabled)
		{
			CharacterPortraitManager.Instance.TakeCharacterPortrait(CharacterManager.Instance.CurrentCharacter);
			this.takePortraitButton.isEnabled = false;
			this._waitingForUpdate = true;
		}
	}

	// Token: 0x0600502D RID: 20525 RVA: 0x0019BF0C File Offset: 0x0019A10C
	private void OnDestroy()
	{
		EventManager.instance.RemoveListener<PlayerPortraitChangedEvent>(new EventManager.EventDelegate<PlayerPortraitChangedEvent>(this.OnPlayerPortraitChanged));
	}

	// Token: 0x040054C3 RID: 21699
	public UIButton takePortraitButton;

	// Token: 0x040054C4 RID: 21700
	public GameObject portraitOverlay;

	// Token: 0x040054C5 RID: 21701
	public UIPlayTween portraitOverlayTween;

	// Token: 0x040054C6 RID: 21702
	public GameObject portraitUpdateLabel;

	// Token: 0x040054C7 RID: 21703
	public UIPlayTween portraitUpdateLabelTween;

	// Token: 0x040054C8 RID: 21704
	private bool _waitingForUpdate;
}
