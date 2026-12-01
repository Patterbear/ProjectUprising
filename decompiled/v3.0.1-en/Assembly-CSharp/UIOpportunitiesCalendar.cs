using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A3C RID: 2620
public class UIOpportunitiesCalendar : MonoBehaviour, IDailyCalendar
{
	// Token: 0x17000CEE RID: 3310
	// (get) Token: 0x06004FBC RID: 20412 RVA: 0x0019A2C0 File Offset: 0x001984C0
	// (set) Token: 0x06004FBD RID: 20413 RVA: 0x0019A2C8 File Offset: 0x001984C8
	public UICalendarContainer CalendarParent { get; set; }

	// Token: 0x17000CEF RID: 3311
	// (get) Token: 0x06004FBE RID: 20414 RVA: 0x0019A2D4 File Offset: 0x001984D4
	public GameObject GetGameObject
	{
		get
		{
			return base.gameObject;
		}
	}

	// Token: 0x17000CF0 RID: 3312
	// (get) Token: 0x06004FBF RID: 20415 RVA: 0x0019A2DC File Offset: 0x001984DC
	// (set) Token: 0x06004FC0 RID: 20416 RVA: 0x0019A2E4 File Offset: 0x001984E4
	public static bool WasOpenedOnceThisSession { get; private set; }

	// Token: 0x06004FC1 RID: 20417 RVA: 0x0019A2EC File Offset: 0x001984EC
	public void OnContinue()
	{
		if (this.CalendarParent != null)
		{
			this.CalendarParent.Close();
		}
	}

	// Token: 0x06004FC2 RID: 20418 RVA: 0x0019A30C File Offset: 0x0019850C
	public void OnDestroy()
	{
		UIOpportunitiesCalendar.WasOpenedOnceThisSession = true;
		this._opportunityManager.OnOpportunitiesRefreshed -= this.OnOpportunitiesRefreshed;
	}

	// Token: 0x06004FC3 RID: 20419 RVA: 0x0019A32C File Offset: 0x0019852C
	private void Awake()
	{
		this._opportunityManager = Hub.Instance.GetManager<FusionOpportunityManager>();
		NGUITools.SetActive(this.extraInfoMessage.gameObject, false);
	}

	// Token: 0x06004FC4 RID: 20420 RVA: 0x0019A350 File Offset: 0x00198550
	private void Start()
	{
		this.monthlyBoardTitle.SetFormattedText("ID_UI_Monthly_Stamp_Sheet", new object[]
		{
			this.GetLocalizedMonthName()
		});
		bool flag = false;
		this.FillMonthlyBoard();
		if (flag)
		{
			base.StartCoroutine(this.PlayNewOpportunityAnimation());
		}
		this._opportunityManager.OnOpportunitiesRefreshed += this.OnOpportunitiesRefreshed;
	}

	// Token: 0x06004FC5 RID: 20421 RVA: 0x0019A3B0 File Offset: 0x001985B0
	private void Update()
	{
	}

	// Token: 0x06004FC6 RID: 20422 RVA: 0x0019A3B4 File Offset: 0x001985B4
	private void OnOpportunitiesRefreshed(List<ActiveFusionOpportunity> activeOpps)
	{
		this.FillMonthlyBoard();
	}

	// Token: 0x06004FC7 RID: 20423 RVA: 0x0019A3BC File Offset: 0x001985BC
	private IEnumerator PlayNewOpportunityAnimation()
	{
		yield return new WaitForSeconds(1f);
		yield return base.StartCoroutine(this.RevealWidget(this.monthlyBoardContainer, 0.2f));
		if (!UIOpportunitiesCalendar.WasOpenedOnceThisSession)
		{
			int currentDay = 0;
			GameObject target = this.GetIcon(currentDay).gameObject;
			UIStampIcon stampIcon = target.GetComponentInChildren<UIStampIcon>();
			stampIcon.Reveal();
			UIInsert insert = target.GetComponentInChildren<UIInsert>();
			insert.LoadFromPrefab("Bundles/VFX/FX_MiscObjects/FX_Pop");
			yield return new WaitForSeconds(0.3f);
		}
		yield break;
	}

	// Token: 0x06004FC8 RID: 20424 RVA: 0x0019A3D8 File Offset: 0x001985D8
	private IEnumerator RevealWidget(UIWidget w, float duration = 0.2f)
	{
		if (duration > 0f)
		{
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_DailyLogin_StampSheet, true);
			TweenAlpha.Begin(w.gameObject, duration, 1f);
			TweenScale.Begin(w.gameObject, duration, Vector3.one);
			yield return new WaitForSeconds(duration + 0.2f);
			yield break;
		}
		w.alpha = 1f;
		w.transform.localScale = Vector3.one;
		yield break;
	}

	// Token: 0x06004FC9 RID: 20425 RVA: 0x0019A408 File Offset: 0x00198608
	private void FillMonthlyBoard()
	{
		List<EndedFusionOpportunity> endedOpportunities = this._opportunityManager.EndedOpportunities;
		endedOpportunities.Sort((EndedFusionOpportunity x, EndedFusionOpportunity y) => x.Day.CompareTo(y.Day));
		int daysInMonth = this._opportunityManager.daysInMonth;
		if (daysInMonth < this._icons.Count)
		{
			this._icons.RemoveRange(daysInMonth, this._icons.Count - daysInMonth);
		}
		if (this.guaranteedOpportunityList == null)
		{
			this.guaranteedOpportunityList = new List<UIGuaranteedOpportunityEntry>();
		}
		List<GuaranteedOpportuntiyEntry> list = this._opportunityManager.GuaranteedOpportunities.GuaranteedOpportunityList;
		this.guaranteedOpportunityList.RemoveAll((UIGuaranteedOpportunityEntry x) => x == null);
		for (int i = list.Count; i < this.guaranteedOpportunityList.Count; i++)
		{
			UnityEngine.Object.Destroy(this.guaranteedOpportunityList[i].gameObject);
		}
		if (this.guaranteedOpportunityList.Count > list.Count)
		{
			this.guaranteedOpportunityList.RemoveRange(list.Count, this.guaranteedOpportunityList.Count - list.Count);
		}
		for (int j = 0; j < list.Count; j++)
		{
			if (j == this.guaranteedOpportunityList.Count)
			{
				UIGuaranteedOpportunityEntry item = UIGuaranteedOpportunityEntry.Create(this.guaranteedOpportunitiesContainer.gameObject, j);
				this.guaranteedOpportunityList.Add(item);
			}
			this.guaranteedOpportunityList[j].guaranteed = list[j].Count;
			this.guaranteedOpportunityList[j].rarity = list[j].Rarity;
			this.guaranteedOpportunityList[j].count = 0;
		}
		int k = 0;
		int num = 0;
		while (k < daysInMonth)
		{
			OpportunityIconController icon = this.GetIcon(k);
			if (num >= endedOpportunities.Count || endedOpportunities[num].Day != k + 1)
			{
				icon.Init(k + 1, null, false);
			}
			else
			{
				icon.Init(k + 1, endedOpportunities[num], endedOpportunities.Count == num + 1);
				for (int l = 0; l < this.guaranteedOpportunityList.Count; l++)
				{
					if (endedOpportunities[num].Rarity == this.guaranteedOpportunityList[l].rarity)
					{
						this.guaranteedOpportunityList[l].count++;
					}
				}
				num++;
			}
			k++;
		}
		this.monthlyBoardContainer.GetComponent<UIGrid>().Reposition();
		for (int m = 0; m < this.guaranteedOpportunityList.Count; m++)
		{
			this.guaranteedOpportunityList[m].Init((m % 2 != 0) ? this.guaranteedOppColorOdd : this.guaranteedOppColorEven);
		}
		this.guaranteedOpportunitiesContainer.Reposition();
	}

	// Token: 0x06004FCA RID: 20426 RVA: 0x0019A71C File Offset: 0x0019891C
	private OpportunityIconController GetIcon(int index)
	{
		if (index == this._icons.Count)
		{
			OpportunityIconController opportunityIconController = OpportunityIconController.Create(this.monthlyBoardContainer.gameObject);
			opportunityIconController.name = "Opportunity_Icon_" + index.ToString("00");
			this._icons.Add(opportunityIconController);
		}
		else if (index > this._icons.Count)
		{
			DebugSystem.LogError("Indices of OpportunityIcons Messed Up");
			return null;
		}
		return this._icons[index];
	}

	// Token: 0x06004FCB RID: 20427 RVA: 0x0019A7A4 File Offset: 0x001989A4
	private string GetLocalizedMonthName()
	{
		return GlobalStringData.GetLocalizedString(string.Format("ID_UI_{0}", this.Months[this._opportunityManager.currentMonth - 1].ToUpper()), true);
	}

	// Token: 0x04005472 RID: 21618
	public UILabel monthlyBoardTitle;

	// Token: 0x04005473 RID: 21619
	public UILabel extraInfoMessage;

	// Token: 0x04005474 RID: 21620
	public UIWidget monthlyBoardContainer;

	// Token: 0x04005475 RID: 21621
	public UIGrid guaranteedOpportunitiesContainer;

	// Token: 0x04005476 RID: 21622
	public Color guaranteedOppColorEven;

	// Token: 0x04005477 RID: 21623
	public Color guaranteedOppColorOdd;

	// Token: 0x04005478 RID: 21624
	private List<UIGuaranteedOpportunityEntry> guaranteedOpportunityList;

	// Token: 0x04005479 RID: 21625
	private FusionOpportunityManager _opportunityManager;

	// Token: 0x0400547A RID: 21626
	private string[] Months = new string[]
	{
		"january",
		"february",
		"march",
		"april",
		"may",
		"june",
		"july",
		"august",
		"september",
		"october",
		"november",
		"december"
	};

	// Token: 0x0400547B RID: 21627
	private List<OpportunityIconController> _icons = new List<OpportunityIconController>();
}
