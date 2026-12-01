using System;
using System.Collections.Generic;
using System.Globalization;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000B25 RID: 2853
public class UIUtils
{
	// Token: 0x140000FA RID: 250
	// (add) Token: 0x0600573D RID: 22333 RVA: 0x001C1558 File Offset: 0x001BF758
	// (remove) Token: 0x0600573E RID: 22334 RVA: 0x001C1570 File Offset: 0x001BF770
	public static event System.Action onLoadingScreenHidden;

	// Token: 0x17000DD8 RID: 3544
	// (get) Token: 0x0600573F RID: 22335 RVA: 0x001C1588 File Offset: 0x001BF788
	// (set) Token: 0x06005740 RID: 22336 RVA: 0x001C1590 File Offset: 0x001BF790
	public static bool IsInLoadingTransition { get; private set; }

	// Token: 0x17000DD9 RID: 3545
	// (get) Token: 0x06005741 RID: 22337 RVA: 0x001C1598 File Offset: 0x001BF798
	// (set) Token: 0x06005742 RID: 22338 RVA: 0x001C15A0 File Offset: 0x001BF7A0
	public static bool IsLoadingScreenUp { get; private set; }

	// Token: 0x06005743 RID: 22339 RVA: 0x001C15A8 File Offset: 0x001BF7A8
	public static void ShowContentUpdateScreen()
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.textTitle = "ID_UI_MODAL_UPDATEREQUIRED_TITLE";
		uimodalModel.textBody = "ID_UI_CONTENT_UPDATE_BODY";
		uimodalModel.ShowOverLoadingScreen();
		uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_QUIT";
		uimodalModel.buttons[eModalButtons.Accept].color = eButtonColor.Red;
		uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
		uimodalModel.action = delegate(eModalButtons result)
		{
			GameEngine.Instance.ApplicationQuit();
		};
		uimodalModel.CreateAndShow();
	}

	// Token: 0x06005744 RID: 22340 RVA: 0x001C1630 File Offset: 0x001BF830
	public static int CeilOfDivision(int numerator, int denominator)
	{
		return numerator / denominator + ((numerator % denominator != 0) ? 1 : 0);
	}

	// Token: 0x06005745 RID: 22341 RVA: 0x001C1648 File Offset: 0x001BF848
	public static void ShowPlatformSpinner()
	{
		if (!UIUtils._isSpinnerShowing)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			{
				using (AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity"))
				{
					@static.Call("showSpinner", new object[0]);
				}
			}
			UIUtils._isSpinnerShowing = true;
		}
	}

	// Token: 0x06005746 RID: 22342 RVA: 0x001C16E8 File Offset: 0x001BF8E8
	public static void HidePlatformSpinner()
	{
		if (UIUtils._isSpinnerShowing)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			{
				using (AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity"))
				{
					@static.Call("hideSpinner", new object[0]);
				}
			}
			UIUtils._isSpinnerShowing = false;
		}
	}

	// Token: 0x06005747 RID: 22343 RVA: 0x001C1788 File Offset: 0x001BF988
	public static void ShowLoadingScreen(System.Action onReady, string customText = null, TransitionModel transition = null)
	{
		System.Action isReady = delegate()
		{
			if (onReady != null)
			{
				onReady();
			}
		};
		System.Action action = delegate()
		{
			if (UIUtils.loadingScreenInstance != null)
			{
				if (!string.IsNullOrEmpty(customText))
				{
					(UIUtils.loadingScreenInstance.windowable as LoadingLogic).SetLaunchParameter(customText);
				}
				UIUtils.loadingScreenInstance.Open();
				if (transition != null)
				{
					transition.uiToBringToFront = UIUtils.loadingScreenInstance.windowObject;
				}
				TransitionUIController transitionUIController = (transition == null) ? null : TransitionUIController.ShowTransition(transition);
				if (transitionUIController != null)
				{
					UIUtils.transitionInstance = transitionUIController;
					UIUtils.IsInLoadingTransition = true;
					UnityEngine.Object.DontDestroyOnLoad(transitionUIController.gameObject);
					transitionUIController.onComplete += delegate()
					{
						UIUtils.IsInLoadingTransition = false;
						isReady();
					};
				}
				else
				{
					isReady();
				}
				UIUtils.IsLoadingScreenUp = true;
			}
			else
			{
				isReady();
			}
		};
		FusionAudio.ResetAudio();
		if (UIUtils.loadingScreenInstance == null || UIUtils.loadingScreenInstance.windowable == null)
		{
			UIUtils.PreloadLoadingScreen(action);
		}
		else
		{
			action();
		}
		if (UIUtils.loadingScreenInstance != null && UIUtils.loadingScreenInstance.windowable != null && transition is LightspeedTransitionModel)
		{
			LoadingLogic loadingLogic = UIUtils.loadingScreenInstance.windowable as LoadingLogic;
			if (loadingLogic != null)
			{
				loadingLogic.SetLoadingScreen(new GlobalUIData.LoadingScreenSettings
				{
					type = GlobalUIData.eLoadingScreenType.NONE
				});
			}
		}
	}

	// Token: 0x06005748 RID: 22344 RVA: 0x001C1858 File Offset: 0x001BFA58
	public static void PreloadLoadingScreen(System.Action onReady)
	{
		if (UIHierarchyHelper.Instance != null && (UIUtils.loadingScreenInstance == null || UIUtils.loadingScreenInstance.windowable == null))
		{
			GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace(UIWindowingSystem.Instance.loadingScreenPrefabPath, UIHierarchyHelper.eUIType.None, null, false);
			if (gameObject != null)
			{
				LoadingLogic component = gameObject.GetComponent<LoadingLogic>();
				UIUtils.loadingScreenInstance = component.Window;
				component.NotifyOnReady(onReady);
				return;
			}
		}
		if (onReady != null)
		{
			onReady();
		}
	}

	// Token: 0x06005749 RID: 22345 RVA: 0x001C18E0 File Offset: 0x001BFAE0
	public static void UnloadAssets()
	{
		Assets.UnloadDynamicBundles();
		Assets.UnloadUnusedAssets();
	}

	// Token: 0x0600574A RID: 22346 RVA: 0x001C18F0 File Offset: 0x001BFAF0
	public static void HideLoadingScreen(TransitionModel transition = null)
	{
		UIUtils.HideLoadingScreenInternal(transition, true);
	}

	// Token: 0x0600574B RID: 22347 RVA: 0x001C18FC File Offset: 0x001BFAFC
	public static void HideLoadingScreenWithoutUnload(TransitionModel transition = null)
	{
		UIUtils.HideLoadingScreenInternal(transition, false);
	}

	// Token: 0x0600574C RID: 22348 RVA: 0x001C1908 File Offset: 0x001BFB08
	private static void HideLoadingScreenInternal(TransitionModel transition, bool unloadAssets)
	{
		UnityEngine.Debug.LogError("[YYY] Hiding loading");
		if (UIUtils.transitionInstance == null)
		{
			UIUtils.transitionInstance = null;
		}
		else
		{
			UIUtils.transitionInstance.Close();
		}
		if (unloadAssets)
		{
			UIUtils.UnloadAssets();
		}
		if (UIUtils.loadingScreenInstance != null && UIUtils.loadingScreenInstance.windowObject != null)
		{
			TransitionUIController transitionUIController = (transition == null) ? null : TransitionUIController.ShowTransition(transition);
			LoadingLogic component = UIUtils.loadingScreenInstance.windowObject.GetComponent<LoadingLogic>();
			if (component != null)
			{
				if (transitionUIController == null)
				{
					component.ShouldFade = true;
				}
				else
				{
					component.ShouldFade = false;
				}
			}
			System.Action action = delegate()
			{
				UIUtils.HidePlatformSpinner();
				if (UIUtils.loadingScreenInstance != null)
				{
					UIUtils.loadingScreenInstance.Close();
					UIUtils.loadingScreenInstance = null;
				}
				if (UIUtils.onLoadingScreenHidden != null)
				{
					UIUtils.onLoadingScreenHidden();
				}
			};
			if (transitionUIController != null)
			{
				UIUtils.IsInLoadingTransition = true;
				transitionUIController.onReady += action;
				transitionUIController.onComplete += delegate()
				{
					UIUtils.IsLoadingScreenUp = false;
					UIUtils.IsInLoadingTransition = false;
				};
			}
			else
			{
				action();
				UIUtils.IsLoadingScreenUp = false;
			}
		}
		else
		{
			UIUtils.loadingScreenInstance = null;
		}
	}

	// Token: 0x0600574D RID: 22349 RVA: 0x001C1A34 File Offset: 0x001BFC34
	public static LoadingLogic GetLoadingScreenInstance()
	{
		if (UIUtils.loadingScreenInstance != null && UIUtils.loadingScreenInstance.windowObject != null)
		{
			return UIUtils.loadingScreenInstance.windowObject.GetComponent<LoadingLogic>();
		}
		return null;
	}

	// Token: 0x0600574E RID: 22350 RVA: 0x001C1A74 File Offset: 0x001BFC74
	public static bool IsStackableASpiritScene(IWindowable windowable)
	{
		return windowable is RelicShopUI || windowable is RelicRevealUI;
	}

	// Token: 0x0600574F RID: 22351 RVA: 0x001C1A90 File Offset: 0x001BFC90
	public static GameObject Insert(UIWidget itemImage, string prefabPath)
	{
		if (itemImage == null)
		{
			return null;
		}
		UIInsert uiinsert = NGUITools.AddChild<UIInsert>(itemImage.gameObject);
		uiinsert.transform.localScale = 768f * Vector3.one;
		uiinsert.Depth = itemImage.depth + 1;
		return uiinsert.LoadFromPrefab(prefabPath);
	}

	// Token: 0x06005750 RID: 22352 RVA: 0x001C1AE8 File Offset: 0x001BFCE8
	public static void CloseParentWindow(GameObject gameObject)
	{
		Window window = UIUtils.FindParentWindow(gameObject);
		if (window != null)
		{
			window.Close();
		}
	}

	// Token: 0x06005751 RID: 22353 RVA: 0x001C1B0C File Offset: 0x001BFD0C
	public static Window FindParentWindow(GameObject gameObject)
	{
		IWindowable windowable = gameObject.GetComponentInParent(typeof(IWindowable)) as IWindowable;
		if (windowable != null)
		{
			return windowable.Window;
		}
		return null;
	}

	// Token: 0x06005752 RID: 22354 RVA: 0x001C1B40 File Offset: 0x001BFD40
	public static void SetButtonColor(UIButton button, eButtonColor color)
	{
		string text;
		string text2;
		string disabledSprite;
		color.GetButtonSpriteNames(out text, out text2, out disabledSprite);
		button.normalSprite = text;
		button.hoverSprite = text2;
		button.pressedSprite = text2;
		button.disabledSprite = disabledSprite;
		UISprite component = button.GetComponent<UISprite>();
		if (component != null)
		{
			component.spriteName = text;
		}
	}

	// Token: 0x06005753 RID: 22355 RVA: 0x001C1B90 File Offset: 0x001BFD90
	public static void SetChildSpritesColor(UIButton button, Color color)
	{
		button.defaultColor = color;
		UISprite[] componentsInChildren = button.GetComponentsInChildren<UISprite>();
		foreach (UISprite uisprite in componentsInChildren)
		{
			uisprite.color = color;
		}
	}

	// Token: 0x06005754 RID: 22356 RVA: 0x001C1BCC File Offset: 0x001BFDCC
	public static void SetTabButtonColors(GameObject buttonObj, bool selected)
	{
		if (buttonObj == null)
		{
			return;
		}
		UIButton component = buttonObj.GetComponent<UIButton>();
		if (component == null)
		{
			return;
		}
		UILabel componentInChildren = buttonObj.GetComponentInChildren<UILabel>();
		if (componentInChildren == null)
		{
			return;
		}
		if (!component.isEnabled)
		{
			componentInChildren.color = Color.white;
			return;
		}
		UIUtils.SetButtonColor(component, (!selected) ? eButtonColor.Blue : eButtonColor.Orange);
		componentInChildren.color = ((!selected) ? new Color(0.1764706f, 0.7176471f, 0.95686275f) : Color.white);
	}

	// Token: 0x06005755 RID: 22357 RVA: 0x001C1C64 File Offset: 0x001BFE64
	public static string GetLocalizedAvailableInText(int timestamp)
	{
		return UIUtils.GetLocalizedCountdown(timestamp, "ID_UI_AVAILABLE_IN");
	}

	// Token: 0x06005756 RID: 22358 RVA: 0x001C1C74 File Offset: 0x001BFE74
	public static string GetLocalizedCountdown(int timestamp, string formattableStringId)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds((double)(timestamp - EB.Time.Now));
		string arg;
		if (timeSpan.Days == 0)
		{
			if (timeSpan.Hours >= 2)
			{
				arg = string.Format(GlobalStringData.GetLocalizedString("ID_UI_Guild_Time_Hours", true), timeSpan.Hours + 1);
			}
			else
			{
				arg = string.Format(GlobalStringData.GetLocalizedString("ID_UI_SPIRITMISSIONS_ENDSIN", true), timeSpan.Hours, timeSpan.Minutes.ToString("D2"), timeSpan.Seconds.ToString("D2"));
			}
		}
		else
		{
			arg = string.Format(GlobalStringData.GetLocalizedString("ID_UI_DAY_AMOUNT", true), timeSpan.Days + 1);
		}
		return string.Format(GlobalStringData.GetLocalizedString(formattableStringId, true), arg);
	}

	// Token: 0x06005757 RID: 22359 RVA: 0x001C1D44 File Offset: 0x001BFF44
	public static string GetLocalizedEndsInTextFromPosix(int endTimestamp, bool showDays = false)
	{
		return UIUtils.GetLocalizedEndsInText(EB.Time.FromPosixTime(endTimestamp), showDays);
	}

	// Token: 0x06005758 RID: 22360 RVA: 0x001C1D54 File Offset: 0x001BFF54
	public static string GetLocalizedEndsInText(DateTime expirationTimeUtc, bool showDays = false)
	{
		return UIUtils.GetLocalizedEndsInText(expirationTimeUtc.Subtract(DateTime.UtcNow), showDays);
	}

	// Token: 0x06005759 RID: 22361 RVA: 0x001C1D68 File Offset: 0x001BFF68
	public static string GetLocalizedEndsInText(int secondsLeft, bool showDays = false)
	{
		return UIUtils.GetLocalizedEndsInText(TimeSpan.FromSeconds((double)secondsLeft), showDays);
	}

	// Token: 0x0600575A RID: 22362 RVA: 0x001C1D78 File Offset: 0x001BFF78
	public static string GetLocalizedEndsInText(TimeSpan timeLeft, bool showDays = false)
	{
		if (showDays && timeLeft.Days > 0)
		{
			if (UIUtils._endsInDaysUnformattedText == null)
			{
				UIUtils._endsInDaysUnformattedText = GlobalStringData.GetLocalizedString("ID_UI_DAY_AMOUNT", true);
			}
			return string.Format(UIUtils._endsInDaysUnformattedText, (timeLeft.TotalDays <= (double)timeLeft.Days) ? timeLeft.Days.ToString() : (timeLeft.Days + 1).ToString());
		}
		if (timeLeft.TotalSeconds > 0.0)
		{
			if (UIUtils._endsInUnformattedText == null)
			{
				UIUtils._endsInUnformattedText = GlobalStringData.GetLocalizedString("ID_UI_SPIRITMISSIONS_ENDSIN", true);
			}
			return string.Format(UIUtils._endsInUnformattedText, ((int)timeLeft.TotalHours).ToString("00"), timeLeft.Minutes.ToString("00"), timeLeft.Seconds.ToString("00"));
		}
		if (UIUtils._expiredText == null)
		{
			UIUtils._expiredText = GlobalStringData.GetLocalizedString("ID_UI_SHOP_EXPIRED", true);
		}
		return UIUtils._expiredText;
	}

	// Token: 0x0600575B RID: 22363 RVA: 0x001C1E90 File Offset: 0x001C0090
	public static void ShowSuccessfulPurchaseModal(List<RedeemerItem> redeemers)
	{
		if (redeemers != null)
		{
			redeemers.RemoveAll((RedeemerItem it) => it.IsRecurring());
			redeemers.RemoveAll((RedeemerItem it) => it.Action.Equals("spend"));
		}
		UIModalModel uimodalModel;
		if (redeemers != null && redeemers.Count > 0 && (redeemers.Count > 1 || redeemers[0].GetPrizeType() != PrizeData.PrizeType.CharacterShards))
		{
			uimodalModel = new UIModalShopPackageModel
			{
				redeemers = redeemers
			};
		}
		else
		{
			uimodalModel = new UIModalModel();
			uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
		}
		uimodalModel.textBody = "ID_UI_PurchaseSuccessfulModal_Body";
		uimodalModel.textTitle = "ID_UI_PurchaseSuccessfulModal_Title";
		uimodalModel.CreateAndShow();
	}

	// Token: 0x0600575C RID: 22364 RVA: 0x001C1F5C File Offset: 0x001C015C
	public static int LineCount(UILabel label)
	{
		int num = 1;
		foreach (char c in label.processedText)
		{
			if (c == '\n')
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x0600575D RID: 22365 RVA: 0x001C1FA0 File Offset: 0x001C01A0
	public static string FormatPercentageString(int number)
	{
		return UIUtils.FormatPercentageString(number.ToString());
	}

	// Token: 0x0600575E RID: 22366 RVA: 0x001C1FB0 File Offset: 0x001C01B0
	public static string FormatPercentageString(string number)
	{
		return string.Format(GlobalStringData.GetLocalizedString("ID_TOKEN_PERCENT", true), number);
	}

	// Token: 0x0600575F RID: 22367 RVA: 0x001C1FC4 File Offset: 0x001C01C4
	public static string FormatNumberString(int number)
	{
		return UIUtils.FormatNumberString((long)number);
	}

	// Token: 0x17000DDA RID: 3546
	// (get) Token: 0x06005760 RID: 22368 RVA: 0x001C1FD0 File Offset: 0x001C01D0
	public static CultureInfo CultureInfo
	{
		get
		{
			if (UIUtils._cultureInfo == null)
			{
				try
				{
					UIUtils._cultureInfo = CultureInfo.CreateSpecificCulture(EB.Version.GetLocale().Replace("_", "-"));
				}
				catch (ArgumentException)
				{
					UIUtils._cultureInfo = Localizer.GetCultureInfo();
				}
			}
			return UIUtils._cultureInfo;
		}
	}

	// Token: 0x06005761 RID: 22369 RVA: 0x001C203C File Offset: 0x001C023C
	public static string FormatNumberString(long number)
	{
		if (number < 1000L)
		{
			return number.ToString();
		}
		double num = 1.0;
		string key = string.Empty;
		if (number >= 1000000000L)
		{
			num = 1000000000.0;
			key = "ID_UI_BILLIONS";
		}
		else if (number >= 1000000L)
		{
			num = 1000000.0;
			key = "ID_UI_MILLIONS";
		}
		else if (number >= 1000L)
		{
			num = 1000.0;
			key = "ID_UI_THOUSANDS";
		}
		float num2 = (float)((int)((double)number / num * 10.0)) / 10f;
		return string.Format(GlobalStringData.GetLocalizedString(key, true), num2.ToString());
	}

	// Token: 0x06005762 RID: 22370 RVA: 0x001C20F8 File Offset: 0x001C02F8
	public static string GetFormattedTitle(TitleData titleData, string name, Color titleRGB, Color nameRGB, bool isMultiLine = true)
	{
		string arg = NGUIText.EncodeColor(titleRGB);
		string arg2 = NGUIText.EncodeColor(nameRGB);
		string text = string.Format("[{0}]{1}[-]", arg2, name);
		if (titleData == null)
		{
			return text;
		}
		string prefix = titleData.Prefix;
		string suffix = titleData.Suffix;
		string text2 = string.Format("[{0}]{1}[-]", arg, prefix);
		string text3 = string.Format("[{0}]{1}[-]", arg, suffix);
		if (!string.IsNullOrEmpty(prefix) && string.IsNullOrEmpty(suffix))
		{
			return (!isMultiLine) ? (text2 + " " + text) : (text2 + "\n" + text);
		}
		if (string.IsNullOrEmpty(prefix) && !string.IsNullOrEmpty(suffix))
		{
			return (!isMultiLine) ? (text + " " + text3) : (text + "\n" + text3);
		}
		if (!string.IsNullOrEmpty(prefix) && !string.IsNullOrEmpty(suffix))
		{
			return (!isMultiLine) ? string.Concat(new string[]
			{
				text2,
				" ",
				text,
				" ",
				text3
			}) : string.Concat(new string[]
			{
				text2,
				"\n",
				text,
				"\n",
				text3
			});
		}
		return text;
	}

	// Token: 0x06005763 RID: 22371 RVA: 0x001C2248 File Offset: 0x001C0448
	public static void FlyVFXToUIElement(GameObject element, Vector3 startingPosition, ResourcesReference prefabRef, System.Action onFinished)
	{
		Camera main = Camera.main;
		Camera mainCamera = UICamera.mainCamera;
		if (mainCamera == null || main == null)
		{
			return;
		}
		Vector3 position = main.WorldToScreenPoint(startingPosition);
		position.z = 0f;
		startingPosition = mainCamera.ScreenToWorldPoint(position);
		GameObject gameObject = prefabRef.Value as GameObject;
		GameObject parent = (!(element.transform.parent != null)) ? null : element.transform.parent.gameObject;
		GameObject vfx = NGUITools.AddChild(parent, gameObject);
		vfx.transform.position = startingPosition;
		vfx.transform.localScale = Vector3.one;
		TweenPosition component = vfx.GetComponent<TweenPosition>();
		if (component != null)
		{
			component.from = vfx.transform.localPosition;
			component.to = vfx.transform.parent.InverseTransformPoint(element.transform.position);
			component.PlayForward();
			EventDelegate.Add(component.onFinished, delegate()
			{
				UnityEngine.Object.Destroy(vfx, 0.5f);
				if (onFinished != null)
				{
					onFinished();
				}
			});
		}
		Assets.Unload(gameObject);
	}

	// Token: 0x06005764 RID: 22372 RVA: 0x001C239C File Offset: 0x001C059C
	public static void ShowSystemToast(string message)
	{
		DebugSystem.Log("Showing System Toast: " + message, "Android", LogType.Log);
		AndroidJavaObject context = null;
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		context = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		context.Call("runOnUiThread", new object[]
		{
			new AndroidJavaRunnable(delegate()
			{
				AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("android.widget.Toast");
				AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("makeText", new object[]
				{
					context,
					message,
					0
				});
				androidJavaObject.Call("show", new object[0]);
			})
		});
	}

	// Token: 0x06005765 RID: 22373 RVA: 0x001C241C File Offset: 0x001C061C
	public static string ReplaceUserIDToken(string input)
	{
		return input.Replace("[-USERID-]", Hub.Instance.LoginManager.LocalUserId.ToString());
	}

	// Token: 0x04005BD7 RID: 23511
	private const string _coloredText = "[{0}]{1}[-]";

	// Token: 0x04005BD8 RID: 23512
	public static readonly Color titleColor = new Color(1f, 0.7647f, 0f);

	// Token: 0x04005BD9 RID: 23513
	private static Window loadingScreenInstance;

	// Token: 0x04005BDA RID: 23514
	private static TransitionUIController transitionInstance;

	// Token: 0x04005BDB RID: 23515
	private static string _endsInUnformattedText = null;

	// Token: 0x04005BDC RID: 23516
	private static string _endsInDaysUnformattedText = null;

	// Token: 0x04005BDD RID: 23517
	private static string _expiredText = null;

	// Token: 0x04005BDE RID: 23518
	public static bool _isSpinnerShowing = false;

	// Token: 0x04005BDF RID: 23519
	public static bool _wasSpinnerShown = false;

	// Token: 0x04005BE0 RID: 23520
	private static CultureInfo _cultureInfo;
}
