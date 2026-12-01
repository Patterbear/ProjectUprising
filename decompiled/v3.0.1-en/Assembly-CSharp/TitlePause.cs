using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000AB9 RID: 2745
public class TitlePause : MonoBehaviour
{
	// Token: 0x06005447 RID: 21575 RVA: 0x001B2F6C File Offset: 0x001B116C
	private void Awake()
	{
		this.overlay = new UITweenActivator(base.gameObject, 1, true);
		this.overlay.onFinished += delegate()
		{
			if (this == null)
			{
				return;
			}
			if (this.overlay.PlayingForward)
			{
				this._timeSinceTap = 0f;
				base.StartCoroutine(this.WaitHide());
			}
		};
	}

	// Token: 0x06005448 RID: 21576 RVA: 0x001B2FA4 File Offset: 0x001B11A4
	public void Show()
	{
		this.pauseButton.isEnabled = true;
		this.playButton.isEnabled = true;
		if (this._isPaused)
		{
			this.TogglePause();
		}
		else if (!this.overlay.PlayingForward)
		{
			this.overlay.PlayForward();
		}
	}

	// Token: 0x06005449 RID: 21577 RVA: 0x001B2FFC File Offset: 0x001B11FC
	public IEnumerator WaitHide()
	{
		while (this._timeSinceTap < this.screenUpSeconds)
		{
			if (!this._isPaused)
			{
				this._timeSinceTap += Time.deltaTime;
			}
			yield return 0;
		}
		this.Hide();
		yield break;
	}

	// Token: 0x0600544A RID: 21578 RVA: 0x001B3018 File Offset: 0x001B1218
	public void Hide()
	{
		this.pauseButton.isEnabled = false;
		this.playButton.isEnabled = false;
		if (this.overlay.PlayingForward)
		{
			this.overlay.PlayReverse();
		}
	}

	// Token: 0x0600544B RID: 21579 RVA: 0x001B3050 File Offset: 0x001B1250
	public void TogglePause()
	{
		this._isPaused = !this._isPaused;
		this._timeSinceTap = ((!this._isPaused) ? this.screenUpSeconds : 0f);
		this.pauseButton.gameObject.SetActive(!this._isPaused);
		this.playButton.gameObject.SetActive(this._isPaused);
		TitleSequence.SetPaused(this._isPaused);
		GameVars.paused = this._isPaused;
	}

	// Token: 0x040058EF RID: 22767
	public float screenUpSeconds = 5f;

	// Token: 0x040058F0 RID: 22768
	public UIButton pauseButton;

	// Token: 0x040058F1 RID: 22769
	public UIButton playButton;

	// Token: 0x040058F2 RID: 22770
	private UITweenActivator overlay;

	// Token: 0x040058F3 RID: 22771
	private bool _isPaused;

	// Token: 0x040058F4 RID: 22772
	private float _timeSinceTap = -1f;
}
