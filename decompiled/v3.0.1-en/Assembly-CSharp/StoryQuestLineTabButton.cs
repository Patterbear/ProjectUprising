using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020009BB RID: 2491
public class StoryQuestLineTabButton : MonoBehaviour
{
	// Token: 0x17000C60 RID: 3168
	// (get) Token: 0x06004B82 RID: 19330 RVA: 0x001856D8 File Offset: 0x001838D8
	// (set) Token: 0x06004B83 RID: 19331 RVA: 0x001856E0 File Offset: 0x001838E0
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
				if (this.questLogController.tabBGValuesFromController)
				{
					if (this._selected)
					{
						component.pressed = this.questLogController.tabBGSelectedColor;
						component.hover = this.questLogController.tabBGSelectedColor;
						component.defaultColor = this.questLogController.tabBGSelectedColor;
						component.disabledColor = this.questLogController.tabBGSelectedDisabledColor;
					}
					else
					{
						component.pressed = this.questLogController.tabBGNormalColor;
						component.hover = this.questLogController.tabBGNormalColor;
						component.defaultColor = this.questLogController.tabBGNormalColor;
						component.disabledColor = this.questLogController.tabBGNormalDisabledColor;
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
				componentInChildren.color = ((!this._selected) ? this.questLogController.labelNormalColor : this.questLogController.labelSelectColor);
			}
		}
	}

	// Token: 0x06004B84 RID: 19332 RVA: 0x0018580C File Offset: 0x00183A0C
	public void Awake()
	{
		this.questLogController.OnScreenSwitched -= this.OnScreenSwitched;
		this.questLogController.OnScreenSwitched += this.OnScreenSwitched;
		this.Selected = (this.questLogController.ScreenState == this.screen);
	}

	// Token: 0x06004B85 RID: 19333 RVA: 0x00185860 File Offset: 0x00183A60
	public void OnDestroy()
	{
		if (this.questLogController != null)
		{
			this.questLogController.OnScreenSwitched -= this.OnScreenSwitched;
		}
	}

	// Token: 0x06004B86 RID: 19334 RVA: 0x00185898 File Offset: 0x00183A98
	public void OnTabClicked()
	{
		this.questLogController.SetScreen(this.screen);
	}

	// Token: 0x06004B87 RID: 19335 RVA: 0x001858AC File Offset: 0x00183AAC
	public void OnScreenSwitched(QuestLine.eType screen)
	{
		this.Selected = (screen == this.screen);
	}

	// Token: 0x0400507B RID: 20603
	public StoryQuestLogHUDLogic questLogController;

	// Token: 0x0400507C RID: 20604
	public QuestLine.eType screen;

	// Token: 0x0400507D RID: 20605
	private bool _selected;
}
