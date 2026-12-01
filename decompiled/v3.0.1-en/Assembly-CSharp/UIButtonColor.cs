using System;
using UnityEngine;

// Token: 0x020000F4 RID: 244
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Button Color")]
public class UIButtonColor : UIWidgetContainer
{
	// Token: 0x170000D9 RID: 217
	// (get) Token: 0x060008C1 RID: 2241 RVA: 0x00050C08 File Offset: 0x0004EE08
	// (set) Token: 0x060008C2 RID: 2242 RVA: 0x00050C10 File Offset: 0x0004EE10
	public UIButtonColor.State state
	{
		get
		{
			return this.mState;
		}
		set
		{
			this.SetState(value, false);
		}
	}

	// Token: 0x170000DA RID: 218
	// (get) Token: 0x060008C3 RID: 2243 RVA: 0x00050C1C File Offset: 0x0004EE1C
	// (set) Token: 0x060008C4 RID: 2244 RVA: 0x00050C38 File Offset: 0x0004EE38
	public Color defaultColor
	{
		get
		{
			if (!this.mInitDone)
			{
				this.OnInit();
			}
			return this.mDefaultColor;
		}
		set
		{
			if (!this.mInitDone)
			{
				this.OnInit();
			}
			this.mDefaultColor = value;
			UIButtonColor.State state = this.mState;
			this.mState = UIButtonColor.State.Disabled;
			this.SetState(state, false);
		}
	}

	// Token: 0x170000DB RID: 219
	// (get) Token: 0x060008C5 RID: 2245 RVA: 0x00050C74 File Offset: 0x0004EE74
	// (set) Token: 0x060008C6 RID: 2246 RVA: 0x00050C7C File Offset: 0x0004EE7C
	public virtual bool isEnabled
	{
		get
		{
			return base.enabled;
		}
		set
		{
			base.enabled = value;
		}
	}

	// Token: 0x060008C7 RID: 2247 RVA: 0x00050C88 File Offset: 0x0004EE88
	public void ResetDefaultColor()
	{
		this.defaultColor = this.mStartingColor;
	}

	// Token: 0x060008C8 RID: 2248 RVA: 0x00050C98 File Offset: 0x0004EE98
	private void Awake()
	{
		if (!this.mInitDone)
		{
			this.OnInit();
		}
	}

	// Token: 0x060008C9 RID: 2249 RVA: 0x00050CAC File Offset: 0x0004EEAC
	private void Start()
	{
		if (!this.isEnabled)
		{
			this.SetState(UIButtonColor.State.Disabled, true);
		}
	}

	// Token: 0x060008CA RID: 2250 RVA: 0x00050CC4 File Offset: 0x0004EEC4
	protected virtual void OnInit()
	{
		this.mInitDone = true;
		if (this.tweenTarget == null)
		{
			this.tweenTarget = base.gameObject;
		}
		this.mWidget = this.tweenTarget.GetComponent<UIWidget>();
		if (this.mWidget != null)
		{
			this.mDefaultColor = this.mWidget.color;
			this.mStartingColor = this.mDefaultColor;
		}
		else
		{
			Renderer component = this.tweenTarget.GetComponent<Renderer>();
			if (component != null)
			{
				this.mDefaultColor = ((!Application.isPlaying) ? component.sharedMaterial.color : component.material.color);
				this.mStartingColor = this.mDefaultColor;
			}
			else
			{
				Light component2 = this.tweenTarget.GetComponent<Light>();
				if (component2 != null)
				{
					this.mDefaultColor = component2.color;
					this.mStartingColor = this.mDefaultColor;
				}
				else
				{
					this.tweenTarget = null;
					this.mInitDone = false;
				}
			}
		}
	}

	// Token: 0x060008CB RID: 2251 RVA: 0x00050DD0 File Offset: 0x0004EFD0
	protected virtual void OnEnable()
	{
		if (this.mInitDone)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
		if (UICamera.currentTouch != null)
		{
			if (UICamera.currentTouch.pressed == base.gameObject)
			{
				this.OnPress(true);
			}
			else if (UICamera.currentTouch.current == base.gameObject)
			{
				this.OnHover(true);
			}
		}
	}

	// Token: 0x060008CC RID: 2252 RVA: 0x00050E4C File Offset: 0x0004F04C
	protected virtual void OnDisable()
	{
		if (this.mInitDone && this.tweenTarget != null)
		{
			this.SetState(UIButtonColor.State.Normal, true);
			TweenColor component = this.tweenTarget.GetComponent<TweenColor>();
			if (component != null)
			{
				component.value = this.mDefaultColor;
				component.enabled = false;
			}
		}
	}

	// Token: 0x060008CD RID: 2253 RVA: 0x00050EA8 File Offset: 0x0004F0A8
	protected virtual void OnHover(bool isOver)
	{
		if (this.isEnabled)
		{
			if (!this.mInitDone)
			{
				this.OnInit();
			}
			if (this.tweenTarget != null)
			{
				this.SetState((!isOver) ? UIButtonColor.State.Normal : UIButtonColor.State.Hover, false);
			}
		}
	}

	// Token: 0x060008CE RID: 2254 RVA: 0x00050EF8 File Offset: 0x0004F0F8
	protected virtual void OnPress(bool isPressed)
	{
		if (this.isEnabled && UICamera.currentTouch != null)
		{
			if (!this.mInitDone)
			{
				this.OnInit();
			}
			if (this.tweenTarget != null)
			{
				if (isPressed)
				{
					this.SetState(UIButtonColor.State.Pressed, false);
				}
				else if (UICamera.currentTouch.current == base.gameObject)
				{
					if (UICamera.currentScheme == UICamera.ControlScheme.Controller)
					{
						this.SetState(UIButtonColor.State.Hover, false);
					}
					else if (UICamera.currentScheme == UICamera.ControlScheme.Mouse && UICamera.hoveredObject == base.gameObject)
					{
						this.SetState(UIButtonColor.State.Hover, false);
					}
					else
					{
						this.SetState(UIButtonColor.State.Normal, false);
					}
				}
				else
				{
					this.SetState(UIButtonColor.State.Normal, false);
				}
			}
		}
	}

	// Token: 0x060008CF RID: 2255 RVA: 0x00050FC4 File Offset: 0x0004F1C4
	protected virtual void OnDragOver()
	{
		if (this.isEnabled)
		{
			if (!this.mInitDone)
			{
				this.OnInit();
			}
			if (this.tweenTarget != null)
			{
				this.SetState(UIButtonColor.State.Pressed, false);
			}
		}
	}

	// Token: 0x060008D0 RID: 2256 RVA: 0x00051008 File Offset: 0x0004F208
	protected virtual void OnDragOut()
	{
		if (this.isEnabled)
		{
			if (!this.mInitDone)
			{
				this.OnInit();
			}
			if (this.tweenTarget != null)
			{
				this.SetState(UIButtonColor.State.Normal, false);
			}
		}
	}

	// Token: 0x060008D1 RID: 2257 RVA: 0x0005104C File Offset: 0x0004F24C
	protected virtual void OnSelect(bool isSelected)
	{
		if (this.isEnabled && this.tweenTarget != null)
		{
			if (UICamera.currentScheme == UICamera.ControlScheme.Controller)
			{
				this.OnHover(isSelected);
			}
			else if (!isSelected && UICamera.touchCount < 2)
			{
				this.OnHover(isSelected);
			}
		}
	}

	// Token: 0x060008D2 RID: 2258 RVA: 0x000510A4 File Offset: 0x0004F2A4
	public virtual void SetState(UIButtonColor.State state, bool instant)
	{
		if (!this.mInitDone)
		{
			this.mInitDone = true;
			this.OnInit();
		}
		if (this.mState != state)
		{
			this.mState = state;
			this.UpdateColor(instant);
		}
	}

	// Token: 0x060008D3 RID: 2259 RVA: 0x000510E4 File Offset: 0x0004F2E4
	public void UpdateColor(bool instant)
	{
		if (this.disableColorChange)
		{
			return;
		}
		TweenColor tweenColor;
		switch (this.mState)
		{
		case UIButtonColor.State.Hover:
			tweenColor = TweenColor.Begin(this.tweenTarget, this.duration, this.hover);
			break;
		case UIButtonColor.State.Pressed:
			tweenColor = TweenColor.Begin(this.tweenTarget, this.duration, this.pressed);
			break;
		case UIButtonColor.State.Disabled:
			tweenColor = TweenColor.Begin(this.tweenTarget, this.duration, this.disabledColor);
			break;
		default:
			tweenColor = TweenColor.Begin(this.tweenTarget, this.duration, this.mDefaultColor);
			break;
		}
		if (instant && tweenColor != null)
		{
			tweenColor.value = tweenColor.to;
			tweenColor.enabled = false;
		}
	}

	// Token: 0x040006BE RID: 1726
	public GameObject tweenTarget;

	// Token: 0x040006BF RID: 1727
	public bool disableColorChange;

	// Token: 0x040006C0 RID: 1728
	public Color hover = new Color(0.88235295f, 0.78431374f, 0.5882353f, 1f);

	// Token: 0x040006C1 RID: 1729
	public Color pressed = new Color(0.7176471f, 0.6392157f, 0.48235294f, 1f);

	// Token: 0x040006C2 RID: 1730
	public Color disabledColor = Color.grey;

	// Token: 0x040006C3 RID: 1731
	public float duration = 0.2f;

	// Token: 0x040006C4 RID: 1732
	[NonSerialized]
	protected Color mStartingColor;

	// Token: 0x040006C5 RID: 1733
	[NonSerialized]
	protected Color mDefaultColor;

	// Token: 0x040006C6 RID: 1734
	[NonSerialized]
	protected bool mInitDone;

	// Token: 0x040006C7 RID: 1735
	[NonSerialized]
	protected UIWidget mWidget;

	// Token: 0x040006C8 RID: 1736
	[NonSerialized]
	protected UIButtonColor.State mState;

	// Token: 0x020000F5 RID: 245
	public enum State
	{
		// Token: 0x040006CA RID: 1738
		Normal,
		// Token: 0x040006CB RID: 1739
		Hover,
		// Token: 0x040006CC RID: 1740
		Pressed,
		// Token: 0x040006CD RID: 1741
		Disabled
	}
}
