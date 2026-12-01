using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A2D RID: 2605
public class UIModalSpiritMissionSetResultsWindow : UIModalSuccessWindow
{
	// Token: 0x06004F4F RID: 20303 RVA: 0x00197F2C File Offset: 0x0019612C
	private void Awake()
	{
		this.manager = Hub.Instance.GetManager<FusionMissionsManager>();
		this.summaryPrefab = Assets.Load<GameObject>("UIPrefabs/Crew/UI_CrewRunSummary_Widget");
	}

	// Token: 0x06004F50 RID: 20304 RVA: 0x00197F5C File Offset: 0x0019615C
	protected override void OnDestroy()
	{
		base.OnDestroy();
		OpportunityController.Instance.CheckAndShowOpportunityToasts();
		if (this.model != null && this.model.onComplete != null)
		{
			this.model.onComplete();
		}
		else
		{
			DebugSystem.LogError("Unable to do onComplete callback because origin model reference is null!");
		}
		Assets.Unload(this.summaryPrefab);
	}

	// Token: 0x06004F51 RID: 20305 RVA: 0x00197FC0 File Offset: 0x001961C0
	public override void SetModel(UIModalModel baseModel)
	{
		this.model = (baseModel as UIModalSpiritMissionSetResultsModel);
		this.allMissions = this.model.missions;
		this.total = this.allMissions.Count;
		this.allMissions.Sort((FusionMission x, FusionMission y) => y.TargetRarity.CompareTo(x.TargetRarity));
		this.overlayLabel.SetFormattedText("ID_UI_RUNS_ATTEMPTED", new object[]
		{
			this.total
		});
		base.SetModel(baseModel);
		this.centerOnChild.gameObject.SetActive(true);
	}

	// Token: 0x06004F52 RID: 20306 RVA: 0x00198060 File Offset: 0x00196260
	public override IEnumerator WaitForAnimation()
	{
		yield return base.StartCoroutine(base.InterruptableWaitCoroutine(this.showOverlayAt));
		this.overlay.GetComponent<TweenScale>().PlayForward();
		this.overlay.GetComponent<TweenAlpha>().PlayForward();
		yield return base.StartCoroutine(base.InterruptableWaitCoroutine(this.hideOverlayAt - this.showOverlayAt));
		this.overlay.GetComponent<TweenAlpha>().PlayReverse();
		this.overlay.GetComponent<TweenScale>().PlayReverse();
		yield return base.StartCoroutine(base.InterruptableWaitCoroutine(this.openDoorAt - this.hideOverlayAt));
		Animator anim = base.Scene.environmentHolder.GetComponentInChildren<Animator>();
		if (anim != null)
		{
			anim.Play("Open");
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_VictoryScreen_Doors, true);
		}
		else
		{
			DebugSystem.LogError("There is no scene set up to open doors; probably a missing spirit leader!");
		}
		this.OnContinue();
		yield break;
	}

	// Token: 0x06004F53 RID: 20307 RVA: 0x0019807C File Offset: 0x0019627C
	public void OnContinue()
	{
		this.nextButton.isEnabled = false;
		if (this.count == this.total)
		{
			this.QuitScreen();
			return;
		}
		this.count++;
		string id = (this.model.missionSet != eMissionSet.Normal) ? "ID_UI_CURRENT_BATTLERUNS" : "ID_UI_CURRENT_CREWRUNS";
		this.titleLabel.SetFormattedText(id, new object[]
		{
			this.count,
			this.total
		});
		this.nextLabel.text = ((this.count != this.total) ? "ID_UI_CLAIM_NEXT" : "ID_UI_CONTINUE");
		this.ClaimMission(this.allMissions[this.count - 1]);
	}

	// Token: 0x06004F54 RID: 20308 RVA: 0x00198150 File Offset: 0x00196350
	private void ClaimMission(FusionMission mission)
	{
		this.manager.ClaimRewards(CharacterManager.Instance.CurrentCharacter.Id, mission.Id, delegate(eResponseCode responseCode, List<FusionMission> missions, bool success, List<RedeemerItem> redeemerItems, int xpRewarded, List<SpiritInstance> spiritInstances, List<SpiritStateUpdate> stateSpirits, float successChance)
		{
			if (responseCode.CheckAndShowModal(null))
			{
				SpiritInventoryComponent spiritInventory = global::PlayerManager.LocalPlayerController().SpiritInventory;
				foreach (SpiritStateUpdate spiritStateUpdate in stateSpirits)
				{
					spiritInventory.AddToStateList(spiritStateUpdate.state, spiritStateUpdate.spirit);
				}
				EventManager.instance.Raise(new SpiritMissionEvent(SpiritMissionEvent.eEventType.Claim, mission, success));
				if (this == null)
				{
					return;
				}
				this.RenderNextMission(mission, success, successChance, spiritInstances, redeemerItems);
				this.nextButton.isEnabled = true;
			}
			else if (this != null)
			{
				this.OnContinue();
			}
		});
	}

	// Token: 0x06004F55 RID: 20309 RVA: 0x001981A4 File Offset: 0x001963A4
	private void RenderNextMission(FusionMission mission, bool success, float successChance, List<SpiritInstance> oldSpirits, List<RedeemerItem> rewards)
	{
		if (success)
		{
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_SpiritRun_Success, true);
		}
		else
		{
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_SpiritRun_Fail, true);
		}
		GameObject gameObject = NGUITools.AddChild(this.widgetsTable.gameObject, this.summaryPrefab);
		UISpiritMissionSummary component = gameObject.GetComponent<UISpiritMissionSummary>();
		component.Setup(mission, success, successChance, oldSpirits, rewards);
		this.widgetsTable.Reposition();
		this.centerOnChild.CenterOn(gameObject.transform);
	}

	// Token: 0x040053FE RID: 21502
	public UILabel titleLabel;

	// Token: 0x040053FF RID: 21503
	public UILabel overlayLabel;

	// Token: 0x04005400 RID: 21504
	public GameObject overlay;

	// Token: 0x04005401 RID: 21505
	public UIButton nextButton;

	// Token: 0x04005402 RID: 21506
	public UILabel nextLabel;

	// Token: 0x04005403 RID: 21507
	public UITable widgetsTable;

	// Token: 0x04005404 RID: 21508
	public float showOverlayAt = 0.5f;

	// Token: 0x04005405 RID: 21509
	public float hideOverlayAt = 1.5f;

	// Token: 0x04005406 RID: 21510
	public float openDoorAt = 2f;

	// Token: 0x04005407 RID: 21511
	private int total;

	// Token: 0x04005408 RID: 21512
	private int count;

	// Token: 0x04005409 RID: 21513
	private List<FusionMission> allMissions;

	// Token: 0x0400540A RID: 21514
	private FusionMissionsManager manager;

	// Token: 0x0400540B RID: 21515
	private GameObject summaryPrefab;

	// Token: 0x0400540C RID: 21516
	private UIModalSpiritMissionSetResultsModel model;
}
