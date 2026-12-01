using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A03 RID: 2563
public class UILoginBonus : MonoBehaviour, IDailyCalendar
{
	// Token: 0x17000CC2 RID: 3266
	// (get) Token: 0x06004E31 RID: 20017 RVA: 0x00191DB0 File Offset: 0x0018FFB0
	// (set) Token: 0x06004E32 RID: 20018 RVA: 0x00191DB8 File Offset: 0x0018FFB8
	public UICalendarContainer CalendarParent { get; set; }

	// Token: 0x17000CC3 RID: 3267
	// (get) Token: 0x06004E33 RID: 20019 RVA: 0x00191DC4 File Offset: 0x0018FFC4
	public GameObject GetGameObject
	{
		get
		{
			return base.gameObject;
		}
	}

	// Token: 0x17000CC4 RID: 3268
	// (get) Token: 0x06004E34 RID: 20020 RVA: 0x00191DCC File Offset: 0x0018FFCC
	// (set) Token: 0x06004E35 RID: 20021 RVA: 0x00191DD4 File Offset: 0x0018FFD4
	public static bool WasOpenedOnceThisSession { get; private set; }

	// Token: 0x06004E36 RID: 20022 RVA: 0x00191DDC File Offset: 0x0018FFDC
	public void OnContinue()
	{
		if (this.CalendarParent != null)
		{
			this.CalendarParent.Close();
		}
	}

	// Token: 0x06004E37 RID: 20023 RVA: 0x00191DFC File Offset: 0x0018FFFC
	public void OnDestroy()
	{
		UILoginBonus.WasOpenedOnceThisSession = true;
		SparxFusionLoginRewardsManager rewardsManager = this._rewardsManager;
		rewardsManager.OnLoginRewardsUpdate = (SparxFusionLoginRewardsManager.LoginRewardsUpdate)Delegate.Remove(rewardsManager.OnLoginRewardsUpdate, new SparxFusionLoginRewardsManager.LoginRewardsUpdate(this.OnLoginRewardsUpdate));
	}

	// Token: 0x06004E38 RID: 20024 RVA: 0x00191E2C File Offset: 0x0019002C
	private void Awake()
	{
		this._rewardsManager = Hub.Instance.GetManager<SparxFusionLoginRewardsManager>();
		this.OnLoginRewardsUpdate();
		bool flag = this._rewardsManager.HasNewPrizes && ((this._monthlyBoard != null && UILoginBonus._previousMonthlyBoardProgress != this._monthlyBoard.Progress) || (this._weeklyBoard != null && UILoginBonus._previousWeeklyBoardProgress != this._weeklyBoard.Progress));
		if (flag)
		{
			this.weeklyBoardContainer.alpha = 0f;
			this.weeklyHeadlineWidget.alpha = 0f;
			this.monthlyBoardContainer.alpha = 0f;
			this.monthlyHeadlineWidget.alpha = 0f;
		}
		NGUITools.SetActive(this.extraInfoMessage.gameObject, !flag);
	}

	// Token: 0x06004E39 RID: 20025 RVA: 0x00191F04 File Offset: 0x00190104
	private void Start()
	{
		this.monthlyBoardTitle.SetFormattedText("ID_UI_Monthly_Stamp_Sheet", new object[]
		{
			this.GetLocalizedMonthName()
		});
		bool flag = this._rewardsManager.HasNewPrizes && ((this._monthlyBoard != null && UILoginBonus._previousMonthlyBoardProgress != this._monthlyBoard.Progress) || (this._weeklyBoard != null && UILoginBonus._previousWeeklyBoardProgress != this._weeklyBoard.Progress));
		this.FillWeeklyBoard();
		this.FillMonthlyBoard();
		if (flag)
		{
			base.StartCoroutine(this.PlayNewStampAnimations());
		}
		SparxFusionLoginRewardsManager rewardsManager = this._rewardsManager;
		rewardsManager.OnLoginRewardsUpdate = (SparxFusionLoginRewardsManager.LoginRewardsUpdate)Delegate.Combine(rewardsManager.OnLoginRewardsUpdate, new SparxFusionLoginRewardsManager.LoginRewardsUpdate(this.OnLoginRewardsUpdate));
	}

	// Token: 0x06004E3A RID: 20026 RVA: 0x00191FD0 File Offset: 0x001901D0
	private void Update()
	{
		this.UpdateCountdown();
	}

	// Token: 0x06004E3B RID: 20027 RVA: 0x00191FD8 File Offset: 0x001901D8
	private void OnLoginRewardsUpdate()
	{
		this._monthlyBoard = this._rewardsManager.MonthlyBoard;
		this._weeklyBoard = this._rewardsManager.WeeklyBoard;
		int now = EB.Time.Now;
		if (this._monthlyBoard != null)
		{
			this._monthlySheetEndInSeconds = (float)(this._monthlyBoard.endTimestamp - now);
		}
		if (this._rewardsManager != null)
		{
			this._gameDayEndInSeconds = (float)(this._rewardsManager.endOfDayTimestamp - now);
		}
	}

	// Token: 0x06004E3C RID: 20028 RVA: 0x0019204C File Offset: 0x0019024C
	private void UpdateCountdown()
	{
		string text = "--";
		if (this._gameDayEndInSeconds > 0f)
		{
			this._gameDayEndInSeconds -= UnityEngine.Time.deltaTime;
			TimeSpan timeSpan = TimeSpan.FromSeconds((double)this._gameDayEndInSeconds);
			text = string.Format("{0:00}:{1:00}:{2:00}", timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);
		}
		else if (this._gameDayEndInSeconds != -1f)
		{
			this._gameDayEndInSeconds = -1f;
			this._rewardsManager.RequestLoginRewardsStatus();
		}
		if (this._monthlySheetEndInSeconds > 0f)
		{
			this._monthlySheetEndInSeconds -= UnityEngine.Time.deltaTime;
		}
		TimeSpan timeSpan2 = TimeSpan.FromSeconds((double)this._monthlySheetEndInSeconds);
		this.extraInfoMessage.SetFormattedText("ID_UI_LogIn_Reward_Reminder", new object[]
		{
			text,
			timeSpan2.Days
		});
	}

	// Token: 0x06004E3D RID: 20029 RVA: 0x00192140 File Offset: 0x00190340
	private IEnumerator PlayNewStampAnimations()
	{
		yield return new WaitForSeconds(0.5f);
		yield return base.StartCoroutine(this.RevealWidget(this.weeklyBoardContainer, 0.2f));
		this.weeklyHeadlineFlash.StartTitleFlashFX();
		yield return new WaitForSeconds(this.weeklyHeadlineFlash.revealTime);
		yield return base.StartCoroutine(this.RevealHeadline(this.weeklyHeadlineWidget, 0.2f));
		yield return new WaitForSeconds(0.2f);
		if (this._weeklyBoard != null && this._weeklyBoard.HasPrizes && UILoginBonus._previousWeeklyBoardProgress != this._weeklyBoard.Progress)
		{
			UILoginBonus._previousWeeklyBoardProgress = this._weeklyBoard.Progress;
			this.PlayNewStampAnimation(this.weeklyIcons.transform.GetChild(this._weeklyBoard.Progress).gameObject, false);
			yield return new WaitForSeconds(0.15f);
			yield return base.StartCoroutine(this.ShowMessageToast(this.weeklyRewardMessage, GlobalStringData.GetLocalizedString("ID_UI_Weekly_Stamp", true), 2f));
			yield return base.StartCoroutine(this.DisplayPrizes(this.weeklyRewardMessage, this._weeklyBoard.prizesAwarded));
		}
		yield return base.StartCoroutine(this.RevealWidget(this.monthlyBoardContainer, 0.2f));
		this.monthlyHeadlineFlash.StartTitleFlashFX();
		yield return new WaitForSeconds(this.monthlyHeadlineFlash.revealTime);
		yield return base.StartCoroutine(this.RevealHeadline(this.monthlyHeadlineWidget, 0.2f));
		yield return new WaitForSeconds(0.2f);
		if (this._monthlyBoard != null && this._monthlyBoard.HasPrizes && UILoginBonus._previousMonthlyBoardProgress != this._monthlyBoard.Progress)
		{
			UILoginBonus._previousMonthlyBoardProgress = this._monthlyBoard.Progress;
			if (this._monthlyBoard.Progress < 28)
			{
				this.PlayNewStampAnimation(this.monthlyIcons.transform.GetChild(this._monthlyBoard.Progress).gameObject, true);
				yield return new WaitForSeconds(0.3f);
				string messageID = (!this.fromMakeUpStamp) ? "ID_UI_Daily_Stamp" : "ID_UI_MakeUp_Stamp";
				yield return base.StartCoroutine(this.ShowMessageToast(this.monthlyRewardMessage, GlobalStringData.GetLocalizedString(messageID, true), 2f));
				yield return base.StartCoroutine(this.DisplayPrizes(this.monthlyRewardMessage, this._monthlyBoard.prizesAwarded));
			}
		}
		List<RedeemerItem> redeemers = new List<RedeemerItem>();
		if (this._monthlyBoard != null && this._monthlyBoard.HasPrizes)
		{
			redeemers.AddRange(this._monthlyBoard.tiles[Math.Min(this._monthlyBoard.Progress, 28)].prizes);
		}
		if (this._weeklyBoard != null && this._weeklyBoard.HasPrizes)
		{
			redeemers.AddRange(this._weeklyBoard.tiles[this._weeklyBoard.Progress].prizes);
		}
		redeemers = redeemers.ProcessForUIDisplay(false);
		if (redeemers.Count > 0)
		{
			new UILoginBonusConfirmationModel
			{
				redeemers = redeemers,
				action = delegate(eModalButtons button)
				{
					if (this != null && this.extraInfoMessage != null)
					{
						NGUITools.SetActive(this.extraInfoMessage.gameObject, true);
					}
				}
			}.CreateAndShow();
		}
		else
		{
			NGUITools.SetActive(this.extraInfoMessage.gameObject, true);
		}
		yield break;
	}

	// Token: 0x06004E3E RID: 20030 RVA: 0x0019215C File Offset: 0x0019035C
	private void PlayNewStampAnimation(GameObject target, bool isMonthly)
	{
		UIStampIcon componentInChildren = target.GetComponentInChildren<UIStampIcon>();
		componentInChildren.Reveal();
		if (isMonthly)
		{
			UIInsert componentInChildren2 = target.GetComponentInChildren<UIInsert>();
			componentInChildren2.LoadFromPrefab("Bundles/VFX/FX_SWAT_UI/SW_FX_UI_StampParticles");
		}
		else
		{
			UIInsert componentInChildren3 = target.GetComponentInChildren<UIInsert>();
			componentInChildren3.LoadFromPrefab("Bundles/VFX/FX_SWAT_UI/SW_FX_UI_CalendarCheckParticles");
		}
	}

	// Token: 0x06004E3F RID: 20031 RVA: 0x001921A8 File Offset: 0x001903A8
	private IEnumerator DisplayPrizes(UILabel label, List<RedeemerItem> prizes)
	{
		for (int i = 0; i < prizes.Count; i++)
		{
			if (prizes[i].GetPrizeType() != PrizeData.PrizeType.Unknown && (!prizes[i].Type.StartsWith("adminmail") || prizes[i].GetPrizeType() == PrizeData.PrizeType.Stamp))
			{
				yield return base.StartCoroutine(this.ShowMessageToast(label, prizes[i].GetLocalizedPrizeName(), 2f));
			}
		}
		yield break;
	}

	// Token: 0x06004E40 RID: 20032 RVA: 0x001921E0 File Offset: 0x001903E0
	private IEnumerator ShowMessageToast(UILabel label, string message, float time)
	{
		UITweenActivator appear = new UITweenActivator(label.gameObject, 0, true);
		UITweenActivator disappear = new UITweenActivator(label.gameObject, 1, true);
		label.SetFormattedText("ID_UI_Prize_Awarded", new object[]
		{
			message
		});
		appear.PlayForward();
		while (appear.IsRunning)
		{
			yield return null;
		}
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_DailyLogin_StampAwarded, true);
		yield return new WaitForSeconds(time);
		disappear.PlayForward();
		while (disappear.IsRunning)
		{
			yield return null;
		}
		yield break;
	}

	// Token: 0x06004E41 RID: 20033 RVA: 0x00192220 File Offset: 0x00190420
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

	// Token: 0x06004E42 RID: 20034 RVA: 0x00192250 File Offset: 0x00190450
	private IEnumerator RevealHeadline(UIWidget w, float duration = 0.2f)
	{
		TweenAlpha.Begin(w.gameObject, duration, 1f);
		yield return new WaitForSeconds(duration + 0.2f);
		yield break;
	}

	// Token: 0x06004E43 RID: 20035 RVA: 0x00192280 File Offset: 0x00190480
	private void FillWeeklyBoard()
	{
		if (this._weeklyBoard != null)
		{
			this.FillBoard(this.weeklyIcons.gameObject, this._weeklyBoard, UIStampIcon.eStampType.Weekly, this._weeklyBoard.HasPrizes && UILoginBonus._previousWeeklyBoardProgress != this._weeklyBoard.Progress);
		}
	}

	// Token: 0x06004E44 RID: 20036 RVA: 0x001922D8 File Offset: 0x001904D8
	private void FillMonthlyBoard()
	{
		if (this._monthlyBoard != null)
		{
			this.FillBoard(this.monthlyIcons.gameObject, this._monthlyBoard, UIStampIcon.eStampType.Monthly, this._monthlyBoard.HasPrizes && UILoginBonus._previousMonthlyBoardProgress != this._monthlyBoard.Progress);
		}
	}

	// Token: 0x06004E45 RID: 20037 RVA: 0x00192330 File Offset: 0x00190530
	private void FillBoard(GameObject boardRoot, SparxFusionLoginRewardBoardData data, UIStampIcon.eStampType stampType, bool waitForReveal)
	{
		data.tiles.Sort((SparxFusionLoginRewardTileData tile1, SparxFusionLoginRewardTileData tile2) => (tile1.y != tile2.y) ? tile1.y.CompareTo(tile2.y) : tile1.x.CompareTo(tile2.x));
		GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/LoginBonus/UI_BonusIcon_Container");
		int num = 0;
		while (num < data.tiles.Count && num < boardRoot.transform.childCount)
		{
			GameObject gameObject2 = boardRoot.transform.GetChild(num).gameObject;
			bool claimed = num < data.Progress || (num == data.Progress && !waitForReveal);
			UIStampIcon component = NGUITools.AddChild(gameObject2, gameObject).GetComponent<UIStampIcon>();
			component.SetData(data.tiles[num], stampType, claimed, data.columns);
			num++;
		}
		Assets.Unload(gameObject);
	}

	// Token: 0x06004E46 RID: 20038 RVA: 0x00192404 File Offset: 0x00190604
	private string GetLocalizedMonthName()
	{
		return GlobalStringData.GetLocalizedString(string.Format("ID_UI_{0}", this.Months[this._rewardsManager.currentMonth].ToUpper()), true);
	}

	// Token: 0x04005277 RID: 21111
	public const int DefaultMonthLength = 28;

	// Token: 0x04005278 RID: 21112
	public GameObject weeklyIcons;

	// Token: 0x04005279 RID: 21113
	public GameObject monthlyIcons;

	// Token: 0x0400527A RID: 21114
	public UILabel weeklyRewardMessage;

	// Token: 0x0400527B RID: 21115
	public UILabel monthlyRewardMessage;

	// Token: 0x0400527C RID: 21116
	public UILabel monthlyBoardTitle;

	// Token: 0x0400527D RID: 21117
	public UILabel extraInfoMessage;

	// Token: 0x0400527E RID: 21118
	public UIWidget weeklyBoardContainer;

	// Token: 0x0400527F RID: 21119
	public UIWidget monthlyBoardContainer;

	// Token: 0x04005280 RID: 21120
	public UIWidget weeklyHeadlineWidget;

	// Token: 0x04005281 RID: 21121
	public UIWidget monthlyHeadlineWidget;

	// Token: 0x04005282 RID: 21122
	public TitleFlashFXUI weeklyHeadlineFlash;

	// Token: 0x04005283 RID: 21123
	public TitleFlashFXUI monthlyHeadlineFlash;

	// Token: 0x04005284 RID: 21124
	[HideInInspector]
	[NonSerialized]
	public bool fromMakeUpStamp;

	// Token: 0x04005285 RID: 21125
	private SparxFusionLoginRewardsManager _rewardsManager;

	// Token: 0x04005286 RID: 21126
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

	// Token: 0x04005287 RID: 21127
	private SparxFusionLoginRewardBoardData _monthlyBoard;

	// Token: 0x04005288 RID: 21128
	private SparxFusionLoginRewardBoardData _weeklyBoard;

	// Token: 0x04005289 RID: 21129
	private static int _previousWeeklyBoardProgress = -1;

	// Token: 0x0400528A RID: 21130
	private static int _previousMonthlyBoardProgress = -1;

	// Token: 0x0400528B RID: 21131
	private float _gameDayEndInSeconds;

	// Token: 0x0400528C RID: 21132
	private float _monthlySheetEndInSeconds;
}
