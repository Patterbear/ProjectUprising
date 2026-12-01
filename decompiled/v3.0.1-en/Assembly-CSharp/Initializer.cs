using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000457 RID: 1111
public class Initializer : MonoBehaviour
{
	// Token: 0x060023A7 RID: 9127 RVA: 0x000D8870 File Offset: 0x000D6A70
	private void Awake()
	{
		float num = (float)Screen.width / (float)Screen.height;
		if (num > 1.35f)
		{
			UIRoot component = base.GetComponent<UIRoot>();
			component.minimumHeight = this.rootMinimumHeight;
			component.maximumHeight = this.rootMaximumHeight;
		}
		Initializer._currentInstance = this;
		this.SetupLoadingStatus();
	}

	// Token: 0x060023A8 RID: 9128 RVA: 0x000D88C4 File Offset: 0x000D6AC4
	public void OnDestroy()
	{
		Initializer._currentInstance = null;
	}

	// Token: 0x060023A9 RID: 9129 RVA: 0x000D88CC File Offset: 0x000D6ACC
	public void Start()
	{
		this.BeginLogoParade();
	}

	// Token: 0x060023AA RID: 9130 RVA: 0x000D88D4 File Offset: 0x000D6AD4
	private void BeginLogoParade()
	{
		if (this._logoParade == null)
		{
			UILogoParade._isParadeComplete = true;
			this.OnParadeComplete();
		}
		else
		{
			this._loadingScreen.gameObject.SetActive(false);
			this._logoParade.Begin(new System.Action(this.OnParadeComplete));
		}
		base.StartCoroutine(this.SpinInPlace());
	}

	// Token: 0x060023AB RID: 9131 RVA: 0x000D8938 File Offset: 0x000D6B38
	private void OnParadeComplete()
	{
		this._loadingScreen.gameObject.SetActive(true);
	}

	// Token: 0x060023AC RID: 9132 RVA: 0x000D894C File Offset: 0x000D6B4C
	private IEnumerator SpinInPlace()
	{
		yield return new WaitForEndOfFrame();
		Assets.LoadLevelAdditive("GameEngine", null);
		yield break;
	}

	// Token: 0x060023AD RID: 9133 RVA: 0x000D8960 File Offset: 0x000D6B60
	private void SetupLoadingStatus()
	{
		Initializer.HideConnectingText();
		Initializer.HideLoadingProgress();
	}

	// Token: 0x060023AE RID: 9134 RVA: 0x000D896C File Offset: 0x000D6B6C
	public static void ShowConnectingText()
	{
		if (Initializer._currentInstance != null)
		{
			Initializer.SetVisible<UIWidget>(Initializer._currentInstance._connectingBG, true);
		}
	}

	// Token: 0x060023AF RID: 9135 RVA: 0x000D899C File Offset: 0x000D6B9C
	public static void HideConnectingText()
	{
		if (Initializer._currentInstance != null)
		{
			Initializer.SetVisible<UIWidget>(Initializer._currentInstance._connectingBG, false);
		}
	}

	// Token: 0x060023B0 RID: 9136 RVA: 0x000D89CC File Offset: 0x000D6BCC
	public static void SetConnectingText(string text)
	{
		if (Initializer._currentInstance != null && Initializer._currentInstance._connectingStatus != null)
		{
			Initializer._currentInstance._connectingStatus.text = text;
		}
	}

	// Token: 0x060023B1 RID: 9137 RVA: 0x000D8A04 File Offset: 0x000D6C04
	public static void ShowLoadingProgress()
	{
		if (Initializer._currentInstance != null)
		{
			Initializer.SetVisible<UIWidget>(Initializer._currentInstance._progressBG, true);
		}
	}

	// Token: 0x060023B2 RID: 9138 RVA: 0x000D8A34 File Offset: 0x000D6C34
	public static void HideLoadingProgress()
	{
		if (Initializer._currentInstance != null)
		{
			Initializer.SetVisible<UIWidget>(Initializer._currentInstance._progressBG, false);
		}
	}

	// Token: 0x060023B3 RID: 9139 RVA: 0x000D8A64 File Offset: 0x000D6C64
	public static void SetLoadingProgress(float progress, string overrideText = null)
	{
		if (Initializer._currentInstance != null && Initializer._currentInstance._progressBar != null && Initializer._currentInstance._progressPercent != null)
		{
			progress = Mathf.Clamp(progress, 0f, 1f);
			if (string.IsNullOrEmpty(overrideText))
			{
				Initializer._currentInstance._progressPercent.text = ((int)(progress * 100f)).ToString();
			}
			else
			{
				Initializer._currentInstance._progressPercent.text = overrideText;
			}
			Initializer._currentInstance._progressBar.fillAmount = progress;
		}
	}

	// Token: 0x060023B4 RID: 9140 RVA: 0x000D8B0C File Offset: 0x000D6D0C
	private static void SetVisible<T>(T component, bool show) where T : UIWidget
	{
		if (component != null)
		{
			float num = (!show) ? 0f : 1f;
			if (component.alpha != num)
			{
				component.alpha = num;
			}
		}
	}

	// Token: 0x04002FCB RID: 12235
	public int rootMinimumHeight = 1356;

	// Token: 0x04002FCC RID: 12236
	public int rootMaximumHeight = 1536;

	// Token: 0x04002FCD RID: 12237
	[SerializeField]
	private UILogoParade _logoParade;

	// Token: 0x04002FCE RID: 12238
	[SerializeField]
	private GameObject _loadingScreen;

	// Token: 0x04002FCF RID: 12239
	[SerializeField]
	private UILabel _connectingStatus;

	// Token: 0x04002FD0 RID: 12240
	[SerializeField]
	private UIWidget _connectingBG;

	// Token: 0x04002FD1 RID: 12241
	[SerializeField]
	private UISprite _progressBar;

	// Token: 0x04002FD2 RID: 12242
	[SerializeField]
	private UILabel _progressPercent;

	// Token: 0x04002FD3 RID: 12243
	[SerializeField]
	private UIWidget _progressBG;

	// Token: 0x04002FD4 RID: 12244
	private static Initializer _currentInstance;
}
