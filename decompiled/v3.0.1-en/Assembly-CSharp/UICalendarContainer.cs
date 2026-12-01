using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000AE4 RID: 2788
public class UICalendarContainer : FusionScreenUI
{
	// Token: 0x06005554 RID: 21844 RVA: 0x001B79A8 File Offset: 0x001B5BA8
	public void Start()
	{
		if (this.showLoginCalendarOnStart)
		{
			this.ShowLoginBonus();
		}
		else
		{
			this.ShowOpportunities();
		}
	}

	// Token: 0x06005555 RID: 21845 RVA: 0x001B79C8 File Offset: 0x001B5BC8
	public void ShowLoginBonus()
	{
		if (this._currentCalendar is UIOpportunitiesCalendar)
		{
			base.PushStackAction(delegate
			{
				this.ShowOpportunities();
			});
		}
		this.ShowCalendar(this.loginBonusPrefab);
		this.loginBonusButton.gameObject.SetActive(false);
		this.influenceButton.gameObject.SetActive(false);
		this.opportunityButton.gameObject.SetActive(GlobalUIData.Instance.canShowOpportunities.EvaluateCondition());
		(this._currentCalendar as UILoginBonus).fromMakeUpStamp = this.fromMakeupStamp;
	}

	// Token: 0x06005556 RID: 21846 RVA: 0x001B7A5C File Offset: 0x001B5C5C
	public void ShowOpportunities()
	{
		if (!GlobalUIData.Instance.canShowOpportunities.EvaluateCondition())
		{
			if (!(this._currentCalendar is UILoginBonus))
			{
				this.ShowLoginBonus();
			}
			return;
		}
		if (this._currentCalendar is UILoginBonus)
		{
			base.PushStackAction(delegate
			{
				this.ShowLoginBonus();
			});
		}
		this.ShowCalendar(this.opportunityPrefab);
		this.loginBonusButton.gameObject.SetActive(true);
		this.influenceButton.gameObject.SetActive(true);
		this.opportunityButton.gameObject.SetActive(false);
	}

	// Token: 0x06005557 RID: 21847 RVA: 0x001B7AF8 File Offset: 0x001B5CF8
	private void ShowCalendar(ResourcesReference prefab)
	{
		if (this._currentCalendar != null)
		{
			UnityEngine.Object.Destroy(this._currentCalendar.GetGameObject);
		}
		this._currentCalendar = (NGUITools.AddChild(this.calendarHolder, (GameObject)prefab.Value).GetComponent(typeof(IDailyCalendar)) as IDailyCalendar);
		this._currentCalendar.CalendarParent = this;
		List<UIPanel> list = new List<UIPanel>();
		list.AddRange(this._currentCalendar.GetGameObject.GetComponentsInChildren<UIPanel>());
		this.Window.SetExtraPanels(list, true);
	}

	// Token: 0x06005558 RID: 21848 RVA: 0x001B7B88 File Offset: 0x001B5D88
	public static UICalendarContainer ShowCalendar(bool showLoginCalendar)
	{
		GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/General/UI_Calendar_Container", UIHierarchyHelper.eUIType.NewPanel, null, false);
		if (gameObject != null)
		{
			UICalendarContainer component = gameObject.GetComponent<UICalendarContainer>();
			if (component != null)
			{
				component.showLoginCalendarOnStart = showLoginCalendar;
			}
			return component;
		}
		return null;
	}

	// Token: 0x04005A3F RID: 23103
	public GameObject calendarHolder;

	// Token: 0x04005A40 RID: 23104
	public UIButton loginBonusButton;

	// Token: 0x04005A41 RID: 23105
	public UIButton opportunityButton;

	// Token: 0x04005A42 RID: 23106
	public UIButton influenceButton;

	// Token: 0x04005A43 RID: 23107
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference loginBonusPrefab;

	// Token: 0x04005A44 RID: 23108
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference opportunityPrefab;

	// Token: 0x04005A45 RID: 23109
	public bool showLoginCalendarOnStart;

	// Token: 0x04005A46 RID: 23110
	[HideInInspector]
	public bool fromMakeupStamp;

	// Token: 0x04005A47 RID: 23111
	private IDailyCalendar _currentCalendar;
}
