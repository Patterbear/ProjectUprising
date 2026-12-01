using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000AFB RID: 2811
public class UILogoParade : MonoBehaviour
{
	// Token: 0x06005604 RID: 22020 RVA: 0x001BB070 File Offset: 0x001B9270
	public void Awake()
	{
		for (int i = 0; i < this._splashScreens.Count; i++)
		{
			this._splashScreens[i].SetActive(false);
		}
	}

	// Token: 0x06005605 RID: 22021 RVA: 0x001BB0AC File Offset: 0x001B92AC
	public void Begin(Action onParadeComplete)
	{
		this._paradeComplete = onParadeComplete;
		if (Application.isEditor && !this._showParadeInEditor)
		{
			this.End();
		}
		else
		{
			base.StartCoroutine("StartParade");
		}
	}

	// Token: 0x06005606 RID: 22022 RVA: 0x001BB0E4 File Offset: 0x001B92E4
	private IEnumerator StartParade()
	{
		if (this._paradeDelayIn > 0.001f)
		{
			yield return new WaitForSeconds(this._paradeDelayIn);
		}
		float transitionTime = this.GetTransitionTime();
		for (int i = 0; i < this._splashScreens.Count; i++)
		{
			this.StartTransitionIn();
			this._splashScreens[i].SetActive(true);
			yield return new WaitForSeconds(this._screenShowDuration - transitionTime);
			if (this._skipFinalTransitionFadeOut && i + 1 == this._splashScreens.Count)
			{
				break;
			}
			this.StartTransitionOut();
			yield return new WaitForSeconds(transitionTime);
			this._splashScreens[i].SetActive(false);
		}
		if (this._paradeDelayOut > 0.001f)
		{
			yield return new WaitForSeconds(this._paradeDelayOut);
		}
		this.End();
		yield break;
	}

	// Token: 0x06005607 RID: 22023 RVA: 0x001BB100 File Offset: 0x001B9300
	public void End()
	{
		base.gameObject.SetActive(false);
		UILogoParade._isParadeComplete = true;
		this._paradeComplete();
	}

	// Token: 0x06005608 RID: 22024 RVA: 0x001BB120 File Offset: 0x001B9320
	private void StartTransitionIn()
	{
		if (this._transitionScreen != null)
		{
			TweenAlpha component = this._transitionScreen.GetComponent<TweenAlpha>();
			if (component != null)
			{
				TweenAlpha.Begin(this._transitionScreen.gameObject, component.duration, 0f);
			}
		}
	}

	// Token: 0x06005609 RID: 22025 RVA: 0x001BB174 File Offset: 0x001B9374
	private void StartTransitionOut()
	{
		if (this._transitionScreen != null)
		{
			TweenAlpha component = this._transitionScreen.GetComponent<TweenAlpha>();
			if (component != null)
			{
				TweenAlpha.Begin(this._transitionScreen.gameObject, component.duration, 1f);
			}
		}
	}

	// Token: 0x0600560A RID: 22026 RVA: 0x001BB1C8 File Offset: 0x001B93C8
	private float GetTransitionTime()
	{
		if (this._transitionScreen != null)
		{
			TweenAlpha component = this._transitionScreen.GetComponent<TweenAlpha>();
			if (component != null)
			{
				return component.duration;
			}
		}
		return 0f;
	}

	// Token: 0x04005AD4 RID: 23252
	[SerializeField]
	private List<GameObject> _splashScreens = new List<GameObject>();

	// Token: 0x04005AD5 RID: 23253
	[SerializeField]
	private float _screenShowDuration = 3f;

	// Token: 0x04005AD6 RID: 23254
	[SerializeField]
	private UITexture _transitionScreen;

	// Token: 0x04005AD7 RID: 23255
	[SerializeField]
	private float _paradeDelayIn;

	// Token: 0x04005AD8 RID: 23256
	[SerializeField]
	private float _paradeDelayOut;

	// Token: 0x04005AD9 RID: 23257
	[SerializeField]
	private bool _showParadeInEditor;

	// Token: 0x04005ADA RID: 23258
	[SerializeField]
	private bool _skipFinalTransitionFadeOut;

	// Token: 0x04005ADB RID: 23259
	public static bool _isParadeComplete;

	// Token: 0x04005ADC RID: 23260
	private Action _paradeComplete;
}
