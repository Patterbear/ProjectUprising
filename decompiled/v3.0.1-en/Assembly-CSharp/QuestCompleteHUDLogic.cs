using System;
using UnityEngine;

// Token: 0x02000A4E RID: 2638
public class QuestCompleteHUDLogic : MonoBehaviour
{
	// Token: 0x06005037 RID: 20535 RVA: 0x0019C090 File Offset: 0x0019A290
	public static bool IsCurrentlyDisplaying()
	{
		return QuestCompleteHUDLogic._isCurrentlyDisplaying;
	}

	// Token: 0x06005038 RID: 20536 RVA: 0x0019C098 File Offset: 0x0019A298
	public void OnEnable()
	{
		NGUITools.SetActive(this.questFinished, false);
		NGUITools.SetActive(this.questBegin, false);
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
		if (null != this.slidingPanel)
		{
			UISlidingTab uislidingTab = this.slidingPanel;
			uislidingTab.onSlideEnded = (UISlidingTab.OnSlideEndedDelegate)Delegate.Combine(uislidingTab.onSlideEnded, new UISlidingTab.OnSlideEndedDelegate(this.OnSlideEnded));
		}
	}

	// Token: 0x06005039 RID: 20537 RVA: 0x0019C10C File Offset: 0x0019A30C
	public void OnSlideEnded()
	{
		if (this._waitingForClose)
		{
			this._waitingForClose = false;
			if (this.questFinished.activeSelf)
			{
				NGUITools.SetActive(this.questFinished, false);
			}
			else if (this.questBegin.activeSelf)
			{
				NGUITools.SetActive(this.questBegin, false);
				QuestCompleteHUDLogic._isCurrentlyDisplaying = false;
			}
			if (!QuestCompleteHUDLogic._isCurrentlyDisplaying && QuestCompleteHUDLogic.onQuestDisplayEnd != null)
			{
				QuestCompleteHUDLogic.onQuestDisplayEnd();
			}
		}
		else
		{
			this._OpenTime = Time.time;
			if (this.questFinished.activeSelf)
			{
				FusionAudio.PostEvent(FusionAudio.eEvent.Misc_QuestCompleteRewards, true);
			}
		}
	}

	// Token: 0x0600503A RID: 20538 RVA: 0x0019C1B8 File Offset: 0x0019A3B8
	public void OnLevelStart(LevelStartEvent e)
	{
		this.OnQuestChange();
		if (QuestCompleteHUDLogic.postQuestCompleteHUDLogicLevelStart != null)
		{
			QuestCompleteHUDLogic.postQuestCompleteHUDLogicLevelStart();
		}
	}

	// Token: 0x0600503B RID: 20539 RVA: 0x0019C1D4 File Offset: 0x0019A3D4
	public void Update()
	{
		if (QuestCompleteHUDLogic._isCurrentlyDisplaying && !this._waitingForClose && this._OpenTime >= 0f && Time.time - this._OpenTime > this.displayTime)
		{
			this._waitingForClose = true;
			this.slidingPanel.SlideClose();
		}
	}

	// Token: 0x0600503C RID: 20540 RVA: 0x0019C230 File Offset: 0x0019A430
	public void OnDestroy()
	{
		EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart));
	}

	// Token: 0x0600503D RID: 20541 RVA: 0x0019C248 File Offset: 0x0019A448
	public void OnQuestComplete()
	{
		this.DoDisplayCompletedQuest();
	}

	// Token: 0x0600503E RID: 20542 RVA: 0x0019C250 File Offset: 0x0019A450
	public void OnQuestChange()
	{
		this.DoDisplayNewQuest();
	}

	// Token: 0x0600503F RID: 20543 RVA: 0x0019C258 File Offset: 0x0019A458
	private void DoDisplayCompletedQuest()
	{
		if (null == this.questFinished)
		{
			return;
		}
	}

	// Token: 0x06005040 RID: 20544 RVA: 0x0019C26C File Offset: 0x0019A46C
	private void DoDisplayNewQuest()
	{
		if (null == this.questBegin)
		{
			return;
		}
		if (null != this.questFinished && this.questFinished.activeSelf)
		{
			return;
		}
	}

	// Token: 0x040054CD RID: 21709
	public static QuestCompleteHUDLogic.QuestDisplayEndDelegate onQuestDisplayEnd;

	// Token: 0x040054CE RID: 21710
	public static QuestCompleteHUDLogic.PostQuestCompleteHUDLogicLevelStart postQuestCompleteHUDLogicLevelStart;

	// Token: 0x040054CF RID: 21711
	public float displayTime = 5f;

	// Token: 0x040054D0 RID: 21712
	public GameObject questBegin;

	// Token: 0x040054D1 RID: 21713
	public GameObject questFinished;

	// Token: 0x040054D2 RID: 21714
	public UILabel uiLabelQuestBeginTitle;

	// Token: 0x040054D3 RID: 21715
	public UILabel uiLabelQuestFinishedTitle;

	// Token: 0x040054D4 RID: 21716
	public UILabel uiLabelQuestFinishedGoldAmount;

	// Token: 0x040054D5 RID: 21717
	public UILabel uiLabelQuestFinishedXPAmount;

	// Token: 0x040054D6 RID: 21718
	public UISlidingTab slidingPanel;

	// Token: 0x040054D7 RID: 21719
	private bool _waitingForClose;

	// Token: 0x040054D8 RID: 21720
	private float _OpenTime = -1f;

	// Token: 0x040054D9 RID: 21721
	private static bool _isCurrentlyDisplaying;

	// Token: 0x02000BAB RID: 2987
	// (Invoke) Token: 0x060059E8 RID: 23016
	public delegate void QuestDisplayEndDelegate();

	// Token: 0x02000BAC RID: 2988
	// (Invoke) Token: 0x060059EC RID: 23020
	public delegate void PostQuestCompleteHUDLogicLevelStart();
}
