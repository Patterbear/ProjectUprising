using System;
using System.Collections;
using UnityEngine;

// Token: 0x020009F9 RID: 2553
public class LevelUpStatController : MonoBehaviour
{
	// Token: 0x06004DCE RID: 19918 RVA: 0x00190024 File Offset: 0x0018E224
	public void SetStats(string title, float amount)
	{
		this.titleLabel.text = title;
		this.amountLabel.SetFormattedText("ID_TOKEN_ADD", new object[]
		{
			amount.ToString()
		});
	}

	// Token: 0x06004DCF RID: 19919 RVA: 0x00190060 File Offset: 0x0018E260
	public void SetTweenPos(float delayTime, Action onFinishedCallback)
	{
		this._posTweener = base.gameObject.GetComponent<TweenPosition>();
		this._posTweener.from = base.transform.localPosition + new Vector3(300f, 0f, 0f);
		this._posTweener.to = base.transform.localPosition;
		this._delayTime = delayTime;
		this.activator = new UITweenActivator(base.gameObject, 8, false);
		if (onFinishedCallback != null)
		{
			this.activator.onFinished += onFinishedCallback;
		}
	}

	// Token: 0x06004DD0 RID: 19920 RVA: 0x001900F0 File Offset: 0x0018E2F0
	public void PlayTween()
	{
		base.StartCoroutine(this.PlayTweenCoroutine());
	}

	// Token: 0x06004DD1 RID: 19921 RVA: 0x00190100 File Offset: 0x0018E300
	private IEnumerator PlayTweenCoroutine()
	{
		yield return new WaitForSeconds(this._delayTime);
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_Victory_Stats, true);
		this.activator.PlayForward();
		yield break;
	}

	// Token: 0x0400521E RID: 21022
	public UILabel titleLabel;

	// Token: 0x0400521F RID: 21023
	public UILabel amountLabel;

	// Token: 0x04005220 RID: 21024
	private TweenPosition _posTweener;

	// Token: 0x04005221 RID: 21025
	private float _delayTime;

	// Token: 0x04005222 RID: 21026
	private UITweenActivator activator;
}
