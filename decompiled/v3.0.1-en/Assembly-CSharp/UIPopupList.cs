using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000117 RID: 279
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Popup List")]
public class UIPopupList : UIWidgetContainer
{
	// Token: 0x170000E3 RID: 227
	// (get) Token: 0x060009A0 RID: 2464 RVA: 0x00055E9C File Offset: 0x0005409C
	// (set) Token: 0x060009A1 RID: 2465 RVA: 0x00055EE8 File Offset: 0x000540E8
	public UIAtlas atlas
	{
		get
		{
			if (this._cachedAtlas == null)
			{
				this._cachedAtlas = ((!string.IsNullOrEmpty(this.mAtlasReference)) ? FusionLoader.Load<UIAtlas>(this.mAtlasReference, eFileExtension.PREFAB) : null);
			}
			return this._cachedAtlas;
		}
		set
		{
			this._cachedAtlas = value;
		}
	}

	// Token: 0x170000E4 RID: 228
	// (get) Token: 0x060009A2 RID: 2466 RVA: 0x00055EF4 File Offset: 0x000540F4
	// (set) Token: 0x060009A3 RID: 2467 RVA: 0x00055F2C File Offset: 0x0005412C
	public Font trueTypeFont
	{
		get
		{
			if (!this.mIsFontCached)
			{
				this.mCachedFont = FusionLoader.Load<Font>(this.mTrueTypeFontReference, eFileExtension.TTF);
				this.mIsFontCached = true;
			}
			return this.mCachedFont;
		}
		set
		{
			this.mCachedFont = value;
		}
	}

	// Token: 0x170000E5 RID: 229
	// (get) Token: 0x060009A4 RID: 2468 RVA: 0x00055F38 File Offset: 0x00054138
	// (set) Token: 0x060009A5 RID: 2469 RVA: 0x00055F7C File Offset: 0x0005417C
	public UnityEngine.Object ambigiousFont
	{
		get
		{
			if (this.trueTypeFont != null)
			{
				return this.trueTypeFont;
			}
			if (this.bitmapFont != null)
			{
				return this.bitmapFont;
			}
			return this.font;
		}
		set
		{
			if (value is Font)
			{
				this.trueTypeFont = (value as Font);
				this.bitmapFont = null;
				this.font = null;
			}
			else if (value is UIFont)
			{
				this.bitmapFont = (value as UIFont);
				this.trueTypeFont = null;
				this.font = null;
			}
		}
	}

	// Token: 0x170000E6 RID: 230
	// (get) Token: 0x060009A6 RID: 2470 RVA: 0x00055FD8 File Offset: 0x000541D8
	// (set) Token: 0x060009A7 RID: 2471 RVA: 0x00055FE0 File Offset: 0x000541E0
	[Obsolete("Use EventDelegate.Add(popup.onChange, YourCallback) instead, and UIPopupList.current.value to determine the state")]
	public UIPopupList.LegacyEvent onSelectionChange
	{
		get
		{
			return this.mLegacyEvent;
		}
		set
		{
			this.mLegacyEvent = value;
		}
	}

	// Token: 0x170000E7 RID: 231
	// (get) Token: 0x060009A8 RID: 2472 RVA: 0x00055FEC File Offset: 0x000541EC
	public bool isOpen
	{
		get
		{
			return this.mChild != null;
		}
	}

	// Token: 0x170000E8 RID: 232
	// (get) Token: 0x060009A9 RID: 2473 RVA: 0x00055FFC File Offset: 0x000541FC
	// (set) Token: 0x060009AA RID: 2474 RVA: 0x00056004 File Offset: 0x00054204
	public string value
	{
		get
		{
			return this.mSelectedItem;
		}
		set
		{
			this.mSelectedItem = value;
			if (this.mSelectedItem == null || !base.enabled)
			{
				return;
			}
			if (this.mSelectedItem != null)
			{
				this.TriggerCallbacks();
			}
		}
	}

	// Token: 0x170000E9 RID: 233
	// (get) Token: 0x060009AB RID: 2475 RVA: 0x00056038 File Offset: 0x00054238
	// (set) Token: 0x060009AC RID: 2476 RVA: 0x00056040 File Offset: 0x00054240
	[Obsolete("Use 'value' instead")]
	public string selection
	{
		get
		{
			return this.value;
		}
		set
		{
			this.value = value;
		}
	}

	// Token: 0x170000EA RID: 234
	// (get) Token: 0x060009AD RID: 2477 RVA: 0x0005604C File Offset: 0x0005424C
	// (set) Token: 0x060009AE RID: 2478 RVA: 0x00056078 File Offset: 0x00054278
	private bool handleEvents
	{
		get
		{
			UIKeyNavigation component = base.GetComponent<UIKeyNavigation>();
			return component == null || !component.enabled;
		}
		set
		{
			UIKeyNavigation component = base.GetComponent<UIKeyNavigation>();
			if (component != null)
			{
				component.enabled = !value;
			}
		}
	}

	// Token: 0x170000EB RID: 235
	// (get) Token: 0x060009AF RID: 2479 RVA: 0x000560A4 File Offset: 0x000542A4
	private bool isValid
	{
		get
		{
			return this.bitmapFont != null || this.trueTypeFont != null;
		}
	}

	// Token: 0x170000EC RID: 236
	// (get) Token: 0x060009B0 RID: 2480 RVA: 0x000560D4 File Offset: 0x000542D4
	private int activeFontSize
	{
		get
		{
			return (!(this.trueTypeFont != null) && !(this.bitmapFont == null)) ? this.bitmapFont.defaultSize : this.fontSize;
		}
	}

	// Token: 0x170000ED RID: 237
	// (get) Token: 0x060009B1 RID: 2481 RVA: 0x0005611C File Offset: 0x0005431C
	private float activeFontScale
	{
		get
		{
			return (!(this.trueTypeFont != null) && !(this.bitmapFont == null)) ? ((float)this.fontSize / (float)this.bitmapFont.defaultSize) : 1f;
		}
	}

	// Token: 0x060009B2 RID: 2482 RVA: 0x0005616C File Offset: 0x0005436C
	protected void TriggerCallbacks()
	{
		if (UIPopupList.current != this)
		{
			UIPopupList uipopupList = UIPopupList.current;
			UIPopupList.current = this;
			if (this.mLegacyEvent != null)
			{
				this.mLegacyEvent(this.mSelectedItem);
			}
			if (EventDelegate.IsValid(this.onChange))
			{
				EventDelegate.Execute(this.onChange);
			}
			else if (this.eventReceiver != null && !string.IsNullOrEmpty(this.functionName))
			{
				this.eventReceiver.SendMessage(this.functionName, this.mSelectedItem, SendMessageOptions.DontRequireReceiver);
			}
			UIPopupList.current = uipopupList;
		}
	}

	// Token: 0x060009B3 RID: 2483 RVA: 0x00056210 File Offset: 0x00054410
	private void OnEnable()
	{
		if (EventDelegate.IsValid(this.onChange))
		{
			this.eventReceiver = null;
			this.functionName = null;
		}
		if (this.font != null)
		{
			if (this.font.isDynamic)
			{
				this.trueTypeFont = this.font.dynamicFont;
				this.fontStyle = this.font.dynamicFontStyle;
				this.mUseDynamicFont = true;
			}
			else if (this.bitmapFont == null)
			{
				this.bitmapFont = this.font;
				this.mUseDynamicFont = false;
			}
			this.font = null;
		}
		if (this.textScale != 0f)
		{
			this.fontSize = ((!(this.bitmapFont != null)) ? 16 : Mathf.RoundToInt((float)this.bitmapFont.defaultSize * this.textScale));
			this.textScale = 0f;
		}
		if (this.trueTypeFont == null && this.bitmapFont != null && this.bitmapFont.isDynamic)
		{
			this.trueTypeFont = this.bitmapFont.dynamicFont;
			this.bitmapFont = null;
		}
	}

	// Token: 0x060009B4 RID: 2484 RVA: 0x00056350 File Offset: 0x00054550
	private void OnValidate()
	{
		Font trueTypeFont = this.trueTypeFont;
		UIFont uifont = this.bitmapFont;
		this.bitmapFont = null;
		this.trueTypeFont = null;
		if (trueTypeFont != null && (uifont == null || !this.mUseDynamicFont))
		{
			this.bitmapFont = null;
			this.trueTypeFont = trueTypeFont;
			this.mUseDynamicFont = true;
		}
		else if (uifont != null)
		{
			if (uifont.isDynamic)
			{
				this.trueTypeFont = uifont.dynamicFont;
				this.fontStyle = uifont.dynamicFontStyle;
				this.fontSize = uifont.defaultSize;
				this.mUseDynamicFont = true;
			}
			else
			{
				this.bitmapFont = uifont;
				this.mUseDynamicFont = false;
			}
		}
		else
		{
			this.trueTypeFont = trueTypeFont;
			this.mUseDynamicFont = true;
		}
	}

	// Token: 0x060009B5 RID: 2485 RVA: 0x00056420 File Offset: 0x00054620
	private void Start()
	{
		if (this.textLabel != null)
		{
			EventDelegate.Add(this.onChange, new EventDelegate.Callback(this.textLabel.SetCurrentSelection));
			this.textLabel = null;
		}
		if (Application.isPlaying)
		{
			if (string.IsNullOrEmpty(this.mSelectedItem))
			{
				if (this.items.Count > 0)
				{
					this.value = this.items[0];
				}
			}
			else
			{
				string value = this.mSelectedItem;
				this.mSelectedItem = null;
				this.value = value;
			}
		}
	}

	// Token: 0x060009B6 RID: 2486 RVA: 0x000564BC File Offset: 0x000546BC
	private void OnLocalize()
	{
		if (this.isLocalized)
		{
			this.TriggerCallbacks();
		}
	}

	// Token: 0x060009B7 RID: 2487 RVA: 0x000564D0 File Offset: 0x000546D0
	private void Highlight(UILabel lbl, bool instant)
	{
		if (this.mHighlight != null)
		{
			this.mHighlightedLabel = lbl;
			if (this.mHighlight.GetAtlasSprite() == null)
			{
				return;
			}
			Vector3 highlightPosition = this.GetHighlightPosition();
			if (instant || !this.isAnimated)
			{
				this.mHighlight.cachedTransform.localPosition = highlightPosition;
			}
			else
			{
				TweenPosition.Begin(this.mHighlight.gameObject, 0.1f, highlightPosition).method = UITweener.Method.EaseOut;
				if (!this.mTweening)
				{
					this.mTweening = true;
					base.StartCoroutine(this.UpdateTweenPosition());
				}
			}
		}
	}

	// Token: 0x060009B8 RID: 2488 RVA: 0x00056574 File Offset: 0x00054774
	private Vector3 GetHighlightPosition()
	{
		if (this.mHighlightedLabel == null || this.mHighlight == null)
		{
			return Vector3.zero;
		}
		UISpriteData atlasSprite = this.mHighlight.GetAtlasSprite();
		if (atlasSprite == null)
		{
			return Vector3.zero;
		}
		float pixelSize = this.atlas.pixelSize;
		float num = (float)atlasSprite.borderLeft * pixelSize;
		float y = (float)atlasSprite.borderTop * pixelSize;
		return this.mHighlightedLabel.cachedTransform.localPosition + new Vector3(-num, y, 1f);
	}

	// Token: 0x060009B9 RID: 2489 RVA: 0x00056604 File Offset: 0x00054804
	private IEnumerator UpdateTweenPosition()
	{
		if (this.mHighlight != null && this.mHighlightedLabel != null)
		{
			TweenPosition tp = this.mHighlight.GetComponent<TweenPosition>();
			while (tp != null && tp.enabled)
			{
				tp.to = this.GetHighlightPosition();
				yield return null;
			}
		}
		this.mTweening = false;
		yield break;
	}

	// Token: 0x060009BA RID: 2490 RVA: 0x00056620 File Offset: 0x00054820
	private void OnItemHover(GameObject go, bool isOver)
	{
		if (isOver)
		{
			UILabel component = go.GetComponent<UILabel>();
			this.Highlight(component, false);
		}
	}

	// Token: 0x060009BB RID: 2491 RVA: 0x00056644 File Offset: 0x00054844
	private void Select(UILabel lbl, bool instant)
	{
		this.Highlight(lbl, instant);
		UIEventListener component = lbl.gameObject.GetComponent<UIEventListener>();
		this.value = (component.parameter as string);
		FusionAudio.PostEvent(this.onSelectAudio, base.gameObject);
	}

	// Token: 0x060009BC RID: 2492 RVA: 0x00056688 File Offset: 0x00054888
	private void OnItemPress(GameObject go, bool isPressed)
	{
		if (isPressed)
		{
			this.Select(go.GetComponent<UILabel>(), true);
		}
	}

	// Token: 0x060009BD RID: 2493 RVA: 0x000566A0 File Offset: 0x000548A0
	private void OnItemClick(GameObject go)
	{
		this.Close();
	}

	// Token: 0x060009BE RID: 2494 RVA: 0x000566A8 File Offset: 0x000548A8
	private void OnKey(KeyCode key)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.handleEvents)
		{
			int num = this.mLabelList.IndexOf(this.mHighlightedLabel);
			if (num == -1)
			{
				num = 0;
			}
			if (key == KeyCode.UpArrow)
			{
				if (num > 0)
				{
					this.Select(this.mLabelList[num - 1], false);
				}
			}
			else if (key == KeyCode.DownArrow)
			{
				if (num + 1 < this.mLabelList.Count)
				{
					this.Select(this.mLabelList[num + 1], false);
				}
			}
			else if (key == KeyCode.Escape)
			{
				this.OnSelect(false);
			}
		}
	}

	// Token: 0x060009BF RID: 2495 RVA: 0x00056770 File Offset: 0x00054970
	private void OnSelect(bool isSelected)
	{
		if (!isSelected)
		{
			this.Close();
		}
	}

	// Token: 0x060009C0 RID: 2496 RVA: 0x00056780 File Offset: 0x00054980
	public void Close()
	{
		if (this.mChild != null)
		{
			this.mLabelList.Clear();
			this.handleEvents = false;
			if (this.isAnimated)
			{
				UIWidget[] componentsInChildren = this.mChild.GetComponentsInChildren<UIWidget>();
				int i = 0;
				int num = componentsInChildren.Length;
				while (i < num)
				{
					UIWidget uiwidget = componentsInChildren[i];
					Color color = uiwidget.color;
					color.a = 0f;
					TweenColor.Begin(uiwidget.gameObject, 0.15f, color).method = UITweener.Method.EaseOut;
					i++;
				}
				Collider[] componentsInChildren2 = this.mChild.GetComponentsInChildren<Collider>();
				int j = 0;
				int num2 = componentsInChildren2.Length;
				while (j < num2)
				{
					componentsInChildren2[j].enabled = false;
					j++;
				}
				UnityEngine.Object.Destroy(this.mChild, 0.15f);
			}
			else
			{
				UnityEngine.Object.Destroy(this.mChild);
			}
			this.mBackground = null;
			this.mHighlight = null;
			this.mChild = null;
		}
	}

	// Token: 0x060009C1 RID: 2497 RVA: 0x00056878 File Offset: 0x00054A78
	private void AnimateColor(UIWidget widget)
	{
		Color color = widget.color;
		widget.color = new Color(color.r, color.g, color.b, 0f);
		TweenColor.Begin(widget.gameObject, 0.15f, color).method = UITweener.Method.EaseOut;
	}

	// Token: 0x060009C2 RID: 2498 RVA: 0x000568C8 File Offset: 0x00054AC8
	private void AnimatePosition(UIWidget widget, bool placeAbove, float bottom)
	{
		Vector3 localPosition = widget.cachedTransform.localPosition;
		Vector3 localPosition2 = (!placeAbove) ? new Vector3(localPosition.x, 0f, localPosition.z) : new Vector3(localPosition.x, bottom, localPosition.z);
		widget.cachedTransform.localPosition = localPosition2;
		GameObject gameObject = widget.gameObject;
		TweenPosition.Begin(gameObject, 0.15f, localPosition).method = UITweener.Method.EaseOut;
	}

	// Token: 0x060009C3 RID: 2499 RVA: 0x00056940 File Offset: 0x00054B40
	private void AnimateScale(UIWidget widget, bool placeAbove, float bottom)
	{
		GameObject gameObject = widget.gameObject;
		Transform cachedTransform = widget.cachedTransform;
		float num = (float)this.activeFontSize * this.activeFontScale + this.mBgBorder * 2f;
		cachedTransform.localScale = new Vector3(1f, num / (float)widget.height, 1f);
		TweenScale.Begin(gameObject, 0.15f, Vector3.one).method = UITweener.Method.EaseOut;
		if (placeAbove)
		{
			Vector3 localPosition = cachedTransform.localPosition;
			cachedTransform.localPosition = new Vector3(localPosition.x, localPosition.y - (float)widget.height + num, localPosition.z);
			TweenPosition.Begin(gameObject, 0.15f, localPosition).method = UITweener.Method.EaseOut;
		}
	}

	// Token: 0x060009C4 RID: 2500 RVA: 0x000569F4 File Offset: 0x00054BF4
	private void Animate(UIWidget widget, bool placeAbove, float bottom)
	{
		this.AnimateColor(widget);
		this.AnimatePosition(widget, placeAbove, bottom);
	}

	// Token: 0x060009C5 RID: 2501 RVA: 0x00056A08 File Offset: 0x00054C08
	private void OnClick()
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.mChild == null && this.atlas != null && this.isValid && this.items.Count > 0)
		{
			this.mLabelList.Clear();
			if (this.mPanel == null)
			{
				this.mPanel = UIPanel.Find(base.transform);
				if (this.mPanel == null)
				{
					return;
				}
			}
			this.handleEvents = true;
			Transform transform = base.transform;
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(transform.parent, transform);
			this.mChild = new GameObject("Drop-down List");
			this.mChild.layer = base.gameObject.layer;
			Transform transform2 = this.mChild.transform;
			transform2.parent = transform.parent;
			transform2.localPosition = bounds.min;
			transform2.localRotation = Quaternion.identity;
			transform2.localScale = Vector3.one;
			this.mBackground = NGUITools.AddSprite(this.mChild, this.atlas, this.backgroundSprite);
			this.mBackground.pivot = UIWidget.Pivot.TopLeft;
			this.mBackground.depth = NGUITools.CalculateNextDepth(this.mPanel.gameObject);
			this.mBackground.color = this.backgroundColor;
			Vector4 border = this.mBackground.border;
			this.mBgBorder = border.y;
			this.mBackground.cachedTransform.localPosition = new Vector3(0f, border.y, 0f);
			this.mHighlight = NGUITools.AddSprite(this.mChild, this.atlas, this.highlightSprite);
			this.mHighlight.pivot = UIWidget.Pivot.TopLeft;
			this.mHighlight.color = this.highlightColor;
			UISpriteData atlasSprite = this.mHighlight.GetAtlasSprite();
			if (atlasSprite == null)
			{
				return;
			}
			float num = (float)atlasSprite.borderTop;
			float num2 = (float)this.activeFontSize;
			float activeFontScale = this.activeFontScale;
			float num3 = num2 * activeFontScale;
			float num4 = 0f;
			float num5 = -this.padding.y;
			int num6 = (!(this.bitmapFont != null)) ? this.fontSize : this.bitmapFont.defaultSize;
			List<UILabel> list = new List<UILabel>();
			int i = 0;
			int count = this.items.Count;
			while (i < count)
			{
				string text = this.items[i];
				UILabel uilabel = NGUITools.AddWidget<UILabel>(this.mChild);
				uilabel.name = i.ToString();
				uilabel.pivot = UIWidget.Pivot.TopLeft;
				uilabel.bitmapFont = this.bitmapFont;
				uilabel.trueTypeFont = this.trueTypeFont;
				uilabel.fontSize = num6;
				uilabel.fontStyle = this.fontStyle;
				if (this.isLocalized)
				{
					uilabel.text = text;
				}
				else
				{
					uilabel.LiteralText = text;
				}
				uilabel.color = this.textColor;
				uilabel.cachedTransform.localPosition = new Vector3(border.x + this.padding.x, num5, -1f);
				uilabel.overflowMethod = UILabel.Overflow.ResizeFreely;
				uilabel.alignment = this.alignment;
				uilabel.MakePixelPerfect();
				if (activeFontScale != 1f)
				{
					uilabel.cachedTransform.localScale = Vector3.one * activeFontScale;
				}
				list.Add(uilabel);
				num5 -= num3;
				num5 -= this.padding.y;
				num4 = Mathf.Max(num4, uilabel.printedSize.x);
				UIEventListener uieventListener = UIEventListener.Get(uilabel.gameObject);
				uieventListener.onHover = new UIEventListener.BoolDelegate(this.OnItemHover);
				uieventListener.onPress = new UIEventListener.BoolDelegate(this.OnItemPress);
				uieventListener.onClick = new UIEventListener.VoidDelegate(this.OnItemClick);
				uieventListener.parameter = text;
				if (this.mSelectedItem == text || (i == 0 && string.IsNullOrEmpty(this.mSelectedItem)))
				{
					this.Highlight(uilabel, true);
				}
				this.mLabelList.Add(uilabel);
				i++;
			}
			num4 = Mathf.Max(num4, bounds.size.x * activeFontScale - (border.x + this.padding.x) * 2f);
			float num7 = num4 / activeFontScale;
			Vector3 vector = new Vector3(num7 * 0.5f, -num2 * 0.5f, 0f);
			Vector3 vector2 = new Vector3(num7, (num3 + this.padding.y) / activeFontScale, 1f);
			int j = 0;
			int count2 = list.Count;
			while (j < count2)
			{
				UILabel uilabel2 = list[j];
				NGUITools.AddWidgetCollider(uilabel2.gameObject);
				uilabel2.autoResizeBoxCollider = false;
				BoxCollider component = uilabel2.GetComponent<BoxCollider>();
				if (component != null)
				{
					vector.z = component.center.z;
					component.center = vector;
					component.size = vector2;
				}
				else
				{
					BoxCollider2D component2 = uilabel2.GetComponent<BoxCollider2D>();
					component2.offset = vector;
					component2.size = vector2;
				}
				j++;
			}
			int width = Mathf.RoundToInt(num4);
			num4 += (border.x + this.padding.x) * 2f;
			num5 -= border.y;
			this.mBackground.width = Mathf.RoundToInt(num4);
			this.mBackground.height = Mathf.RoundToInt(-num5 + border.y);
			int k = 0;
			int count3 = list.Count;
			while (k < count3)
			{
				UILabel uilabel3 = list[k];
				uilabel3.overflowMethod = UILabel.Overflow.ShrinkContent;
				uilabel3.width = width;
				k++;
			}
			float num8 = 2f * this.atlas.pixelSize;
			float f = num4 - (border.x + this.padding.x) * 2f + (float)atlasSprite.borderLeft * num8;
			float f2 = num3 + num * num8;
			this.mHighlight.width = Mathf.RoundToInt(f);
			this.mHighlight.height = Mathf.RoundToInt(f2);
			bool flag = this.position == UIPopupList.Position.Above;
			if (this.position == UIPopupList.Position.Auto)
			{
				UICamera uicamera = UICamera.FindCameraForLayer(base.gameObject.layer);
				if (uicamera != null)
				{
					flag = (uicamera.cachedCamera.WorldToViewportPoint(transform.position).y < 0.5f);
				}
			}
			if (this.isAnimated)
			{
				float bottom = num5 + num3;
				this.Animate(this.mHighlight, flag, bottom);
				int l = 0;
				int count4 = list.Count;
				while (l < count4)
				{
					this.Animate(list[l], flag, bottom);
					l++;
				}
				this.AnimateColor(this.mBackground);
				this.AnimateScale(this.mBackground, flag, bottom);
			}
			if (flag)
			{
				transform2.localPosition = new Vector3(bounds.min.x, bounds.max.y - num5 - border.y, bounds.min.z);
			}
		}
		else
		{
			this.OnSelect(false);
		}
	}

	// Token: 0x040007C1 RID: 1985
	private const float animSpeed = 0.15f;

	// Token: 0x040007C2 RID: 1986
	public static UIPopupList current;

	// Token: 0x040007C3 RID: 1987
	[SerializeField]
	[HideInInspector]
	private string mAtlasReference;

	// Token: 0x040007C4 RID: 1988
	private UIAtlas _cachedAtlas;

	// Token: 0x040007C5 RID: 1989
	public UIFont bitmapFont;

	// Token: 0x040007C6 RID: 1990
	[SerializeField]
	[HideInInspector]
	private string mTrueTypeFontReference;

	// Token: 0x040007C7 RID: 1991
	private bool mIsFontCached;

	// Token: 0x040007C8 RID: 1992
	private Font mCachedFont;

	// Token: 0x040007C9 RID: 1993
	public int fontSize = 16;

	// Token: 0x040007CA RID: 1994
	public FontStyle fontStyle;

	// Token: 0x040007CB RID: 1995
	public string backgroundSprite;

	// Token: 0x040007CC RID: 1996
	public string highlightSprite;

	// Token: 0x040007CD RID: 1997
	public UIPopupList.Position position;

	// Token: 0x040007CE RID: 1998
	public NGUIText.Alignment alignment = NGUIText.Alignment.Left;

	// Token: 0x040007CF RID: 1999
	public List<string> items = new List<string>();

	// Token: 0x040007D0 RID: 2000
	public Vector2 padding = new Vector3(4f, 4f);

	// Token: 0x040007D1 RID: 2001
	public Color textColor = Color.white;

	// Token: 0x040007D2 RID: 2002
	public Color backgroundColor = Color.white;

	// Token: 0x040007D3 RID: 2003
	public Color highlightColor = new Color(0.88235295f, 0.78431374f, 0.5882353f, 1f);

	// Token: 0x040007D4 RID: 2004
	public bool isAnimated = true;

	// Token: 0x040007D5 RID: 2005
	public bool isLocalized;

	// Token: 0x040007D6 RID: 2006
	public List<EventDelegate> onChange = new List<EventDelegate>();

	// Token: 0x040007D7 RID: 2007
	public FusionAudio.eEvent onSelectAudio = FusionAudio.eEvent.SFX_UI_Tab;

	// Token: 0x040007D8 RID: 2008
	[HideInInspector]
	[SerializeField]
	private string mSelectedItem;

	// Token: 0x040007D9 RID: 2009
	private UIPanel mPanel;

	// Token: 0x040007DA RID: 2010
	private GameObject mChild;

	// Token: 0x040007DB RID: 2011
	private UISprite mBackground;

	// Token: 0x040007DC RID: 2012
	private UISprite mHighlight;

	// Token: 0x040007DD RID: 2013
	private UILabel mHighlightedLabel;

	// Token: 0x040007DE RID: 2014
	private List<UILabel> mLabelList = new List<UILabel>();

	// Token: 0x040007DF RID: 2015
	private float mBgBorder;

	// Token: 0x040007E0 RID: 2016
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver;

	// Token: 0x040007E1 RID: 2017
	[HideInInspector]
	[SerializeField]
	private string functionName = "OnSelectionChange";

	// Token: 0x040007E2 RID: 2018
	[SerializeField]
	[HideInInspector]
	private float textScale;

	// Token: 0x040007E3 RID: 2019
	[HideInInspector]
	[SerializeField]
	private UIFont font;

	// Token: 0x040007E4 RID: 2020
	[HideInInspector]
	[SerializeField]
	private UILabel textLabel;

	// Token: 0x040007E5 RID: 2021
	private UIPopupList.LegacyEvent mLegacyEvent;

	// Token: 0x040007E6 RID: 2022
	private bool mUseDynamicFont;

	// Token: 0x040007E7 RID: 2023
	private bool mTweening;

	// Token: 0x02000118 RID: 280
	public enum Position
	{
		// Token: 0x040007E9 RID: 2025
		Auto,
		// Token: 0x040007EA RID: 2026
		Above,
		// Token: 0x040007EB RID: 2027
		Below
	}

	// Token: 0x02000B35 RID: 2869
	// (Invoke) Token: 0x06005810 RID: 22544
	public delegate void LegacyEvent(string val);
}
