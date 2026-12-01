using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000991 RID: 2449
public class GeneralBarkLogic : FusionScreenUI
{
	// Token: 0x17000C3D RID: 3133
	// (get) Token: 0x06004A2B RID: 18987 RVA: 0x0017ED80 File Offset: 0x0017CF80
	public override bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06004A2C RID: 18988 RVA: 0x0017ED84 File Offset: 0x0017CF84
	public static void CreateLevelBark(string message, float delayTime = 0f)
	{
		GeneralBarkLogic.CreateLevelBarkLocalized(GlobalStringData.GetLocalizedString(message, true), delayTime);
	}

	// Token: 0x06004A2D RID: 18989 RVA: 0x0017ED94 File Offset: 0x0017CF94
	public static void CreateLevelBarkLocalized(string message, float delayTime = 0f)
	{
		if (string.IsNullOrEmpty(message))
		{
			return;
		}
		GeneralBarkLogic.CreateLevelBark(new GeneralBarkLogic.BarkData
		{
			barkMessage = message,
			barkDelayTime = delayTime,
			onHud = false,
			isLarge = false,
			color = null
		});
	}

	// Token: 0x06004A2E RID: 18990 RVA: 0x0017EDEC File Offset: 0x0017CFEC
	public static void CreateLevelBark(GeneralBarkLogic.BarkData data)
	{
		GeneralBarkLogic._messageQueue.Enqueue(data);
		GeneralBarkLogic.ShowNext();
	}

	// Token: 0x06004A2F RID: 18991 RVA: 0x0017EE00 File Offset: 0x0017D000
	public static void HideCurrentBark(bool skipFadeOut = false)
	{
		if (GeneralBarkLogic._currentBark != null && GeneralBarkLogic._currentBark._delayTime < 0f)
		{
			if (skipFadeOut)
			{
				GeneralBarkLogic._currentBark.EndCurrentBarkAndTryShowNext();
			}
			else
			{
				GeneralBarkLogic._currentBark.StartCoroutine(GeneralBarkLogic._currentBark.Remove());
			}
		}
	}

	// Token: 0x06004A30 RID: 18992 RVA: 0x0017EE5C File Offset: 0x0017D05C
	private static void ShowNext()
	{
		if (GeneralBarkLogic._messageQueue.Count > 0 && GeneralBarkLogic._currentBark == null)
		{
			GeneralBarkLogic.BarkData barkData = GeneralBarkLogic._messageQueue.Peek();
			string resourcePath = (!barkData.isLarge) ? "UIPrefabs/GlobalUI_Elements/UI_GeneralBark_Container" : "UIPrefabs/GlobalUI_Elements/UI_GeneralBarkLarge_Container";
			GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace(resourcePath, (!barkData.onHud) ? UIHierarchyHelper.eUIType.NewPanel : UIHierarchyHelper.eUIType.Dynamic, new UIAnchor.Side?(UIAnchor.Side.Center), true);
			if (gameObject == null)
			{
				return;
			}
			barkData = GeneralBarkLogic._messageQueue.Dequeue();
			GeneralBarkLogic component = gameObject.GetComponent<GeneralBarkLogic>();
			component.SetBarkPanel(barkData.barkMessage, barkData.barkDelayTime, barkData.color);
			GeneralBarkLogic._currentBark = component;
		}
	}

	// Token: 0x06004A31 RID: 18993 RVA: 0x0017EF18 File Offset: 0x0017D118
	private static void EndCurrentBark()
	{
		if (null != GeneralBarkLogic._currentBark)
		{
			GeneralBarkLogic._currentBark.Close();
			GeneralBarkLogic._currentBark = null;
		}
	}

	// Token: 0x06004A32 RID: 18994 RVA: 0x0017EF48 File Offset: 0x0017D148
	public static void EndCurrentBarkAndClearPending()
	{
		GeneralBarkLogic.EndCurrentBark();
		GeneralBarkLogic._messageQueue.Clear();
	}

	// Token: 0x06004A33 RID: 18995 RVA: 0x0017EF5C File Offset: 0x0017D15C
	private void SetBarkPanel(string message, float delayTime, Color? color)
	{
		this._messageLabel.LiteralText = message;
		this._delayTime = delayTime;
		if (color != null)
		{
			this._messageLabel.gradientBottom = color.Value;
		}
	}

	// Token: 0x06004A34 RID: 18996 RVA: 0x0017EF9C File Offset: 0x0017D19C
	private IEnumerator Start()
	{
		EventManager.instance.AddListener<LevelEndEvent>(new EventManager.EventDelegate<LevelEndEvent>(this.OnLevelEnd), 0);
		while (UIWindowingSystem.Instance.IsLocked)
		{
			yield return null;
		}
		UITweenActivator tween = new UITweenActivator(base.gameObject, 0, false);
		tween.PlayForward();
		while (tween.IsRunning)
		{
			yield return null;
		}
		if (this._delayTime >= 0f)
		{
			yield return new WaitForSeconds(this._delayTime);
			base.StartCoroutine(this.Remove());
			yield break;
		}
		yield break;
	}

	// Token: 0x06004A35 RID: 18997 RVA: 0x0017EFB8 File Offset: 0x0017D1B8
	private IEnumerator Remove()
	{
		UITweenActivator endTween = new UITweenActivator(base.gameObject, 1, false);
		endTween.PlayForward();
		while (endTween.IsRunning)
		{
			yield return null;
		}
		this.EndCurrentBarkAndTryShowNext();
		yield break;
	}

	// Token: 0x06004A36 RID: 18998 RVA: 0x0017EFD4 File Offset: 0x0017D1D4
	private void EndCurrentBarkAndTryShowNext()
	{
		GeneralBarkLogic.EndCurrentBark();
		GeneralBarkLogic.ShowNext();
	}

	// Token: 0x06004A37 RID: 18999 RVA: 0x0017EFE0 File Offset: 0x0017D1E0
	protected override void OnDestroy()
	{
		base.OnDestroy();
		EventManager.instance.RemoveListener<LevelEndEvent>(new EventManager.EventDelegate<LevelEndEvent>(this.OnLevelEnd));
	}

	// Token: 0x06004A38 RID: 19000 RVA: 0x0017F000 File Offset: 0x0017D200
	private void OnLevelEnd(LevelEndEvent unused)
	{
		GeneralBarkLogic.EndCurrentBarkAndClearPending();
	}

	// Token: 0x04004F50 RID: 20304
	public UILabel _messageLabel;

	// Token: 0x04004F51 RID: 20305
	private static Queue<GeneralBarkLogic.BarkData> _messageQueue = new Queue<GeneralBarkLogic.BarkData>();

	// Token: 0x04004F52 RID: 20306
	private static GeneralBarkLogic _currentBark = null;

	// Token: 0x04004F53 RID: 20307
	private float _delayTime;

	// Token: 0x02000992 RID: 2450
	public struct BarkData
	{
		// Token: 0x04004F54 RID: 20308
		public string barkMessage;

		// Token: 0x04004F55 RID: 20309
		public float barkDelayTime;

		// Token: 0x04004F56 RID: 20310
		public bool onHud;

		// Token: 0x04004F57 RID: 20311
		public bool isLarge;

		// Token: 0x04004F58 RID: 20312
		public Color? color;
	}
}
