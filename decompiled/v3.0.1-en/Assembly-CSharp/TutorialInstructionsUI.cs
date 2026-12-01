using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000AD4 RID: 2772
public class TutorialInstructionsUI : MonoBehaviour
{
	// Token: 0x17000D83 RID: 3459
	// (get) Token: 0x060054C1 RID: 21697 RVA: 0x001B5564 File Offset: 0x001B3764
	public static bool IsShowing
	{
		get
		{
			return TutorialInstructionsUI._current != null;
		}
	}

	// Token: 0x060054C2 RID: 21698 RVA: 0x001B5574 File Offset: 0x001B3774
	public static void ShowInstructions(string text, UIAnchor.Side side, Vector2 offset, bool isNarrow, bool isDismissable, System.Action onDismiss)
	{
		TutorialInstructionsUI.InstructionsData data = new TutorialInstructionsUI.InstructionsData
		{
			instructionsText = text,
			instructionsSide = side,
			instructionsOffset = offset,
			instructionsIsNarrow = isNarrow,
			instructionsCanDismiss = isDismissable
		};
		TutorialInstructionsUI.ShowInstructions(data);
	}

	// Token: 0x060054C3 RID: 21699 RVA: 0x001B55B8 File Offset: 0x001B37B8
	public static void ShowInstructions(TutorialInstructionsUI.InstructionsData data)
	{
		if (TutorialInstructionsUI._current == null)
		{
			if (UIUtils.IsLoadingScreenUp)
			{
				Coroutines.Run(TutorialInstructionsUI.WaitToCreateWindow(data));
			}
			else
			{
				TutorialInstructionsUI.CreateWindow(data);
			}
		}
		else
		{
			TutorialInstructionsUI._nextData = data;
			TutorialInstructionsUI.HideInstructions(0.5f, false);
		}
	}

	// Token: 0x060054C4 RID: 21700 RVA: 0x001B560C File Offset: 0x001B380C
	private static IEnumerator WaitToCreateWindow(TutorialInstructionsUI.InstructionsData data)
	{
		while (UIUtils.IsLoadingScreenUp)
		{
			yield return null;
		}
		TutorialInstructionsUI.CreateWindow(data);
		yield break;
	}

	// Token: 0x060054C5 RID: 21701 RVA: 0x001B5630 File Offset: 0x001B3830
	public static void HideInstructions(float fadeOutTime = 0.5f, bool clearData = false)
	{
		if (clearData)
		{
			TutorialInstructionsUI._nextData = null;
		}
		if (TutorialInstructionsUI._current != null)
		{
			if (fadeOutTime > 0f)
			{
				TutorialInstructionsUI._current.FadeOut(fadeOutTime);
			}
			else
			{
				TutorialInstructionsUI.Reset();
			}
		}
	}

	// Token: 0x060054C6 RID: 21702 RVA: 0x001B567C File Offset: 0x001B387C
	private static void CreateWindow(TutorialInstructionsUI.InstructionsData data)
	{
		string resourcePath = (data.instructionsSide != UIAnchor.Side.Bottom) ? ((!data.instructionsIsNarrow) ? "UIPrefabs/GlobalUI_Elements/UI_FTEDialogueFloating" : "UIPrefabs/GlobalUI_Elements/UI_FTEDialogueFloatingNarrow") : "UIPrefabs/GlobalUI_Elements/UI_FTEDialogueBottom";
		GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace(resourcePath, UIHierarchyHelper.eUIType.NewPanel, new UIAnchor.Side?(data.instructionsSide), false);
		if (gameObject == null)
		{
			return;
		}
		gameObject.transform.localPosition = Vector3.zero;
		TutorialInstructionsUI._current = gameObject.GetComponent<TutorialInstructionsUI>();
		if (data.instructionsSide != UIAnchor.Side.Bottom)
		{
			UIWidget component = gameObject.GetComponent<UIWidget>();
			component.onChange = (UIWidget.OnDimensionsChanged)Delegate.Combine(component.onChange, new UIWidget.OnDimensionsChanged(TutorialInstructionsUI._current.SetOffset));
		}
		TutorialInstructionsUI._current.SetInstructions(data);
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_Pix_Hover, true);
	}

	// Token: 0x060054C7 RID: 21703 RVA: 0x001B574C File Offset: 0x001B394C
	private void SetInstructions(TutorialInstructionsUI.InstructionsData data)
	{
		this._currentData = data;
		string text = GlobalStringData.GetLocalizedString(StringUtils.ReplaceTokens(data.instructionsText), true);
		if (data.extraData != null && data.extraData.Length > 0)
		{
			text = string.Format(text, data.extraData);
		}
		this.instructionsLabel.LiteralText = text;
		TweenAlpha.Begin(base.gameObject, 0.5f, 1f);
		if (this.dismissArrow != null)
		{
			NGUITools.SetActive(this.dismissArrow, data.instructionsCanDismiss);
		}
		NGUITools.SetLayer(base.gameObject, LayerMask.NameToLayer("Front"));
		this.SetOffset();
		base.StartCoroutine(this.TweenInFloatingPix());
	}

	// Token: 0x060054C8 RID: 21704 RVA: 0x001B5804 File Offset: 0x001B3A04
	private IEnumerator TweenInFloatingPix()
	{
		if (!UIConstants.UsePixInTutorial)
		{
			yield break;
		}
		yield return null;
		if (TutorialInstructionsUI._floatingPix == null)
		{
			GameObject pixPrefab = Assets.Load<GameObject>("Bundles/VFX/FX_UI_Buttons/FX_UI_Pix_Winged");
			GameObject pixObject = UnityEngine.Object.Instantiate<GameObject>(pixPrefab);
			Assets.Unload(pixPrefab);
			TutorialInstructionsUI._floatingPix = new GameObject("Pix_Holder");
			TutorialInstructionsUI._floatingPix.transform.parent = UIHierarchyHelper.Instance.dynamicContainer.transform;
			TutorialInstructionsUI._floatingPix.transform.localScale = 768f * Vector3.one;
			TutorialInstructionsUI._floatingPix.transform.position = TutorialInstructionsUI._current.pixHolder.transform.position;
			pixObject.transform.parent = TutorialInstructionsUI._floatingPix.transform;
			pixObject.transform.localPosition = Vector3.zero;
			pixObject.transform.localScale = Vector3.one;
		}
		else
		{
			TweenPosition.Begin(TutorialInstructionsUI._floatingPix, 0.5f, TutorialInstructionsUI._floatingPix.transform.parent.InverseTransformPoint(TutorialInstructionsUI._current.pixHolder.transform.position));
		}
		yield break;
	}

	// Token: 0x060054C9 RID: 21705 RVA: 0x001B5818 File Offset: 0x001B3A18
	private void FadeOut(float fadeOutTime = 0.5f)
	{
		if (this.fadeAnimation != null)
		{
			this.fadeAnimation.SetInteger("State", 1);
		}
		if (this._ta == null)
		{
			this._ta = TweenAlpha.Begin(base.gameObject, fadeOutTime, 0f);
			this._ta.ignoreTimeScale = false;
		}
		else
		{
			this._ta.tweenFactor = 0f;
			this._ta.to = 0f;
			this._ta.PlayForward();
		}
		EventDelegate eventDelegate = new EventDelegate(new EventDelegate.Callback(this.TextFadeOutEnded));
		eventDelegate.oneShot = true;
		this._ta.AddOnFinished(eventDelegate);
	}

	// Token: 0x060054CA RID: 21706 RVA: 0x001B58D0 File Offset: 0x001B3AD0
	private void TextFadeOutEnded()
	{
		if (TutorialInstructionsUI._nextData != null)
		{
			if (this._currentData.instructionsSide == TutorialInstructionsUI._nextData.instructionsSide && this._currentData.instructionsIsNarrow == TutorialInstructionsUI._nextData.instructionsIsNarrow)
			{
				this._ta.tweenFactor = 1f;
				this._ta.from = 1f;
				this._ta.to = 0f;
				this._ta.PlayReverse();
				this.SetInstructions(TutorialInstructionsUI._nextData);
			}
			else
			{
				TutorialInstructionsUI.CreateWindow(TutorialInstructionsUI._nextData);
				UnityEngine.Object.Destroy(base.gameObject);
			}
			TutorialInstructionsUI._nextData = null;
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
			TutorialInstructionsUI._current = null;
		}
	}

	// Token: 0x060054CB RID: 21707 RVA: 0x001B5998 File Offset: 0x001B3B98
	private void SetOffset()
	{
		Vector3 zero = Vector3.zero;
		if (this._currentData.instructionsSide != UIAnchor.Side.Bottom)
		{
			UIWidget component = base.GetComponent<UIWidget>();
			switch (this._currentData.instructionsSide)
			{
			case UIAnchor.Side.BottomLeft:
			case UIAnchor.Side.BottomRight:
			case UIAnchor.Side.Bottom:
				zero.y = component.localSize.y / 2f;
				zero.y += 20f;
				break;
			case UIAnchor.Side.TopLeft:
			case UIAnchor.Side.Top:
			case UIAnchor.Side.TopRight:
				zero.y = -component.localSize.y / 2f;
				zero.y -= 20f;
				break;
			}
			switch (this._currentData.instructionsSide)
			{
			case UIAnchor.Side.BottomLeft:
			case UIAnchor.Side.Left:
			case UIAnchor.Side.TopLeft:
				zero.x = component.localSize.x / 2f;
				zero.x += 20f;
				break;
			case UIAnchor.Side.TopRight:
			case UIAnchor.Side.Right:
			case UIAnchor.Side.BottomRight:
				zero.x = -component.localSize.x / 2f;
				zero.x -= 20f;
				break;
			}
		}
		zero.x += this._currentData.instructionsOffset.x;
		zero.y += this._currentData.instructionsOffset.y;
		TutorialInstructionsUI._current.transform.localPosition = zero;
	}

	// Token: 0x060054CC RID: 21708 RVA: 0x001B5B4C File Offset: 0x001B3D4C
	private static void Reset()
	{
		if (TutorialInstructionsUI._current != null)
		{
			UnityEngine.Object.Destroy(TutorialInstructionsUI._current.gameObject);
		}
		if (TutorialInstructionsUI._floatingPix != null)
		{
			UnityEngine.Object.Destroy(TutorialInstructionsUI._floatingPix);
		}
		TutorialInstructionsUI._nextData = null;
	}

	// Token: 0x040059EE RID: 23022
	private const float BuiltInPadding = 20f;

	// Token: 0x040059EF RID: 23023
	public UILabel instructionsLabel;

	// Token: 0x040059F0 RID: 23024
	public Animator fadeAnimation;

	// Token: 0x040059F1 RID: 23025
	public GameObject dismissArrow;

	// Token: 0x040059F2 RID: 23026
	public GameObject pixHolder;

	// Token: 0x040059F3 RID: 23027
	private TweenAlpha _ta;

	// Token: 0x040059F4 RID: 23028
	private TutorialInstructionsUI.InstructionsData _currentData;

	// Token: 0x040059F5 RID: 23029
	private static TutorialInstructionsUI.InstructionsData _nextData;

	// Token: 0x040059F6 RID: 23030
	private static GameObject _floatingPix;

	// Token: 0x040059F7 RID: 23031
	private static TutorialInstructionsUI _current;

	// Token: 0x02000AD5 RID: 2773
	public class InstructionsData
	{
		// Token: 0x040059F8 RID: 23032
		public string instructionsText;

		// Token: 0x040059F9 RID: 23033
		public Vector2 instructionsOffset;

		// Token: 0x040059FA RID: 23034
		public bool instructionsCanDismiss;

		// Token: 0x040059FB RID: 23035
		public bool instructionsIsNarrow;

		// Token: 0x040059FC RID: 23036
		public UIAnchor.Side instructionsSide;

		// Token: 0x040059FD RID: 23037
		public string[] extraData;
	}
}
