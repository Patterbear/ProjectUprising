using System;
using UnityEngine;

// Token: 0x0200010D RID: 269
[AddComponentMenu("NGUI/UI/Image Button")]
public class UIImageButton : MonoBehaviour
{
	// Token: 0x170000E0 RID: 224
	// (get) Token: 0x0600095D RID: 2397 RVA: 0x000545D8 File Offset: 0x000527D8
	// (set) Token: 0x0600095E RID: 2398 RVA: 0x00054600 File Offset: 0x00052800
	public bool isEnabled
	{
		get
		{
			Collider component = base.GetComponent<Collider>();
			return component && component.enabled;
		}
		set
		{
			Collider component = base.GetComponent<Collider>();
			if (!component)
			{
				return;
			}
			if (component.enabled != value)
			{
				component.enabled = value;
				this.UpdateImage();
			}
		}
	}

	// Token: 0x0600095F RID: 2399 RVA: 0x0005463C File Offset: 0x0005283C
	private void OnEnable()
	{
		if (this.target == null)
		{
			this.target = base.GetComponentInChildren<UISprite>();
		}
		this.UpdateImage();
	}

	// Token: 0x06000960 RID: 2400 RVA: 0x00054664 File Offset: 0x00052864
	private void OnValidate()
	{
		if (this.target != null)
		{
			if (string.IsNullOrEmpty(this.normalSprite))
			{
				this.normalSprite = this.target.spriteName;
			}
			if (string.IsNullOrEmpty(this.hoverSprite))
			{
				this.hoverSprite = this.target.spriteName;
			}
			if (string.IsNullOrEmpty(this.pressedSprite))
			{
				this.pressedSprite = this.target.spriteName;
			}
			if (string.IsNullOrEmpty(this.disabledSprite))
			{
				this.disabledSprite = this.target.spriteName;
			}
		}
	}

	// Token: 0x06000961 RID: 2401 RVA: 0x00054708 File Offset: 0x00052908
	private void UpdateImage()
	{
		if (this.target != null)
		{
			if (this.isEnabled)
			{
				this.SetSprite((!UICamera.IsHighlighted(base.gameObject)) ? this.normalSprite : this.hoverSprite);
			}
			else
			{
				this.SetSprite(this.disabledSprite);
			}
		}
	}

	// Token: 0x06000962 RID: 2402 RVA: 0x0005476C File Offset: 0x0005296C
	private void OnHover(bool isOver)
	{
		if (this.isEnabled && this.target != null)
		{
			this.SetSprite((!isOver) ? this.normalSprite : this.hoverSprite);
		}
	}

	// Token: 0x06000963 RID: 2403 RVA: 0x000547A8 File Offset: 0x000529A8
	private void OnPress(bool pressed)
	{
		if (pressed)
		{
			this.SetSprite(this.pressedSprite);
		}
		else
		{
			this.UpdateImage();
		}
	}

	// Token: 0x06000964 RID: 2404 RVA: 0x000547C8 File Offset: 0x000529C8
	private void SetSprite(string sprite)
	{
		if (this.target.atlas == null || this.target.atlas.GetSprite(sprite) == null)
		{
			return;
		}
		this.target.spriteName = sprite;
		if (this.pixelSnap)
		{
			this.target.MakePixelPerfect();
		}
	}

	// Token: 0x04000773 RID: 1907
	public UISprite target;

	// Token: 0x04000774 RID: 1908
	public string normalSprite;

	// Token: 0x04000775 RID: 1909
	public string hoverSprite;

	// Token: 0x04000776 RID: 1910
	public string pressedSprite;

	// Token: 0x04000777 RID: 1911
	public string disabledSprite;

	// Token: 0x04000778 RID: 1912
	public bool pixelSnap = true;
}
