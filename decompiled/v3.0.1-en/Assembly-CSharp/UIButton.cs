using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000F2 RID: 242
[AddComponentMenu("NGUI/Interaction/Button")]
public class UIButton : UIButtonColor
{
	// Token: 0x170000D6 RID: 214
	// (get) Token: 0x060008B0 RID: 2224 RVA: 0x000505CC File Offset: 0x0004E7CC
	// (set) Token: 0x060008B1 RID: 2225 RVA: 0x00050620 File Offset: 0x0004E820
	public override bool isEnabled
	{
		get
		{
			if (!base.enabled)
			{
				return false;
			}
			Collider component = base.GetComponent<Collider>();
			if (component && component.enabled)
			{
				return true;
			}
			Collider2D component2 = base.GetComponent<Collider2D>();
			return component2 && component2.enabled;
		}
		set
		{
			if (this.isEnabled != value)
			{
				Collider component = base.GetComponent<Collider>();
				if (component != null)
				{
					component.enabled = value;
					this.SetState((!value) ? UIButtonColor.State.Disabled : UIButtonColor.State.Normal, false);
				}
				else
				{
					Collider2D component2 = base.GetComponent<Collider2D>();
					if (component2 != null)
					{
						component2.enabled = value;
						this.SetState((!value) ? UIButtonColor.State.Disabled : UIButtonColor.State.Normal, false);
					}
					else
					{
						base.enabled = value;
					}
				}
			}
		}
	}

	// Token: 0x170000D7 RID: 215
	// (get) Token: 0x060008B2 RID: 2226 RVA: 0x000506A8 File Offset: 0x0004E8A8
	// (set) Token: 0x060008B3 RID: 2227 RVA: 0x000506C4 File Offset: 0x0004E8C4
	public string normalSprite
	{
		get
		{
			if (!this.mInitDone)
			{
				this.OnInit();
			}
			return this.mNormalSprite;
		}
		set
		{
			if (this.mSprite != null && !string.IsNullOrEmpty(this.mNormalSprite) && this.mNormalSprite == this.mSprite.spriteName)
			{
				this.mNormalSprite = value;
				this.SetSprite(value);
				NGUITools.SetDirty(this.mSprite);
			}
			else
			{
				this.mNormalSprite = value;
				if (this.mState == UIButtonColor.State.Normal)
				{
					this.SetSprite(value);
				}
			}
		}
	}

	// Token: 0x170000D8 RID: 216
	// (get) Token: 0x060008B4 RID: 2228 RVA: 0x00050744 File Offset: 0x0004E944
	// (set) Token: 0x060008B5 RID: 2229 RVA: 0x00050760 File Offset: 0x0004E960
	public Sprite normalSprite2D
	{
		get
		{
			if (!this.mInitDone)
			{
				this.OnInit();
			}
			return this.mNormalSprite2D;
		}
		set
		{
			if (this.mSprite2D != null && this.mNormalSprite2D == this.mSprite2D.sprite2D)
			{
				this.mNormalSprite2D = value;
				this.SetSprite(value);
				NGUITools.SetDirty(this.mSprite);
			}
			else
			{
				this.mNormalSprite2D = value;
				if (this.mState == UIButtonColor.State.Normal)
				{
					this.SetSprite(value);
				}
			}
		}
	}

	// Token: 0x060008B6 RID: 2230 RVA: 0x000507D0 File Offset: 0x0004E9D0
	protected override void OnInit()
	{
		base.OnInit();
		this.mSprite = (this.mWidget as UISprite);
		this.mSprite2D = (this.mWidget as UI2DSprite);
		if (this.mSprite != null)
		{
			this.mNormalSprite = this.mSprite.spriteName;
		}
		if (this.mSprite2D != null)
		{
			this.mNormalSprite2D = this.mSprite2D.sprite2D;
		}
	}

	// Token: 0x060008B7 RID: 2231 RVA: 0x0005084C File Offset: 0x0004EA4C
	protected override void OnEnable()
	{
		if (this.isEnabled)
		{
			if (this.mInitDone)
			{
				if (UICamera.currentScheme == UICamera.ControlScheme.Controller)
				{
					this.OnHover(UICamera.selectedObject == base.gameObject);
				}
				else if (UICamera.currentScheme == UICamera.ControlScheme.Mouse)
				{
					this.OnHover(UICamera.hoveredObject == base.gameObject);
				}
				else
				{
					this.SetState(UIButtonColor.State.Normal, false);
				}
			}
		}
		else
		{
			this.SetState(UIButtonColor.State.Disabled, true);
		}
	}

	// Token: 0x060008B8 RID: 2232 RVA: 0x000508D0 File Offset: 0x0004EAD0
	protected override void OnDragOver()
	{
		if (this.isEnabled && (this.dragHighlight || UICamera.currentTouch.pressed == base.gameObject))
		{
			base.OnDragOver();
		}
	}

	// Token: 0x060008B9 RID: 2233 RVA: 0x00050914 File Offset: 0x0004EB14
	protected override void OnDragOut()
	{
		if (this.isEnabled && (this.dragHighlight || UICamera.currentTouch.pressed == base.gameObject))
		{
			base.OnDragOut();
		}
	}

	// Token: 0x060008BA RID: 2234 RVA: 0x00050958 File Offset: 0x0004EB58
	protected virtual void OnClick()
	{
		if (UIButton.current == null && this.isEnabled)
		{
			UIButton.current = this;
			EventDelegate.Execute(this.onClick);
			UIButton.current = null;
		}
	}

	// Token: 0x060008BB RID: 2235 RVA: 0x00050998 File Offset: 0x0004EB98
	public override void SetState(UIButtonColor.State state, bool immediate)
	{
		base.SetState(state, immediate);
		if (this.mSprite != null)
		{
			switch (state)
			{
			case UIButtonColor.State.Normal:
				this.SetSprite(this.mNormalSprite);
				break;
			case UIButtonColor.State.Hover:
				this.SetSprite(this.hoverSprite);
				break;
			case UIButtonColor.State.Pressed:
				this.SetSprite(this.pressedSprite);
				break;
			case UIButtonColor.State.Disabled:
				this.SetSprite(this.disabledSprite);
				break;
			}
		}
		else if (this.mSprite2D != null)
		{
			switch (state)
			{
			case UIButtonColor.State.Normal:
				this.SetSprite(this.mNormalSprite2D);
				break;
			case UIButtonColor.State.Hover:
				this.SetSprite(this.hoverSprite2D);
				break;
			case UIButtonColor.State.Pressed:
				this.SetSprite(this.pressedSprite2D);
				break;
			case UIButtonColor.State.Disabled:
				this.SetSprite(this.disabledSprite2D);
				break;
			}
		}
	}

	// Token: 0x060008BC RID: 2236 RVA: 0x00050A98 File Offset: 0x0004EC98
	protected void SetSprite(string sp)
	{
		if (this.mSprite != null && !string.IsNullOrEmpty(sp) && this.mSprite.spriteName != sp)
		{
			this.mSprite.spriteName = sp;
			if (this.pixelSnap)
			{
				this.mSprite.MakePixelPerfect();
			}
		}
	}

	// Token: 0x060008BD RID: 2237 RVA: 0x00050AFC File Offset: 0x0004ECFC
	protected void SetSprite(Sprite sp)
	{
		if (sp != null && this.mSprite2D != null && this.mSprite2D.sprite2D != sp)
		{
			this.mSprite2D.sprite2D = sp;
			if (this.pixelSnap)
			{
				this.mSprite2D.MakePixelPerfect();
			}
		}
	}

	// Token: 0x040006AE RID: 1710
	public static UIButton current;

	// Token: 0x040006AF RID: 1711
	public bool dragHighlight;

	// Token: 0x040006B0 RID: 1712
	public string hoverSprite;

	// Token: 0x040006B1 RID: 1713
	public string pressedSprite;

	// Token: 0x040006B2 RID: 1714
	public string disabledSprite;

	// Token: 0x040006B3 RID: 1715
	public Sprite hoverSprite2D;

	// Token: 0x040006B4 RID: 1716
	public Sprite pressedSprite2D;

	// Token: 0x040006B5 RID: 1717
	public Sprite disabledSprite2D;

	// Token: 0x040006B6 RID: 1718
	public bool pixelSnap;

	// Token: 0x040006B7 RID: 1719
	public List<EventDelegate> onClick = new List<EventDelegate>();

	// Token: 0x040006B8 RID: 1720
	[NonSerialized]
	private UISprite mSprite;

	// Token: 0x040006B9 RID: 1721
	[NonSerialized]
	private UI2DSprite mSprite2D;

	// Token: 0x040006BA RID: 1722
	[NonSerialized]
	private string mNormalSprite;

	// Token: 0x040006BB RID: 1723
	[NonSerialized]
	private Sprite mNormalSprite2D;
}
