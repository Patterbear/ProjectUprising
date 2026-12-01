using System;
using UnityEngine;

// Token: 0x020009B1 RID: 2481
public class GuildTabButton : MonoBehaviour
{
	// Token: 0x17000C5A RID: 3162
	// (get) Token: 0x06004B2B RID: 19243 RVA: 0x00183808 File Offset: 0x00181A08
	// (set) Token: 0x06004B2C RID: 19244 RVA: 0x00183810 File Offset: 0x00181A10
	public eGuildScreen Screen
	{
		get
		{
			return this._screen;
		}
		set
		{
			this._screen = value;
			UILabel componentInChildren = base.GetComponentInChildren<UILabel>();
			if (null != componentInChildren)
			{
				componentInChildren.text = this._screen.GetTabTitle();
			}
		}
	}

	// Token: 0x17000C5B RID: 3163
	// (get) Token: 0x06004B2D RID: 19245 RVA: 0x00183848 File Offset: 0x00181A48
	// (set) Token: 0x06004B2E RID: 19246 RVA: 0x00183850 File Offset: 0x00181A50
	public bool Selected
	{
		get
		{
			return this._selected;
		}
		set
		{
			this._selected = value;
			UIButton component = base.GetComponent<UIButton>();
			if (component != null)
			{
				if (this.guildUIController.tabBGValuesFromController)
				{
					if (this._selected)
					{
						component.pressed = this.guildUIController.tabBGSelectedColor;
						component.hover = this.guildUIController.tabBGSelectedColor;
						component.defaultColor = this.guildUIController.tabBGSelectedColor;
						component.disabledColor = this.guildUIController.tabBGSelectedDisabledColor;
					}
					else
					{
						component.pressed = this.guildUIController.tabBGNormalColor;
						component.hover = this.guildUIController.tabBGNormalColor;
						component.defaultColor = this.guildUIController.tabBGNormalColor;
						component.disabledColor = this.guildUIController.tabBGNormalDisabledColor;
					}
				}
				else
				{
					UIUtils.SetButtonColor(component, (!this._selected) ? eButtonColor.Blue : eButtonColor.Orange);
				}
			}
			UILabel componentInChildren = base.GetComponentInChildren<UILabel>();
			if (componentInChildren != null)
			{
				componentInChildren.color = ((!this._selected) ? this.guildUIController.labelNormalColor : this.guildUIController.labelSelectColor);
			}
		}
	}

	// Token: 0x06004B2F RID: 19247 RVA: 0x0018397C File Offset: 0x00181B7C
	public void Awake()
	{
		this.guildUIController.OnScreenSwitched += this.OnScreenSwitched;
		this.Selected = (this.guildUIController.ScreenState == this._screen);
	}

	// Token: 0x06004B30 RID: 19248 RVA: 0x001839BC File Offset: 0x00181BBC
	public void OnDestroy()
	{
		if (this.guildUIController != null)
		{
			this.guildUIController.OnScreenSwitched -= this.OnScreenSwitched;
		}
	}

	// Token: 0x06004B31 RID: 19249 RVA: 0x001839F4 File Offset: 0x00181BF4
	public void OnTabClicked()
	{
		this.guildUIController.SetScreen(this._screen, null);
	}

	// Token: 0x06004B32 RID: 19250 RVA: 0x00183A08 File Offset: 0x00181C08
	public void OnScreenSwitched(eGuildScreen screen)
	{
		this.Selected = (screen == this._screen);
	}

	// Token: 0x0400501C RID: 20508
	public GuildUIController guildUIController;

	// Token: 0x0400501D RID: 20509
	private eGuildScreen _screen;

	// Token: 0x0400501E RID: 20510
	private bool _selected;
}
