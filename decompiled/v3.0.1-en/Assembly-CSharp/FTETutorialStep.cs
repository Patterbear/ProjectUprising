using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200091D RID: 2333
[System.Serializable]
public class FTETutorialStep
{
	// Token: 0x17000BB8 RID: 3000
	// (get) Token: 0x0600464A RID: 17994 RVA: 0x00169CA8 File Offset: 0x00167EA8
	public bool ShowText
	{
		get
		{
			return !string.IsNullOrEmpty(this.textToDisplay);
		}
	}

	// Token: 0x0600464B RID: 17995 RVA: 0x00169CB8 File Offset: 0x00167EB8
	public TutorialInstructionsUI.InstructionsData GetInstructionsData(string[] extraData = null)
	{
		return new TutorialInstructionsUI.InstructionsData
		{
			instructionsText = this.textToDisplay,
			instructionsSide = this.side,
			instructionsOffset = this.offset,
			instructionsIsNarrow = this.narrow,
			instructionsCanDismiss = (this.dismissEvent == eTutorialEventType.Tap),
			extraData = extraData
		};
	}

	// Token: 0x0600464C RID: 17996 RVA: 0x00169D14 File Offset: 0x00167F14
	public bool Start(GameObject blocker, out string[] extraData)
	{
		extraData = null;
		if (this.items == null || this.items.Count == 0)
		{
			if (!this.noBlocker)
			{
				this._tutorialSet = new TutorialControlSet(blocker, this.ShowText, this.fadeInTime, this.blockerAlwaysOnTop);
				this.SetupBlocker(blocker, null);
				this._tutorialSet.Display();
			}
			return true;
		}
		GameObject asset = Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_FTEHandPointer");
		this._tutorialSet = new TutorialControlSet(blocker, this.ShowText, this.fadeInTime, this.blockerAlwaysOnTop);
		List<GameObject> list = new List<GameObject>();
		List<GameObject> list2 = new List<GameObject>();
		List<GameObject> list3 = null;
		this._rectangles = new List<GameObject>();
		Window topmost = UIWindowingSystem.Instance.Topmost;
		if (this.items != null)
		{
			for (int i = 0; i < this.items.Count; i++)
			{
				bool flag = false;
				if (this.items[i] != null)
				{
					if (this.items[i].type == FTETutorialElement.eHighlightType.HUD && this.closeWindowsIfAccessingHud)
					{
						UIWindowingSystem.Instance.CloseAllWindows(false);
					}
					int recursionDepth = -1;
					GameObject gameObject = null;
					GameObject gameObject2 = this.items[i].FindTarget(out recursionDepth, out gameObject, out extraData);
					if (gameObject2 != null)
					{
						if (this.items[i].visuals == FTETutorialElement.eHighlightVisuals.VFX)
						{
							list.Add(gameObject2);
						}
						flag = true;
					}
					GameObject gameObject3;
					if ((gameObject3 = gameObject2) == null)
					{
						gameObject3 = list.FindLast((GameObject go) => go != null);
					}
					GameObject gameObject4 = gameObject3;
					if (gameObject4 != null)
					{
						FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_Pix_SparkleButton, true);
						if (this.items[i].highlight && flag)
						{
							if (this.items[i].visuals == FTETutorialElement.eHighlightVisuals.VFX)
							{
								GameObject gameObject5 = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/GlobalUI_Elements/UI_RectangleHighlight", UIHierarchyHelper.eUIType.NewPanel, null, false);
								GameObject gameObject6 = NGUITools.AddChild(gameObject5.transform.parent.gameObject);
								gameObject5.GetComponent<UIFollowTarget>().target = gameObject6.transform;
								UISprite component = gameObject5.GetComponent<UISprite>();
								UISpriteData atlasSprite = component.GetAtlasSprite();
								TweenScale componentInChildren = gameObject4.GetComponentInChildren<TweenScale>();
								Vector3 localScale = Vector3.one;
								if (componentInChildren != null)
								{
									localScale = componentInChildren.transform.localScale;
									componentInChildren.transform.localScale = componentInChildren.from;
								}
								if (gameObject != null)
								{
									gameObject6.transform.parent = gameObject.transform;
									gameObject6.transform.localPosition = Vector3.zero;
								}
								else
								{
									Bounds bounds = this.CalculateRelativeWidgetBounds(gameObject5.transform.parent, gameObject4.transform, false, recursionDepth);
									gameObject6.transform.localPosition = bounds.center + new Vector3((float)(atlasSprite.borderLeft - atlasSprite.borderRight), (float)(atlasSprite.borderBottom - atlasSprite.borderTop), 0f) / 2f;
									gameObject6.transform.parent = gameObject4.transform;
									component.width = Mathf.RoundToInt(bounds.size.x) + atlasSprite.borderLeft + atlasSprite.borderRight;
									component.height = Mathf.RoundToInt(bounds.size.y) + atlasSprite.borderTop + atlasSprite.borderBottom;
								}
								if (componentInChildren != null)
								{
									componentInChildren.transform.localScale = localScale;
								}
								list2.Add(gameObject5);
								this._rectangles.Add(gameObject5);
							}
							else
							{
								if (list3 == null)
								{
									list3 = new List<GameObject>();
								}
								list3.Add(gameObject4);
							}
						}
					}
					if (flag && this.onlyHighlightFirstItemFound)
					{
						break;
					}
				}
			}
		}
		if (list.Count == 0 && this.dismissEvent != eTutorialEventType.Tap)
		{
			return false;
		}
		this.SetupBlocker(blocker, list3);
		list.AddRange(list2);
		if (list.Count > 0 || this.dismissEvent == eTutorialEventType.Tap)
		{
			this._tutorialSet.AddControls(list.ToArray());
			this._tutorialSet.Display();
		}
		Assets.Unload(asset);
		if (topmost != null)
		{
			IWindowable windowable = topmost.windowable;
			if (windowable != null && windowable is FusionScreenUI)
			{
				(windowable as FusionScreenUI).SetAllowBackAndClose(true);
			}
		}
		return true;
	}

	// Token: 0x0600464D RID: 17997 RVA: 0x0016A1A0 File Offset: 0x001683A0
	public void Stop()
	{
		if (UIWindowingSystem.Instance != null)
		{
			UIWindowingSystem.Instance.ToastBlocked = false;
			UIWindowingSystem.Instance.IsLocked = false;
			if (this._tutorialSet != null && this._tutorialSet.Window != null)
			{
				this._tutorialSet.Window.Close();
			}
		}
		if (this._rectangles != null && this._rectangles.Count > 0)
		{
			for (int i = 0; i < this._rectangles.Count; i++)
			{
				if (this._rectangles[i] != null)
				{
					UnityEngine.Object.Destroy(this._rectangles[i]);
				}
			}
			this._rectangles.Clear();
		}
		if (UIHierarchyHelper.Instance != null)
		{
			UIHierarchyHelper.Instance.EnableUIInteraction(true);
		}
	}

	// Token: 0x0600464E RID: 17998 RVA: 0x0016A288 File Offset: 0x00168488
	private void SetupBlocker(GameObject blocker, List<GameObject> objs = null)
	{
		if (blocker != null)
		{
			GameObject gameObject = blocker.transform.FindChild("Background").gameObject;
			bool flag = objs != null && objs.Count > 0;
			for (int i = 0; i < gameObject.transform.childCount; i++)
			{
				GameObject gameObject2 = gameObject.transform.GetChild(i).gameObject;
				gameObject2.SetActive((gameObject2.name == "Solid" && !flag) || (gameObject2.name == "Highlighter" && flag));
			}
			if (flag)
			{
				UIWidget component = gameObject.transform.FindChild("Highlighter/Target").GetComponent<UIWidget>();
				Bounds bounds = this.CalculateRelativeWidgetBounds(gameObject.transform, objs[0].transform, false, -1);
				for (int j = 1; j < objs.Count; j++)
				{
					bounds.Encapsulate(this.CalculateRelativeWidgetBounds(gameObject.transform, objs[j].transform, false, -1));
				}
				component.transform.localPosition = bounds.center;
				component.width = Mathf.RoundToInt(bounds.size.x);
				component.height = Mathf.RoundToInt(bounds.size.y);
			}
		}
	}

	// Token: 0x0600464F RID: 17999 RVA: 0x0016A3F8 File Offset: 0x001685F8
	private Bounds CalculateRelativeWidgetBounds(Transform root, Transform child, bool considerInactive, int recursionDepth = -1)
	{
		if (child != null)
		{
			UIWidget[] componentsInChildren = child.GetComponentsInChildren<UIWidget>(considerInactive);
			if (componentsInChildren.Length > 0)
			{
				Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
				Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
				Matrix4x4 worldToLocalMatrix = root.worldToLocalMatrix;
				bool flag = false;
				int i = 0;
				int num = componentsInChildren.Length;
				while (i < num)
				{
					UIWidget uiwidget = componentsInChildren[i];
					if (uiwidget.GetType() != typeof(UIWidget))
					{
						if (considerInactive || uiwidget.enabled)
						{
							if (recursionDepth >= 0)
							{
								int num2 = 0;
								Transform transform = uiwidget.transform;
								while (transform != child)
								{
									transform = transform.parent;
									num2++;
								}
								if (num2 > recursionDepth)
								{
									goto IL_240;
								}
							}
							Vector3[] array = new Vector3[4];
							Vector2 pivotOffset = uiwidget.pivotOffset;
							float num3 = -pivotOffset.x * (float)uiwidget.width;
							float num4 = -pivotOffset.y * (float)uiwidget.height;
							float num5 = num3 + (float)uiwidget.width;
							float num6 = num4 + (float)uiwidget.height;
							if (uiwidget is UISprite)
							{
								UISpriteData atlasSprite = (uiwidget as UISprite).GetAtlasSprite();
								if (atlasSprite != null)
								{
									num3 += (float)atlasSprite.paddingLeft;
									num4 += (float)atlasSprite.paddingBottom;
									num5 -= (float)atlasSprite.paddingRight;
									num6 -= (float)atlasSprite.paddingTop;
								}
							}
							Transform transform2 = uiwidget.transform;
							array[0] = transform2.TransformPoint(num3, num4, 0f);
							array[1] = transform2.TransformPoint(num3, num6, 0f);
							array[2] = transform2.TransformPoint(num5, num6, 0f);
							array[3] = transform2.TransformPoint(num5, num4, 0f);
							for (int j = 0; j < 4; j++)
							{
								Vector3 lhs = worldToLocalMatrix.MultiplyPoint3x4(array[j]);
								vector2 = Vector3.Max(lhs, vector2);
								vector = Vector3.Min(lhs, vector);
							}
							flag = true;
						}
					}
					IL_240:
					i++;
				}
				if (flag)
				{
					Bounds result = new Bounds(vector, Vector3.zero);
					result.Encapsulate(vector2);
					return result;
				}
			}
		}
		return new Bounds(Vector3.zero, Vector3.zero);
	}

	// Token: 0x04004BB9 RID: 19385
	public eTutorialEventType dismissEvent;

	// Token: 0x04004BBA RID: 19386
	public float initialDelay;

	// Token: 0x04004BBB RID: 19387
	public bool noBlocker;

	// Token: 0x04004BBC RID: 19388
	public bool closeWindowsIfAccessingHud = true;

	// Token: 0x04004BBD RID: 19389
	public bool setFlagAfterThisStep;

	// Token: 0x04004BBE RID: 19390
	public bool sendBIEvent;

	// Token: 0x04004BBF RID: 19391
	public FusionTelemetry.eTutorialEvent biEvent;

	// Token: 0x04004BC0 RID: 19392
	public bool blockerAlwaysOnTop;

	// Token: 0x04004BC1 RID: 19393
	public bool onlyHighlightFirstItemFound;

	// Token: 0x04004BC2 RID: 19394
	public List<eTutorialEventType> refreshEvents = new List<eTutorialEventType>();

	// Token: 0x04004BC3 RID: 19395
	public List<FTETutorialElement> items = new List<FTETutorialElement>();

	// Token: 0x04004BC4 RID: 19396
	public string textToDisplay;

	// Token: 0x04004BC5 RID: 19397
	public UIAnchor.Side side;

	// Token: 0x04004BC6 RID: 19398
	public Vector2 offset = Vector2.zero;

	// Token: 0x04004BC7 RID: 19399
	public float blockerAlpha;

	// Token: 0x04004BC8 RID: 19400
	public float fadeInTime = 1f;

	// Token: 0x04004BC9 RID: 19401
	public bool narrow = true;

	// Token: 0x04004BCA RID: 19402
	private TutorialControlSet _tutorialSet;

	// Token: 0x04004BCB RID: 19403
	private List<GameObject> _rectangles;

	// Token: 0x04004BCC RID: 19404
	private GameObject _highlighter;
}
