using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000783 RID: 1923
public class RateUsUIController : UIModalWindow
{
	// Token: 0x0600384D RID: 14413 RVA: 0x0013E474 File Offset: 0x0013C674
	public void Awake()
	{
		this._currentState = RateUsUIController.eRateUsState.whatYouThink;
		this.DoYouLikeItScreen.SetActive(true);
		this.RateUsScreen.SetActive(false);
		this.DontLikeScreen.SetActive(false);
	}

	// Token: 0x0600384E RID: 14414 RVA: 0x0013E4A4 File Offset: 0x0013C6A4
	public override IEnumerator OnClosed()
	{
		this.FinishRateMyApp();
		yield return base.StartCoroutine(base.OnClosed());
		yield break;
	}

	// Token: 0x0600384F RID: 14415 RVA: 0x0013E4C0 File Offset: 0x0013C6C0
	public override void OnConfirm()
	{
		switch (this._currentState)
		{
		case RateUsUIController.eRateUsState.whatYouThink:
			this.StateTransfer(RateUsUIController.eRateUsState.pleaseRate);
			Hub.Instance.RateMyAppManager.SubmitHappy(delegate(string err)
			{
			});
			break;
		case RateUsUIController.eRateUsState.dont:
			Hub.Instance.RateMyAppManager.SubmitUnHappy(false, delegate(string err, List<RedeemerItem> rewards)
			{
				Hub.Instance.URLManager.HandleUrl(Hub.Instance.RateMyAppManager.Trigger.SuggestUrl);
				base.Close();
			});
			break;
		case RateUsUIController.eRateUsState.pleaseRate:
			Hub.Instance.RateMyAppManager.RateComplete(delegate(string err, List<RedeemerItem> rewards)
			{
				Hub.Instance.URLManager.HandleUrl(Hub.Instance.RateMyAppManager.Trigger.RateUrl);
				base.Close();
			});
			break;
		}
	}

	// Token: 0x06003850 RID: 14416 RVA: 0x0013E564 File Offset: 0x0013C764
	public override void OnRefuse()
	{
		switch (this._currentState)
		{
		case RateUsUIController.eRateUsState.whatYouThink:
			this.StateTransfer(RateUsUIController.eRateUsState.dont);
			break;
		case RateUsUIController.eRateUsState.dont:
			base.Close();
			break;
		case RateUsUIController.eRateUsState.pleaseRate:
			Hub.Instance.RateMyAppManager.RateLater(delegate(string err)
			{
				base.Close();
			});
			break;
		}
	}

	// Token: 0x06003851 RID: 14417 RVA: 0x0013E5C8 File Offset: 0x0013C7C8
	public override void OnCancel()
	{
		RateUsUIController.eRateUsState currentState = this._currentState;
		if (currentState == RateUsUIController.eRateUsState.dont)
		{
			this.StateTransfer(RateUsUIController.eRateUsState.whatYouThink);
		}
	}

	// Token: 0x06003852 RID: 14418 RVA: 0x0013E5F4 File Offset: 0x0013C7F4
	private void StateTransfer(RateUsUIController.eRateUsState state)
	{
		this._currentState = state;
		this.DoYouLikeItScreen.SetActive(state == RateUsUIController.eRateUsState.whatYouThink);
		this.DontLikeScreen.SetActive(state == RateUsUIController.eRateUsState.dont);
		this.RateUsScreen.SetActive(state == RateUsUIController.eRateUsState.pleaseRate);
	}

	// Token: 0x06003853 RID: 14419 RVA: 0x0013E638 File Offset: 0x0013C838
	private void FinishRateMyApp()
	{
		if (Hub.Instance != null && Hub.Instance.RateMyAppManager != null)
		{
			Hub.Instance.RateMyAppManager.ResetTrigger();
		}
	}

	// Token: 0x06003854 RID: 14420 RVA: 0x0013E674 File Offset: 0x0013C874
	public static void DisplayRateUsUI()
	{
		if (Hub.Instance.RateMyAppManager.Trigger.IsValid)
		{
			new UIModalModel
			{
				hasTextTitleBeenPreLocalized = false,
				hasTextBodyBeenPreLocalized = false,
				visualStyle = eModalVisualStyle.RateUs
			}.CreateAndShow();
		}
	}

	// Token: 0x04004152 RID: 16722
	public GameObject DoYouLikeItScreen;

	// Token: 0x04004153 RID: 16723
	public GameObject RateUsScreen;

	// Token: 0x04004154 RID: 16724
	public GameObject DontLikeScreen;

	// Token: 0x04004155 RID: 16725
	private RateUsUIController.eRateUsState _currentState;

	// Token: 0x02000784 RID: 1924
	private enum eRateUsState
	{
		// Token: 0x04004158 RID: 16728
		whatYouThink,
		// Token: 0x04004159 RID: 16729
		dont,
		// Token: 0x0400415A RID: 16730
		pleaseRate
	}
}
