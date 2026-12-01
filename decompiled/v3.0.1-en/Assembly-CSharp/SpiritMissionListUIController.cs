using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A68 RID: 2664
public class SpiritMissionListUIController : SpiritMissionUIController
{
	// Token: 0x17000D12 RID: 3346
	// (get) Token: 0x060051B2 RID: 20914 RVA: 0x001A3EF0 File Offset: 0x001A20F0
	private int TutorialPage
	{
		get
		{
			if (this._showActive)
			{
				return 3;
			}
			switch (this._currentQueue)
			{
			case eMissionQueue.Normal:
				return 5;
			case eMissionQueue.Battle:
				return 2;
			case eMissionQueue.Opportunity:
				return 4;
			case eMissionQueue.BattleOpportunity:
				return 1;
			default:
				DebugSystem.LogError("Returning page 0 for TutorialPage, this is bad!");
				return 0;
			}
		}
	}

	// Token: 0x17000D13 RID: 3347
	// (get) Token: 0x060051B3 RID: 20915 RVA: 0x001A3F44 File Offset: 0x001A2144
	private TimeSpan OpportunityRefreshesAt
	{
		get
		{
			int opportunityRunRefreshedAt = Hub.Instance.GetManager<FusionMissionsManager>().OpportunityRunRefreshedAt;
			int opportunityQueueRefreshDuration = Hub.Instance.GetManager<FusionGlobalSettingsManager>().Settings.OpportunityQueueRefreshDuration;
			return new TimeSpan(opportunityQueueRefreshDuration, 0, opportunityRunRefreshedAt);
		}
	}

	// Token: 0x17000D14 RID: 3348
	// (get) Token: 0x060051B4 RID: 20916 RVA: 0x001A3F80 File Offset: 0x001A2180
	private bool BattleRunsUnlocked
	{
		get
		{
			return GlobalUIData.Instance.sectorBattlesAvailable.EvaluateCondition();
		}
	}

	// Token: 0x17000D15 RID: 3349
	// (get) Token: 0x060051B5 RID: 20917 RVA: 0x001A3F94 File Offset: 0x001A2194
	// (set) Token: 0x060051B6 RID: 20918 RVA: 0x001A3F9C File Offset: 0x001A219C
	public eMissionSet CurrentSet
	{
		get
		{
			return this._currentSet;
		}
		set
		{
			this._currentSet = value;
			if (this._showActive)
			{
				this.ShowActiveMissions();
			}
			else if (this._currentQueue == eMissionQueue.Normal || this._currentQueue == eMissionQueue.Battle)
			{
				this.CurrentQueue = this._currentSet.GetNormalQueue();
			}
			else if (this._currentQueue == eMissionQueue.Opportunity || this._currentQueue == eMissionQueue.BattleOpportunity)
			{
				this.CurrentQueue = this._currentSet.GetOpportunityQueue();
			}
		}
	}

	// Token: 0x17000D16 RID: 3350
	// (get) Token: 0x060051B7 RID: 20919 RVA: 0x001A4020 File Offset: 0x001A2220
	// (set) Token: 0x060051B8 RID: 20920 RVA: 0x001A4028 File Offset: 0x001A2228
	public eMissionQueue CurrentQueue
	{
		get
		{
			return this._currentQueue;
		}
		set
		{
			this._showActive = false;
			this._currentQueue = value;
			this._currentSet = this._currentQueue.GetMissionSet();
			if (this._allMissions != null)
			{
				this.SetMissions(this._allMissions, true);
			}
		}
	}

	// Token: 0x060051B9 RID: 20921 RVA: 0x001A4064 File Offset: 0x001A2264
	public void SavePreviousAction()
	{
		eMissionQueue queue = this._currentQueue;
		eMissionSet set = this._currentSet;
		bool showActive = this._showActive;
		System.Action action = delegate()
		{
			if (showActive)
			{
				this._currentSet = set;
				this.ShowActiveMissions();
			}
			else
			{
				this.CurrentQueue = queue;
			}
		};
		base.PushStackAction(action);
	}

	// Token: 0x060051BA RID: 20922 RVA: 0x001A40B8 File Offset: 0x001A22B8
	public void ShowActiveMissions()
	{
		this._showActive = true;
		this.RenderMissions(this._manager.GetActiveBySet(this._currentSet), true);
	}

	// Token: 0x060051BB RID: 20923 RVA: 0x001A40DC File Offset: 0x001A22DC
	public override void Awake()
	{
		if (!UIInfluenceMenu.isActive)
		{
			this.influenceButtonIcon.spriteName = "SWK_Icon_ArrowBack";
		}
		this.rerollButton.isEnabled = false;
		this.claimAllButton.isEnabled = false;
		base.Awake();
	}

	// Token: 0x060051BC RID: 20924 RVA: 0x001A4124 File Offset: 0x001A2324
	public override IEnumerator OnOpened()
	{
		yield return base.StartCoroutine(base.OnOpened());
		this._manager.FetchQueue(this._characterId, delegate(eResponseCode response, List<FusionMission> missions)
		{
			if (this != null && response.CheckAndShowModal(null))
			{
				this.UpdateMissionList(missions, true, false);
				this.OnInitialMissionsLoaded();
			}
		});
		yield break;
	}

	// Token: 0x060051BD RID: 20925 RVA: 0x001A4140 File Offset: 0x001A2340
	public void PlayMissionStartAnimation()
	{
		this.startRunTweens.ForEach(delegate(UITweener tween)
		{
			tween.Play(true);
		});
	}

	// Token: 0x060051BE RID: 20926 RVA: 0x001A4178 File Offset: 0x001A2378
	public void OnInitialMissionsLoaded()
	{
		if (this._launchParameter != null)
		{
			if (this._launchParameter.Contains("RunStarted"))
			{
				this._launchParameter = this._launchParameter.Replace("RunStarted", string.Empty);
				this.PlayMissionStartAnimation();
			}
			this.CurrentQueue = (eMissionQueue)((int)Enum.Parse(typeof(eMissionQueue), this._launchParameter));
		}
		else
		{
			this.CurrentQueue = eMissionQueue.Normal;
		}
	}

	// Token: 0x060051BF RID: 20927 RVA: 0x001A41F4 File Offset: 0x001A23F4
	public void OnRerollClicked()
	{
		this.ShowRerollModal(this._currentQueue);
	}

	// Token: 0x060051C0 RID: 20928 RVA: 0x001A4204 File Offset: 0x001A2404
	public void UpdateMissionList(List<FusionMission> missions, bool doResetScroll = true, bool updateUI = true)
	{
		this._allMissions = missions;
		this._allMissions.Sort(delegate(FusionMission a, FusionMission b)
		{
			if (a.Status != b.Status)
			{
				int[] array = new int[5];
				array[0] = -1;
				array[1] = 1;
				array[2] = 2;
				int[] array2 = array;
				return array2[(int)b.Status].CompareTo(array2[(int)a.Status]);
			}
			if (a.Status == eMissionStatus.Added)
			{
				if (a.Tier != b.Tier)
				{
					return a.Tier.CompareTo(b.Tier);
				}
				if (a.TargetLevel == b.TargetLevel)
				{
					return a.TargetRarity.CompareTo(b.TargetRarity);
				}
				return a.TargetLevel.CompareTo(b.TargetLevel);
			}
			else
			{
				if (a.Status == eMissionStatus.Started)
				{
					return a.CompletedAt.CompareTo(b.CompletedAt);
				}
				return 0;
			}
		});
		if (updateUI)
		{
			this.SetMissions(this._allMissions, doResetScroll);
		}
	}

	// Token: 0x060051C1 RID: 20929 RVA: 0x001A4254 File Offset: 0x001A2454
	public void RefreshMissions()
	{
		if (this._isRefreshing)
		{
			return;
		}
		this._isRefreshing = true;
		this._manager.FetchQueue(this._characterId, delegate(eResponseCode response, List<FusionMission> missions)
		{
			if (this == null)
			{
				return;
			}
			if (response == eResponseCode.Success)
			{
				this.UpdateMissionList(missions, true, true);
			}
			this._isRefreshing = false;
		});
	}

	// Token: 0x060051C2 RID: 20930 RVA: 0x001A4294 File Offset: 0x001A2494
	public void SetCurrentSelection()
	{
		if (UIPopupList.current != null)
		{
			string value = UIPopupList.current.value;
			switch (value)
			{
			case "ID_UI_SPIRITMISSIONS_ALLMISSIONS":
				this.Filter(null);
				break;
			case "ID_UI_SPIRITMISSIONS_ACTIVE":
				this.Filter(new eMissionStatus?(eMissionStatus.Started));
				break;
			case "ID_UI_SPIRITMISSIONS_COMPLETED":
				this.Filter(new eMissionStatus?(eMissionStatus.Finished));
				break;
			case "ID_UI_SPIRITMISSIONS_NOTSTARTED":
				this.Filter(new eMissionStatus?(eMissionStatus.Added));
				break;
			}
		}
	}

	// Token: 0x060051C3 RID: 20931 RVA: 0x001A4380 File Offset: 0x001A2580
	public void Filter(eMissionStatus? status = null)
	{
		if (this._allMissions == null)
		{
			return;
		}
		if (status == null)
		{
			this.SetMissions(this._allMissions, true);
			return;
		}
		List<FusionMission> list = new List<FusionMission>();
		foreach (FusionMission fusionMission in this._allMissions)
		{
			if (fusionMission.Status == status.Value)
			{
				list.Add(fusionMission);
			}
		}
		this.SetMissions(list, true);
	}

	// Token: 0x060051C4 RID: 20932 RVA: 0x001A4430 File Offset: 0x001A2630
	private void SectorBattleCheck(System.Action callback)
	{
		FusionSectorBattleInstance ongoingBattle = SectorMapHelper.GetOngoingBattle();
		bool flag = ongoingBattle != null && ongoingBattle.Status == eFusionSectorBattleInstanceStatus.Live;
		if (ongoingBattle != null && ongoingBattle.Status == eFusionSectorBattleInstanceStatus.Resolution)
		{
			int num = ongoingBattle.EndsAt + Hub.Instance.GetManager<FusionGlobalSettingsManager>().Settings.SectorBattleLiveGracePeriod;
			if (EB.Time.Now < num)
			{
				flag = true;
			}
		}
		if (this._currentSet == eMissionSet.Battle && !flag)
		{
			UIModalModel.ShowDialog("ID_UI_CLAIMING_WHEN_NOSECTORBATTLE_TITLE", "ID_UI_CLAIMING_WHEN_NOSECTORBATTLE_BODY", delegate
			{
				if (this == null)
				{
					return;
				}
				callback();
			}, false, true, true);
		}
		else
		{
			callback();
		}
	}

	// Token: 0x060051C5 RID: 20933 RVA: 0x001A44E8 File Offset: 0x001A26E8
	public void ClaimAllMissions()
	{
		if (!GlobalUIData.Instance.claimAllAvailable.EvaluateCondition())
		{
			DebugSystem.LogError("Attempting to claim all missions when not unlocked!");
			return;
		}
		this.SectorBattleCheck(new System.Action(this.DisplayClaimAll));
	}

	// Token: 0x060051C6 RID: 20934 RVA: 0x001A451C File Offset: 0x001A271C
	private void DisplayClaimAll()
	{
		List<FusionMission> claimableBySet = this._manager.GetClaimableBySet(this._currentSet);
		if (this._isClaiming || claimableBySet == null || claimableBySet.Count == 0)
		{
			return;
		}
		this._isClaiming = true;
		this.ToggleButtons(false);
		new UIModalSpiritMissionSetResultsModel
		{
			visualStyle = eModalVisualStyle.SpiritMissionSetResults,
			missions = claimableBySet,
			onComplete = new System.Action(this.OnClaimedAll),
			missionSet = this._currentSet
		}.CreateAndShow();
	}

	// Token: 0x060051C7 RID: 20935 RVA: 0x001A45A0 File Offset: 0x001A27A0
	public void OnClaimedAll()
	{
		if (this == null)
		{
			return;
		}
		this._isClaiming = false;
		this.ToggleButtons(true);
		this.RefreshMissions();
	}

	// Token: 0x060051C8 RID: 20936 RVA: 0x001A45C4 File Offset: 0x001A27C4
	public void Claim(FusionMission mission)
	{
		if (this._isClaiming)
		{
			return;
		}
		this._isClaiming = true;
		this.SectorBattleCheck(delegate
		{
			this.ClaimMission(mission);
		});
	}

	// Token: 0x060051C9 RID: 20937 RVA: 0x001A460C File Offset: 0x001A280C
	private void ClaimMission(FusionMission mission)
	{
		this.ToggleButtons(false);
		this._manager.ClaimRewards(this._characterId, mission.Id, delegate(eResponseCode response, List<FusionMission> missions, bool wasSuccess, List<RedeemerItem> rewards, int xpRewarded, List<SpiritInstance> oldMissionSpirits, List<SpiritStateUpdate> stateSpirits, float successChance)
		{
			if (this != null && response.CheckAndShowModal(null))
			{
				this.UpdateMissionList(missions, true, true);
				this.UpdateStateList(stateSpirits);
				this.ShowResultsModal(wasSuccess, rewards, oldMissionSpirits, mission);
				EventManager.instance.Raise(new SpiritMissionEvent(SpiritMissionEvent.eEventType.Claim, mission, wasSuccess));
				DebugSystem.Log("Server Success Chance: " + successChance, "Spirit Missions", LogType.Log);
			}
			this._isClaiming = false;
		});
	}

	// Token: 0x060051CA RID: 20938 RVA: 0x001A465C File Offset: 0x001A285C
	public void ShowMissionDetails(FusionMission mission)
	{
		bool flag = mission.Status == eMissionStatus.Added && mission.ExpiredAt <= EB.Time.Now;
		if (flag)
		{
			DebugSystem.LogError("Unable to show mission details for an expired mission!");
			return;
		}
		SpiritMissionUIController.GoToMissionDetails(mission);
		base.Close();
	}

	// Token: 0x060051CB RID: 20939 RVA: 0x001A46A8 File Offset: 0x001A28A8
	protected override void OnDestroy()
	{
		base.OnDestroy();
		this.ToggleTick(false);
	}

	// Token: 0x060051CC RID: 20940 RVA: 0x001A46B8 File Offset: 0x001A28B8
	protected void SetMissions(List<FusionMission> missions, bool doResetScroll = true)
	{
		if (this._currentSet == eMissionSet.Battle && !this.BattleRunsUnlocked)
		{
			this.RenderMissions(new List<FusionMission>(), true);
			return;
		}
		if (!this._showActive)
		{
			List<FusionMission> list = new List<FusionMission>();
			foreach (FusionMission fusionMission in missions)
			{
				if (fusionMission.Queue == this._currentQueue && !fusionMission.IsActive)
				{
					list.Add(fusionMission);
					if (list.Count >= this._currentQueue.GetQueueMax())
					{
						break;
					}
				}
			}
			if (this._currentQueue == eMissionQueue.BattleOpportunity)
			{
				list.Sort((FusionMission x, FusionMission y) => x.SubQueue.CompareTo(y.SubQueue));
			}
			this.RenderMissions(list, true);
		}
		else
		{
			this.RenderMissions(this._manager.GetActiveBySet(this._currentSet), true);
		}
	}

	// Token: 0x060051CD RID: 20941 RVA: 0x001A47DC File Offset: 0x001A29DC
	protected void RenderMissions(List<FusionMission> missions, bool doResetScroll = true)
	{
		this._currentMissions = missions;
		if (this._missionUIs != null)
		{
			foreach (GameObject gameObject in this._missionUIs)
			{
				if (gameObject != null)
				{
					UnityEngine.Object.Destroy(gameObject);
				}
			}
		}
		this._missionUIs = new List<GameObject>();
		foreach (FusionMission mission in this._currentMissions)
		{
			SpiritMissionListedUIComponent component = NGUITools.AddChild(this.missionGrid.gameObject, this.missionPrefab.Value as GameObject).GetComponent<SpiritMissionListedUIComponent>();
			component.missionList = this;
			component.SetMission(mission);
			component.scrollDrag.enabled = (this._currentMissions.Count > 4);
			this._missionUIs.Add(component.gameObject);
		}
		if (!this._showActive && this._currentQueue == eMissionQueue.Opportunity && this._missionUIs.Count < 4)
		{
			while (this._missionUIs.Count < 4)
			{
				GameObject item = NGUITools.AddChild(this.missionGrid.gameObject, this.emptyMissionPrefab.Value as GameObject);
				this._missionUIs.Add(item);
			}
		}
		this.missionGrid.Reposition();
		this.missionGrid.repositionNow = true;
		if (doResetScroll && this.scrollView != null)
		{
			UIGrid uigrid = this.missionGrid;
			uigrid.onReposition = (UIGrid.OnReposition)Delegate.Combine(uigrid.onReposition, new UIGrid.OnReposition(delegate()
			{
				this.scrollView.ResetPosition();
			}));
		}
		this.UpdateState();
		if (missions != null && missions.Count > 0)
		{
			EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.CrewRunListRefreshed));
		}
	}

	// Token: 0x060051CE RID: 20942 RVA: 0x001A4A08 File Offset: 0x001A2C08
	protected void ShowResultsModal(bool wasSuccess, List<RedeemerItem> rewards, List<SpiritInstance> spirits, FusionMission originalMission)
	{
		UIModalSpiritMissionResultsModel uimodalSpiritMissionResultsModel = new UIModalSpiritMissionResultsModel();
		uimodalSpiritMissionResultsModel.visualStyle = eModalVisualStyle.SpiritMissionResults;
		uimodalSpiritMissionResultsModel.wasSuccess = wasSuccess;
		uimodalSpiritMissionResultsModel.textTitle = ((!wasSuccess) ? "ID_UI_SPIRITMISSIONS_FAILED" : "ID_UI_SPIRITMISSIONS_SUCCESS");
		uimodalSpiritMissionResultsModel.rewards = rewards;
		uimodalSpiritMissionResultsModel.spiritsImproved = spirits;
		uimodalSpiritMissionResultsModel.successChance = SpiritMissionHelper.CalculateSuccessChance(originalMission, spirits);
		uimodalSpiritMissionResultsModel.missionName = originalMission.DisplayName;
		for (int i = 0; i < rewards.Count; i++)
		{
			if (rewards[i].GetPrizeType() == PrizeData.PrizeType.CharacterFactionRep)
			{
				uimodalSpiritMissionResultsModel.FactionRepRedeemer = rewards[i];
				rewards.RemoveAt(i);
				break;
			}
		}
		SectorMapHelper.CheckForReadinessOrVPs(rewards);
		uimodalSpiritMissionResultsModel.CreateAndShow();
	}

	// Token: 0x060051CF RID: 20943 RVA: 0x001A4AC0 File Offset: 0x001A2CC0
	protected void ShowRerollModal(eMissionQueue queue = eMissionQueue.None)
	{
		this.rerollButton.isEnabled = false;
		UIModalModel model = new UIModalModel();
		model.visualStyle = eModalVisualStyle.GeneralConfirmation;
		model.PreLocalizedTextBody = Localizer.Format("ID_UI_SPIRITMISSIONS_REROLLCONFIRM", new object[]
		{
			this._rerollCost
		});
		model.textTitle = "ID_UI_SPIRITMISSIONS_REROLLMISSIONS";
		model.buttons[eModalButtons.Accept].text = "ID_UI_OK";
		model.closeWindowOnAnswer = false;
		UIModalWindow window = model.CreateAndShow();
		model.action = delegate(eModalButtons button)
		{
			if (button == eModalButtons.Accept)
			{
				if (ProfileManager.Instance.HardCurrency < this._rerollCost)
				{
					StoreUIController.ShowGoToStoreConfirmation(this._rerollCost, "ID_UI_NeedMoreCurrency_RerollCrewRuns", null);
					window.Reset();
				}
				else
				{
					this._manager.Reroll(this._characterId, queue, delegate(eResponseCode response, List<FusionMission> missions)
					{
						if (this != null && response.CheckAndShowModal(null))
						{
							this.UpdateMissionList(missions, true, true);
						}
						else
						{
							this.rerollButton.isEnabled = true;
						}
						model.CloseModalWindow();
					});
				}
			}
			else
			{
				model.CloseModalWindow();
				this.rerollButton.isEnabled = true;
			}
		};
	}

	// Token: 0x060051D0 RID: 20944 RVA: 0x001A4B8C File Offset: 0x001A2D8C
	protected void UpdateStateList(List<SpiritStateUpdate> stateSpirits)
	{
		if (global::PlayerManager.LocalPlayerController() == null)
		{
			DebugSystem.LogError("LocalPlayerController is null!");
			return;
		}
		if (global::PlayerManager.LocalPlayerController().SpiritInventory == null)
		{
			DebugSystem.LogError("SpiritInventory is null!");
			return;
		}
		SpiritInventoryComponent spiritInventory = global::PlayerManager.LocalPlayerController().SpiritInventory;
		foreach (SpiritStateUpdate spiritStateUpdate in stateSpirits)
		{
			spiritInventory.AddToStateList(spiritStateUpdate.state, spiritStateUpdate.spirit);
		}
	}

	// Token: 0x060051D1 RID: 20945 RVA: 0x001A4C40 File Offset: 0x001A2E40
	private void UpdateState()
	{
		this.tutorial.SetPage(this.TutorialPage);
		bool isEnabled = false;
		foreach (FusionMission fusionMission in this._currentMissions)
		{
			if (fusionMission.Status == eMissionStatus.Added)
			{
				isEnabled = true;
				break;
			}
		}
		this._rerollCost = this._manager.RerollCost;
		this.rerollCost.LiteralText = this._rerollCost.ToString();
		this.rerollButton.isEnabled = isEnabled;
		if (!this.BattleRunsUnlocked && this._currentSet == eMissionSet.Battle)
		{
			this.emptyLabel.SetFormattedText("ID_UI_BATTLERUNLOCKED_INFO", new object[]
			{
				GlobalUIData.Instance.sectorBattlesAvailable.comparison.value
			});
		}
		else if ((!this._showActive && this._currentQueue == eMissionQueue.Opportunity) || this._currentMissions.Count > 0)
		{
			this.emptyLabel.text = string.Empty;
		}
		else if (this._showActive)
		{
			this.emptyLabel.text = ((this._currentSet != eMissionSet.Normal) ? "ID_UI_BATTLERUNEMPTY_ACTIVE" : "ID_UI_CREWRUNEMPTY_ACTIVE");
		}
		else
		{
			this.emptyLabel.text = "ID_UI_CREWRUNEMPTY_" + this._currentQueue.ToString().ToUpper();
		}
		if (!this._showActive && this._currentQueue == eMissionQueue.Opportunity)
		{
			this.RenderRefreshesAt();
		}
		else if (this._currentMissions.Count == 0)
		{
			this.infoRunsLabel.text = string.Empty;
		}
		else if (this._showActive)
		{
			this.infoRunsLabel.text = ((this._currentSet != eMissionSet.Normal) ? "ID_UI_BATTLERUNINFO_ACTIVE" : "ID_UI_CREWRUNINFO_ACTIVE");
		}
		else
		{
			this.infoRunsLabel.text = "ID_UI_CREWRUNINFO_" + this._currentQueue.ToString().ToUpper();
		}
		this.activeRunContainer.SetActive(this._currentSet != eMissionSet.Battle || this._currentMissions.Count != 0);
		string id = (this._currentSet != eMissionSet.Normal) ? "ID_UI_ACTIVE_BATTLE_RUNS" : "ID_UI_ACTIVE_CREW_RUNS";
		this.activeRunsLabel.SetFormattedText(id, new object[]
		{
			this._manager.GetTotalActiveBySet(this._currentSet),
			this._currentSet.GetMaxActive()
		});
		this.normalQueueButton.Selected = (!this._showActive && this._currentQueue.IsNormal());
		this.opportunityButton.Selected = (!this._showActive && this._currentQueue.IsOpportunity());
		this.normalSetButton.Selected = (this._currentSet == eMissionSet.Normal);
		this.battleSetButton.Selected = (this._currentSet == eMissionSet.Battle);
		this.activeButton.MissionSet = this._currentSet;
		this.activeButton.Selected = this._showActive;
		bool flag = this._showActive && this._currentMissions.Count > 0;
		this.ToggleTick(flag || (!this._showActive && this._currentQueue == eMissionQueue.Opportunity));
		if (flag)
		{
			bool flag2 = GlobalUIData.Instance.claimAllAvailable.EvaluateCondition();
			this.claimLockedState.SetActive(!flag2);
			this.claimLockedLabel.SetFormattedText("ID_UI_MILESTONE_LEVEL", new object[]
			{
				GlobalUIData.Instance.claimAllAvailable.comparison.value
			});
			this.battleBar.SetActive(false);
			this.claimAllBar.SetActive(true);
			this.emptyBar.SetActive(false);
			this.rerollBar.SetActive(false);
		}
		else if (this._currentSet == eMissionSet.Normal)
		{
			this.battleBar.SetActive(false);
			this.claimAllBar.SetActive(false);
			this.emptyBar.SetActive(this._showActive || !this._currentQueue.IsNormal());
			this.rerollBar.SetActive(!this._showActive && this._currentQueue.IsNormal());
		}
		else if (this.BattleRunsUnlocked && this._currentSet == eMissionSet.Battle)
		{
			this.claimAllBar.SetActive(false);
			if (this._currentMissions.Count == 0)
			{
				this.battleBar.SetActive(true);
				this.emptyBar.SetActive(false);
				this.rerollBar.SetActive(false);
			}
			else
			{
				this.battleBar.SetActive(false);
				if (!this._showActive && this._currentQueue.IsNormal())
				{
					this.emptyBar.SetActive(false);
					this.rerollBar.SetActive(true);
				}
				else
				{
					this.emptyBar.SetActive(true);
					this.rerollBar.SetActive(false);
				}
			}
		}
		else if (!this.BattleRunsUnlocked && this._currentSet == eMissionSet.Battle)
		{
			this.claimAllBar.SetActive(false);
			this.battleBar.SetActive(false);
			this.emptyBar.SetActive(true);
			this.rerollBar.SetActive(false);
		}
	}

	// Token: 0x060051D2 RID: 20946 RVA: 0x001A51F0 File Offset: 0x001A33F0
	private void ToggleTick(bool start)
	{
		if (start && this.tickHandler == null)
		{
			this.Tick();
			this.tickHandler = Coroutines.SetInterval(new EB.Action(this.Tick), 1000);
		}
		else if (!start && this.tickHandler != null)
		{
			Coroutines.ClearInterval(this.tickHandler);
			this.tickHandler = null;
		}
	}

	// Token: 0x060051D3 RID: 20947 RVA: 0x001A5258 File Offset: 0x001A3458
	private void Tick()
	{
		if (this == null)
		{
			return;
		}
		this.claimAllButton.isEnabled = (GlobalUIData.Instance.claimAllAvailable.EvaluateCondition() && this._manager.GetTotalCompleteBySet(this._currentSet) > 0);
		this.RenderRefreshesAt();
	}

	// Token: 0x060051D4 RID: 20948 RVA: 0x001A52B0 File Offset: 0x001A34B0
	private void ToggleButtons(bool enable)
	{
		this.claimAllButton.isEnabled = enable;
		foreach (GameObject gameObject in this._missionUIs)
		{
			gameObject.GetComponent<SpiritMissionListedUIComponent>().selectButton.isEnabled = enable;
		}
	}

	// Token: 0x060051D5 RID: 20949 RVA: 0x001A532C File Offset: 0x001A352C
	private void RenderRefreshesAt()
	{
		if (this._showActive || this._currentQueue != eMissionQueue.Opportunity)
		{
			return;
		}
		double num = ((double)EB.Time.Now < this.OpportunityRefreshesAt.TotalSeconds) ? (this.OpportunityRefreshesAt.TotalSeconds - (double)EB.Time.Now) : 0.0;
		TimeSpan timeSpan = new TimeSpan(0, 0, (int)num);
		string text = (timeSpan.Hours >= 10) ? timeSpan.Hours.ToString() : ("0" + timeSpan.Hours);
		string text2 = (timeSpan.Minutes >= 10) ? timeSpan.Minutes.ToString() : ("0" + timeSpan.Minutes);
		string text3 = (timeSpan.Seconds >= 10) ? timeSpan.Seconds.ToString() : ("0" + timeSpan.Seconds);
		this.infoRunsLabel.SetFormattedText("ID_UI_CREWRUNINFO_" + this._currentQueue.ToString().ToUpper(), new object[]
		{
			text,
			text2,
			text3
		});
		if (num <= 0.0)
		{
			this.ToggleTick(false);
			if (!this._isRefreshing)
			{
				this._isRefreshing = true;
				this.RefreshMissions();
			}
		}
		else if (this._isRefreshing)
		{
			this._isRefreshing = false;
		}
	}

	// Token: 0x04005625 RID: 22053
	public const string RunStarted = "RunStarted";

	// Token: 0x04005626 RID: 22054
	public const int BATTLE_OPP_PAGE = 1;

	// Token: 0x04005627 RID: 22055
	public const int BATTLE_RUN_PAGE = 2;

	// Token: 0x04005628 RID: 22056
	public const int ACTIVE_RUNS_PAGE = 3;

	// Token: 0x04005629 RID: 22057
	public const int OPPORTUNITY_PAGE = 4;

	// Token: 0x0400562A RID: 22058
	public const int NORMAL_RUN_PAGE = 5;

	// Token: 0x0400562B RID: 22059
	public UIGrid missionGrid;

	// Token: 0x0400562C RID: 22060
	public UIScrollView scrollView;

	// Token: 0x0400562D RID: 22061
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference missionPrefab;

	// Token: 0x0400562E RID: 22062
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference emptyMissionPrefab;

	// Token: 0x0400562F RID: 22063
	public UISprite influenceButtonIcon;

	// Token: 0x04005630 RID: 22064
	public UILabel rerollCost;

	// Token: 0x04005631 RID: 22065
	public UIButton rerollButton;

	// Token: 0x04005632 RID: 22066
	public GameObject rerollBar;

	// Token: 0x04005633 RID: 22067
	public UILabel claimLockedLabel;

	// Token: 0x04005634 RID: 22068
	public GameObject claimLockedState;

	// Token: 0x04005635 RID: 22069
	public UIButton claimAllButton;

	// Token: 0x04005636 RID: 22070
	public GameObject claimAllBar;

	// Token: 0x04005637 RID: 22071
	public RunQueueButton normalQueueButton;

	// Token: 0x04005638 RID: 22072
	public RunQueueButton opportunityButton;

	// Token: 0x04005639 RID: 22073
	public ActiveRunsButton activeButton;

	// Token: 0x0400563A RID: 22074
	public NormalRunSetButton normalSetButton;

	// Token: 0x0400563B RID: 22075
	public BattleRunSetButton battleSetButton;

	// Token: 0x0400563C RID: 22076
	public GameObject battleBar;

	// Token: 0x0400563D RID: 22077
	public GameObject emptyBar;

	// Token: 0x0400563E RID: 22078
	public UILabel emptyLabel;

	// Token: 0x0400563F RID: 22079
	public UILabel activeRunsLabel;

	// Token: 0x04005640 RID: 22080
	public GameObject activeRunContainer;

	// Token: 0x04005641 RID: 22081
	public UILabel infoRunsLabel;

	// Token: 0x04005642 RID: 22082
	public TutorialComponent tutorial;

	// Token: 0x04005643 RID: 22083
	public List<UITweener> startRunTweens;

	// Token: 0x04005644 RID: 22084
	protected bool _showActive;

	// Token: 0x04005645 RID: 22085
	protected List<FusionMission> _allMissions;

	// Token: 0x04005646 RID: 22086
	protected List<FusionMission> _currentMissions;

	// Token: 0x04005647 RID: 22087
	protected List<GameObject> _missionUIs;

	// Token: 0x04005648 RID: 22088
	protected bool _isClaiming;

	// Token: 0x04005649 RID: 22089
	protected bool _isRefreshing;

	// Token: 0x0400564A RID: 22090
	protected int _rerollCost = 1;

	// Token: 0x0400564B RID: 22091
	private object tickHandler;

	// Token: 0x0400564C RID: 22092
	private eMissionSet _currentSet = eMissionSet.Normal;

	// Token: 0x0400564D RID: 22093
	private eMissionQueue _currentQueue = eMissionQueue.Normal;
}
