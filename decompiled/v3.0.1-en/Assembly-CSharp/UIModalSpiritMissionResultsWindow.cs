using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A2C RID: 2604
public class UIModalSpiritMissionResultsWindow : UIModalSuccessWindow
{
	// Token: 0x06004F44 RID: 20292 RVA: 0x00197AE0 File Offset: 0x00195CE0
	public override void SetModel(UIModalModel baseModel)
	{
		int num = this.widgets.Length;
		UIModalSpiritMissionResultsModel uimodalSpiritMissionResultsModel = baseModel as UIModalSpiritMissionResultsModel;
		Array.Resize<UISuccessDialogueWidget>(ref this.widgets, this.widgets.Length + uimodalSpiritMissionResultsModel.spiritsImproved.Count);
		for (int i = 0; i < uimodalSpiritMissionResultsModel.spiritsImproved.Count; i++)
		{
			UISuccessDialogueSpiritXPWidget component = NGUITools.AddChild(this.centerOnChild.gameObject, this.spiritXPPrefab.Value as GameObject).GetComponent<UISuccessDialogueSpiritXPWidget>();
			component.index = i;
			component.gameObject.name = num + component.index + component.gameObject.name;
			this.widgets[num + i] = component;
		}
		this._wasSuccess = uimodalSpiritMissionResultsModel.wasSuccess;
		this.resultsTitle = ((!this._wasSuccess) ? this.failureTitle : this.successTitle);
		this.results = ((!this._wasSuccess) ? this.failureResults : this.successResults);
		this.results.SetActive(true);
		this.titleLabel.LiteralText = uimodalSpiritMissionResultsModel.missionName;
		string str = "[" + GameUtils.ColorToHex(SpiritMissionHelper.ChanceToColor(uimodalSpiritMissionResultsModel.successChance)) + "]";
		string arg = str + (uimodalSpiritMissionResultsModel.successChance * 100f).ToString();
		this.subtitleLabel.LiteralText = string.Format(GlobalStringData.GetLocalizedString("ID_MISSION_OVERLAY_SUCCESSCHANCE", true), arg);
		DebugSystem.Log("Client calculated: " + uimodalSpiritMissionResultsModel.successChance * 100f, LogType.Log);
		base.SetModel(baseModel);
		base.Scene.SetLocator(this.spiritLeaderLocator);
		if (this.displaySpiritLeader)
		{
			this.SetupSpiritLeader(this.GetSpiritLeader(uimodalSpiritMissionResultsModel.spiritsImproved));
			this.redeemerWidget.RevealStartEvent += this.HideCharacterScene;
			this.redeemerWidget.RevealEndEvent += this.ShowCharacterScene;
		}
	}

	// Token: 0x06004F45 RID: 20293 RVA: 0x00197CEC File Offset: 0x00195EEC
	public override IEnumerator WaitForAnimation()
	{
		yield return base.StartCoroutine(base.InterruptableWaitCoroutine(this.showOverlayAt));
		if (this.overlay != null)
		{
			this.overlay.GetComponent<TweenScale>().PlayForward();
			this.overlay.GetComponent<TweenAlpha>().PlayForward();
		}
		yield return base.StartCoroutine(base.InterruptableWaitCoroutine(this.hideOverlayAt - this.showOverlayAt));
		if (this.overlay != null)
		{
			this.overlay.GetComponent<TweenAlpha>().PlayReverse();
			this.overlay.GetComponent<TweenScale>().PlayReverse();
		}
		yield return base.StartCoroutine(base.InterruptableWaitCoroutine(this.openDoorAt - this.hideOverlayAt));
		Animator anim = (!(base.Scene == null) && !(base.Scene.environmentHolder == null)) ? base.Scene.environmentHolder.GetComponentInChildren<Animator>() : null;
		if (anim != null)
		{
			anim.Play("Open");
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_VictoryScreen_Doors, true);
		}
		else
		{
			DebugSystem.LogError("There is no scene set up to open doors; probably a missing spirit leader!");
		}
		yield return base.StartCoroutine(base.InterruptableWaitCoroutine(this.showResultsOverlayAt - this.openDoorAt));
		if (this._wasSuccess)
		{
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_SpiritRun_Success, true);
		}
		else
		{
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_SpiritRun_Fail, true);
		}
		if (this.results != null)
		{
			this.results.GetComponent<TweenScale>().PlayForward();
			this.results.GetComponent<TweenAlpha>().PlayForward();
		}
		yield return base.StartCoroutine(base.InterruptableWaitCoroutine(this.hideResultsOverlayAt - this.showResultsOverlayAt));
		if (this.results != null)
		{
			this.results.GetComponent<TweenAlpha>().PlayReverse();
			this.results.GetComponent<TweenScale>().PlayReverse();
		}
		yield return base.StartCoroutine(base.InterruptableWaitCoroutine(this.showTitleAt - this.hideResultsOverlayAt));
		if (this.resultsTitle != null)
		{
			this.resultsTitle.SetActive(true);
		}
		this.BeginAnimation();
		yield break;
	}

	// Token: 0x06004F46 RID: 20294 RVA: 0x00197D08 File Offset: 0x00195F08
	public override bool TakeBackButtonAction()
	{
		base.answerClose();
		return true;
	}

	// Token: 0x06004F47 RID: 20295 RVA: 0x00197D14 File Offset: 0x00195F14
	protected override void BeginAnimation()
	{
		base.BeginAnimation();
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_VictoryScreen_Doors, false);
		this.continueButton.SetActive(true);
		this.continueButton.GetComponent<UIButton>().enabled = false;
	}

	// Token: 0x06004F48 RID: 20296 RVA: 0x00197D50 File Offset: 0x00195F50
	protected override void OnDestroy()
	{
		base.OnDestroy();
		OpportunityController.Instance.CheckAndShowOpportunityToasts();
	}

	// Token: 0x06004F49 RID: 20297 RVA: 0x00197D64 File Offset: 0x00195F64
	protected override void QuitScreen()
	{
		base.QuitScreen();
		this.redeemerWidget.RevealStartEvent -= this.HideCharacterScene;
		this.redeemerWidget.RevealEndEvent -= this.ShowCharacterScene;
	}

	// Token: 0x06004F4A RID: 20298 RVA: 0x00197DA8 File Offset: 0x00195FA8
	private void ShowCharacterScene()
	{
		if (base.Scene != null)
		{
			base.Scene.Show();
		}
		else
		{
			DebugSystem.LogError("Could not show character scene because it is null!");
		}
	}

	// Token: 0x06004F4B RID: 20299 RVA: 0x00197DE0 File Offset: 0x00195FE0
	private void HideCharacterScene()
	{
		if (base.Scene != null)
		{
			base.Scene.Hide();
		}
		else
		{
			DebugSystem.LogError("Could not hide character scene because it is null!");
		}
	}

	// Token: 0x06004F4C RID: 20300 RVA: 0x00197E18 File Offset: 0x00196018
	private void SetupSpiritLeader(SpiritInstance leaderSpirit)
	{
		if (leaderSpirit == null || base.Scene == null)
		{
			DebugSystem.LogError("Could not find a spirit leader or Scene to render it!");
			return;
		}
		base.Scene.InitializeFullSpiritPortrait(leaderSpirit.Model, false);
	}

	// Token: 0x06004F4D RID: 20301 RVA: 0x00197E5C File Offset: 0x0019605C
	private SpiritInstance GetSpiritLeader(List<SpiritInstance> spirits)
	{
		SpiritInstance spiritInstance = null;
		foreach (SpiritInstance spiritInstance2 in spirits)
		{
			SpiritInstance spiritByUID = CharacterManager.Instance.CurrentCharacter.SpiritsRecord.GetSpiritByUID(spiritInstance2.UID);
			if (spiritByUID != null && !spiritByUID.Missing && (spiritInstance == null || spiritByUID.Level > spiritInstance.Level))
			{
				spiritInstance = spiritInstance2;
			}
		}
		return spiritInstance;
	}

	// Token: 0x040053EA RID: 21482
	public UILabel subtitleLabel;

	// Token: 0x040053EB RID: 21483
	public UILabel titleLabel;

	// Token: 0x040053EC RID: 21484
	public GameObject overlay;

	// Token: 0x040053ED RID: 21485
	public GameObject successResults;

	// Token: 0x040053EE RID: 21486
	public GameObject successTitle;

	// Token: 0x040053EF RID: 21487
	public GameObject failureResults;

	// Token: 0x040053F0 RID: 21488
	public GameObject failureTitle;

	// Token: 0x040053F1 RID: 21489
	public bool displaySpiritLeader;

	// Token: 0x040053F2 RID: 21490
	public UIWidget spiritLeaderLocator;

	// Token: 0x040053F3 RID: 21491
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference spiritXPPrefab;

	// Token: 0x040053F4 RID: 21492
	public UISuccessDialogueRedeemerWidget redeemerWidget;

	// Token: 0x040053F5 RID: 21493
	public float showOverlayAt = 0.6f;

	// Token: 0x040053F6 RID: 21494
	public float hideOverlayAt = 2.5f;

	// Token: 0x040053F7 RID: 21495
	public float openDoorAt = 3.4f;

	// Token: 0x040053F8 RID: 21496
	public float showResultsOverlayAt = 4f;

	// Token: 0x040053F9 RID: 21497
	public float hideResultsOverlayAt = 5.5f;

	// Token: 0x040053FA RID: 21498
	public float showTitleAt = 6f;

	// Token: 0x040053FB RID: 21499
	private GameObject results;

	// Token: 0x040053FC RID: 21500
	private GameObject resultsTitle;

	// Token: 0x040053FD RID: 21501
	private bool _wasSuccess;
}
