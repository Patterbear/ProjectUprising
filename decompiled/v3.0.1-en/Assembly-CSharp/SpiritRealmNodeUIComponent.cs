using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A74 RID: 2676
public class SpiritRealmNodeUIComponent : MonoBehaviour
{
	// Token: 0x17000D20 RID: 3360
	// (get) Token: 0x06005236 RID: 21046 RVA: 0x001A798C File Offset: 0x001A5B8C
	public SpiritRealmNode NodeData
	{
		get
		{
			return this._nodeData;
		}
	}

	// Token: 0x17000D21 RID: 3361
	// (get) Token: 0x06005237 RID: 21047 RVA: 0x001A7994 File Offset: 0x001A5B94
	public bool IsGhosted
	{
		get
		{
			return this._isGhosted;
		}
	}

	// Token: 0x17000D22 RID: 3362
	// (get) Token: 0x06005238 RID: 21048 RVA: 0x001A799C File Offset: 0x001A5B9C
	public bool IsGrounded
	{
		get
		{
			return !this._isBonusNode && this.nodeProgressForeground.fillAmount >= 1f;
		}
	}

	// Token: 0x17000D23 RID: 3363
	// (get) Token: 0x06005239 RID: 21049 RVA: 0x001A79D0 File Offset: 0x001A5BD0
	public bool IsActive
	{
		get
		{
			return !this.IsGrounded && !this.IsGhosted;
		}
	}

	// Token: 0x17000D24 RID: 3364
	// (get) Token: 0x0600523A RID: 21050 RVA: 0x001A79EC File Offset: 0x001A5BEC
	public bool IsDiscovery
	{
		get
		{
			return this._isDiscovery;
		}
	}

	// Token: 0x17000D25 RID: 3365
	// (get) Token: 0x0600523B RID: 21051 RVA: 0x001A79F4 File Offset: 0x001A5BF4
	public List<SpiritRealmBeamComponent> Beams
	{
		get
		{
			return this._beams;
		}
	}

	// Token: 0x0600523C RID: 21052 RVA: 0x001A79FC File Offset: 0x001A5BFC
	public void SetNode(SpiritRealmTrackMapUIController trackMap, SpiritRealmNode node, SpiritRealmTrack track, bool isGhosted)
	{
		this._trackMap = trackMap;
		this._isGhosted = isGhosted;
		this._nodeData = node;
		this._trackData = track;
		this._lineData = StoryDataInterface.FindQuestLine(node.QuestLineId);
		this._realmState = SpiritRealmStateData.CurrentData;
		TaskBase nextDisplayableTaskFromQuestLine = StoryPrereqs.GetNextDisplayableTaskFromQuestLine(this._lineData);
		this._isDiscovery = (!this._nodeData.IsStartNode && (!this._lineData.Repeatable || (nextDisplayableTaskFromQuestLine != null && nextDisplayableTaskFromQuestLine.Objective.type == QuestObjective.eType.NodeInteract)));
		this.nodeProgressForeground.fillAmount = 0f;
		base.StartCoroutine(this.CheckForProc());
		string arg = string.Empty;
		if (this._isDiscovery)
		{
			arg = "EndNode";
			this.nodeProgressContainer.SetActive(false);
		}
		else if (this._isBonusNode)
		{
			arg = "LimitedNode";
			this.nodeProgressContainer.SetActive(false);
		}
		else
		{
			arg = "NormalNode";
		}
		this.nodeIconActive.LoadMainTexture(string.Format("Bundles/UI/UI_SpiritRealm/Icon_SpiritRealm_{0}_Active.png", arg));
		this.nodeIconInactive.LoadMainTexture(string.Format("Bundles/UI/UI_SpiritRealm/Icon_SpiritRealm_{0}_Inactive.png", arg));
		this.nodeIconComplete.LoadMainTexture(string.Format("Bundles/UI/UI_SpiritRealm/Icon_SpiritRealm_{0}_Complete.png", arg));
		if (this._nodeData.IsStartNode)
		{
			CharacterRecordEntryProgressFlags progressFlagsRecord = CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord;
			this.nodeIconComplete.LoadMainTexture("Bundles/UI/UI_SpiritRealm/Icon_SpiritRealm_StartNode");
			this.nodeProgressContainer.SetActive(false);
			if (this._isGhosted)
			{
				this.countdown.gameObject.SetActive(true);
				this.countdown.SetExpiration(string.Empty, Hub.Instance.GetManager<SparxFusionLoginRewardsManager>().endOfDayTimestamp, "ID_UI_EXPIRED");
				if (!progressFlagsRecord.seenSpiritRealmLines.ContainsKey(this._lineData.Id))
				{
					progressFlagsRecord.seenSpiritRealmLines[this._lineData.Id] = EB.Time.Now;
					CharacterManager.Instance.SaveProperties(CharacterManager.Instance.CurrentCharacter, false);
				}
			}
			else if (progressFlagsRecord.seenSpiritRealmLines.ContainsKey(this._lineData.Id))
			{
				progressFlagsRecord.seenSpiritRealmLines.Remove(this._lineData.Id);
				CharacterManager.Instance.SaveProperties(CharacterManager.Instance.CurrentCharacter, false);
				if (this.activateVFXProcPrefab != null)
				{
					this.activateVFXProcPrefab.LoadAsChild(base.gameObject);
				}
			}
			else if (SpiritRealmHelper.GetTrackCompletion(track) == 0f && this.activateVFXProcPrefab != null)
			{
				this.activateVFXProcPrefab.LoadAsChild(base.gameObject);
			}
			base.StartCoroutine(this.IdleFlashCoroutine());
		}
		if (this.countdown != null)
		{
			UICountdown uicountdown = this.countdown;
			uicountdown.onExpired = (System.Action)Delegate.Combine(uicountdown.onExpired, new System.Action(this.OnCountdownFinished));
		}
	}

	// Token: 0x0600523D RID: 21053 RVA: 0x001A7CE8 File Offset: 0x001A5EE8
	public void RefreshIcon()
	{
		this.completedDiscoveryIcon.SetActive(false);
		this.unknownDiscoveryIcon.SetActive(false);
		this.activeDiscoveryIcon.gameObject.SetActive(false);
		this.lockedIcon.SetActive(false);
		if (this._nodeData.IsStartNode)
		{
			this.nodeIconActive.alpha = 0f;
			this.nodeIconInactive.alpha = 0f;
			this.nodeIconComplete.alpha = 1f;
			if (this._isGhosted)
			{
				this.lockedIcon.SetActive(true);
			}
		}
		else if (this._isGhosted)
		{
			this.nodeIconActive.alpha = 0f;
			this.nodeIconInactive.alpha = 1f;
			this.nodeIconComplete.alpha = 0f;
			if (this._isDiscovery)
			{
				this.unknownDiscoveryIcon.SetActive(true);
			}
		}
		else if (this.IsGrounded)
		{
			this.nodeIconActive.alpha = 0f;
			this.nodeIconInactive.alpha = 0f;
			this.nodeIconComplete.alpha = 1f;
			if (this._isDiscovery)
			{
				this.completedDiscoveryIcon.SetActive(true);
			}
		}
		else
		{
			this.nodeIconActive.alpha = 1f;
			this.nodeIconInactive.alpha = 0f;
			this.nodeIconComplete.alpha = 0f;
			if (this._isDiscovery)
			{
				this.activeDiscoveryIcon.gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x0600523E RID: 21054 RVA: 0x001A7E80 File Offset: 0x001A6080
	public void AddBeam(SpiritRealmBeamComponent beam)
	{
		if (this._beams == null)
		{
			this._beams = new List<SpiritRealmBeamComponent>();
		}
		this._beams.Add(beam);
	}

	// Token: 0x0600523F RID: 21055 RVA: 0x001A7EB0 File Offset: 0x001A60B0
	public void SetGridSize(Vector2 gridSize)
	{
		this._gridSize = gridSize;
		this.Reposition();
	}

	// Token: 0x06005240 RID: 21056 RVA: 0x001A7EC0 File Offset: 0x001A60C0
	public void Reposition()
	{
		base.transform.localPosition = new Vector3(this._nodeData.Column * this._gridSize.x, this._nodeData.Row * this._gridSize.y, 0f);
	}

	// Token: 0x06005241 RID: 21057 RVA: 0x001A7F10 File Offset: 0x001A6110
	public void StartQuestLine()
	{
		if (this._isGhosted)
		{
			return;
		}
		EventManager.instance.Raise(new StartQuestLineEvent());
		if (!this._lineData.Repeatable && StoryLogQuery.HasQuestLineEverBeenCompleted(this._lineData.Id))
		{
			return;
		}
		SpiritRealmStateData.CurrentData = new SpiritRealmStateData(this._trackData, this._nodeData);
		if (this._lineData != null)
		{
			TaskBase nextDisplayableTaskFromQuestLine = StoryPrereqs.GetNextDisplayableTaskFromQuestLine(this._lineData);
			if (nextDisplayableTaskFromQuestLine != null && nextDisplayableTaskFromQuestLine.Objective.type == QuestObjective.eType.NodeInteract)
			{
				base.StartCoroutine(this.ClaimDiscovery());
			}
			else
			{
				Coroutines.Run(StoryManager.Instance.UIManager.FailTasksOrStartQuestLine(this._lineData));
			}
		}
	}

	// Token: 0x06005242 RID: 21058 RVA: 0x001A7FD8 File Offset: 0x001A61D8
	public void UpdateProgress()
	{
		if ((this._realmState != null && this._realmState.node.Id == this._nodeData.Id) || SpiritRealmHelper.DebugAnimateAll)
		{
			this.AnimateProgress();
			SpiritRealmStateData.CurrentData = null;
		}
		else
		{
			this.nodeProgressForeground.fillAmount = SpiritRealmHelper.GetXPPercent(this._nodeData);
			base.StartCoroutine(this.IntroFlashCoroutine());
		}
		this.RefreshIcon();
	}

	// Token: 0x06005243 RID: 21059 RVA: 0x001A805C File Offset: 0x001A625C
	private IEnumerator ClaimDiscovery()
	{
		yield return Coroutines.Run(StoryManager.Instance.UIManager.FailTasksOrStartQuestLine(this._lineData));
		yield break;
	}

	// Token: 0x06005244 RID: 21060 RVA: 0x001A8078 File Offset: 0x001A6278
	public void SetGhosted(bool isGhosted)
	{
		this._isGhosted = isGhosted;
		this.RefreshIcon();
	}

	// Token: 0x06005245 RID: 21061 RVA: 0x001A8088 File Offset: 0x001A6288
	private void PopVFX(bool wasProc = false)
	{
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_SpiritRealm_Anchor, true);
		this.activateVFXPrefab.LoadAsChild(base.gameObject);
	}

	// Token: 0x06005246 RID: 21062 RVA: 0x001A80A8 File Offset: 0x001A62A8
	private void UnlockFlash()
	{
		if (this.nodeUnlockVFXPrefab != null)
		{
			this.nodeUnlockVFXPrefab.LoadAsChild(base.gameObject);
		}
	}

	// Token: 0x06005247 RID: 21063 RVA: 0x001A80C8 File Offset: 0x001A62C8
	private IEnumerator IdleFlashCoroutine()
	{
		WaitForSeconds initialWait = new WaitForSeconds(10f);
		WaitForSeconds cooldownWait = new WaitForSeconds(20f);
		for (;;)
		{
			yield return initialWait;
			if (this._beams != null)
			{
				for (int i = 0; i < this._beams.Count; i++)
				{
					SpiritRealmBeamComponent beam = this._beams[i];
					beam.BeamTrailFlash();
				}
			}
			yield return cooldownWait;
		}
		yield break;
	}

	// Token: 0x06005248 RID: 21064 RVA: 0x001A80E4 File Offset: 0x001A62E4
	private IEnumerator IntroFlashCoroutine()
	{
		yield return new WaitForSeconds(1.5f);
		if (!this._isGhosted && !this.IsGrounded && !this._nodeData.IsStartNode && !this._isBonusNode)
		{
			yield return base.StartCoroutine(this.IdleFlash(true));
		}
		yield break;
	}

	// Token: 0x06005249 RID: 21065 RVA: 0x001A8100 File Offset: 0x001A6300
	public IEnumerator IdleFlash(bool isIntro = false)
	{
		if (this.nodeIdleFlashCompleteVFXPrefab == null || this.nodeIdleFlashActiveVFXPrefab == null)
		{
			yield break;
		}
		GameObject flash;
		if (isIntro)
		{
			if (this.IsDiscovery)
			{
				flash = this.nodeIntroFlashDiscoveryVFXPrefab.LoadAsChild(base.gameObject);
			}
			else
			{
				flash = this.nodeIntroFlashNormalVFXPrefab.LoadAsChild(base.gameObject);
			}
		}
		else if (this.IsDiscovery)
		{
			flash = ((!this.IsGrounded) ? this.nodeDiscoveryIdleFlashActiveVFXPrefab.LoadAsChild(base.gameObject) : this.nodeDiscoveryIdleFlashCompleteVFXPrefab.LoadAsChild(base.gameObject));
		}
		else
		{
			flash = ((!this.IsGrounded) ? this.nodeIdleFlashActiveVFXPrefab.LoadAsChild(base.gameObject) : this.nodeIdleFlashCompleteVFXPrefab.LoadAsChild(base.gameObject));
		}
		UITweenActivator activator = new UITweenActivator(flash, 0, true);
		activator.onFinished += delegate()
		{
			UnityEngine.Object.Destroy(flash);
		};
		activator.PlayForward();
		FusionAudio.PostEvent((!this.IsGrounded) ? FusionAudio.eEvent.SFX_SpiritRealm_FlashActiveNode : FusionAudio.eEvent.SFX_SpiritRealm_FlashCompletedNode, true);
		while (flash != null)
		{
			yield return null;
		}
		yield break;
	}

	// Token: 0x0600524A RID: 21066 RVA: 0x001A812C File Offset: 0x001A632C
	private IEnumerator CheckForProc()
	{
		if (this._lineData.CharacterConditions == null)
		{
			yield break;
		}
		foreach (EB.Sparx.Condition condition in this._lineData.CharacterConditions)
		{
			if (condition.Name == "quest_line_within_proc_duration")
			{
				int procTime = StoryLogQuery.GetProcStartTimeForLine(this._lineData);
				int expireTime = procTime + Convert.ToInt32(condition.Value2);
				this._isBonusNode = true;
				if (!this._isGhosted)
				{
					this.countdown.gameObject.SetActive(true);
					this.countdown.SetExpiration(string.Empty, expireTime, "ID_UI_EXPIRED");
					if (this.pulseVFXProcPrefab != null)
					{
						GameObject pulseVFX = this.pulseVFXProcPrefab.LoadAsChild(base.gameObject);
						System.Action killPulse = null;
						killPulse = delegate()
						{
							UnityEngine.Object.Destroy(pulseVFX);
							UICountdown uicountdown2 = this.countdown;
							uicountdown2.onExpired = (System.Action)Delegate.Remove(uicountdown2.onExpired, killPulse);
						};
						UICountdown uicountdown = this.countdown;
						uicountdown.onExpired = (System.Action)Delegate.Combine(uicountdown.onExpired, killPulse);
					}
					CharacterRecordEntryProgressFlags progressFlags = CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord;
					if (!progressFlags.seenSpiritRealmLines.ContainsKey(this._lineData.Id) || progressFlags.seenSpiritRealmLines[this._lineData.Id] != procTime)
					{
						progressFlags.seenSpiritRealmLines[this._lineData.Id] = procTime;
						CharacterManager.Instance.SaveProperties(CharacterManager.Instance.CurrentCharacter, false);
						yield return base.StartCoroutine(this.WaitForUIReady());
						if (this.activateVFXProcPrefab != null)
						{
							this.activateVFXProcPrefab.LoadAsChild(base.gameObject);
						}
						UIModalModel.ShowNotification("ID_UI_SPIRITREALM_BONUSDUNGEON_TOAST_TITLE", "ID_UI_SPIRITREALM_BONUSDUNGEON_TOAST_BODY", 7f, true, true);
					}
				}
				yield break;
			}
		}
		yield break;
	}

	// Token: 0x0600524B RID: 21067 RVA: 0x001A8148 File Offset: 0x001A6348
	private void OnCountdownFinished()
	{
		this.countdown.gameObject.SetActive(false);
		if (this._isBonusNode)
		{
			base.StartCoroutine(this.DeactivateProcNode());
		}
		else
		{
			this.activateVFXProcPrefab.LoadAsChild(base.gameObject);
			this._isGhosted = false;
			this.RefreshIcon();
		}
	}

	// Token: 0x0600524C RID: 21068 RVA: 0x001A81A4 File Offset: 0x001A63A4
	private IEnumerator DeactivateProcNode()
	{
		if (this.deactivateVFXProcPrefab != null)
		{
			this.deactivateVFXProcPrefab.LoadAsChild(base.gameObject);
		}
		yield return new WaitForSeconds(1.5f);
		this._isGhosted = true;
		this.RefreshIcon();
		yield break;
	}

	// Token: 0x0600524D RID: 21069 RVA: 0x001A81C0 File Offset: 0x001A63C0
	private IEnumerator WaitForUIReady()
	{
		while (UIWindowingSystem.Instance.IsLocked || UIUtils.IsLoadingScreenUp)
		{
			yield return null;
		}
		yield return base.StartCoroutine(UIHierarchyHelper.Instance.WaitForLoadAndPlace());
		yield break;
	}

	// Token: 0x0600524E RID: 21070 RVA: 0x001A81DC File Offset: 0x001A63DC
	private bool ShouldAnimate(float startFill, float endFill)
	{
		if (startFill == endFill || endFill < 1f)
		{
			return false;
		}
		if (this._nodeData.IsStartNode && this._beams != null)
		{
			foreach (SpiritRealmBeamComponent spiritRealmBeamComponent in this._beams)
			{
				if (spiritRealmBeamComponent.EndNode.IsGrounded)
				{
					return false;
				}
			}
			return true;
		}
		return true;
	}

	// Token: 0x0600524F RID: 21071 RVA: 0x001A8288 File Offset: 0x001A6488
	private void AnimateProgress()
	{
		float num = 0f;
		if (this._realmState != null)
		{
			num = (float)this._realmState.previousXP / (float)this._lineData.XpRequired;
		}
		float xppercent = SpiritRealmHelper.GetXPPercent(this._nodeData);
		this.nodeProgressForeground.fillAmount = num;
		if (num == xppercent)
		{
			return;
		}
		if (this.ShouldAnimate(num, xppercent) && this._beams != null)
		{
			this._trailVFX = new List<GameObject>();
			this._tempBeams = new List<SpiritRealmBeamComponent>();
			foreach (SpiritRealmBeamComponent spiritRealmBeamComponent in this._beams)
			{
				GameObject gameObject = NGUITools.AddChild(spiritRealmBeamComponent.StartNode.gameObject);
				gameObject.transform.position = spiritRealmBeamComponent.GetShortenedStartPosition();
				spiritRealmBeamComponent.gameObject.SetActive(false);
				spiritRealmBeamComponent.EndNode._readyToAnimate = false;
				spiritRealmBeamComponent.EndNode.SetGhosted(true);
				spiritRealmBeamComponent.End = gameObject.transform;
				this._trailVFX.Add(gameObject);
				this._tempBeams.Add(this._trackMap.DrawBeamFromTo(spiritRealmBeamComponent.StartNode, spiritRealmBeamComponent.EndNode, true));
			}
		}
		if (base.gameObject.activeInHierarchy)
		{
			base.StartCoroutine(this.AnimateProgressCoroutine(num, xppercent));
		}
	}

	// Token: 0x06005250 RID: 21072 RVA: 0x001A8404 File Offset: 0x001A6604
	private IEnumerator AnimateProgressCoroutine(float startFill, float endFill)
	{
		yield return base.StartCoroutine(this.WaitForUIReady());
		while (!this._readyToAnimate)
		{
			yield return null;
		}
		if (this.onAnimationStart != null)
		{
			this.onAnimationStart();
			this.onAnimationStart = null;
		}
		if (this._isDiscovery)
		{
			UITweenActivator activator = new UITweenActivator(base.gameObject, 2, true);
			activator.PlayForward();
		}
		UITweenActivator barColorTween = new UITweenActivator(base.gameObject, 1, true);
		barColorTween.PlayForward();
		float time = 0f;
		float endTime = this.xpBarAnimCurve[this.xpBarAnimCurve.length - 1].time;
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_SpiritRealm_ProgressBar_Countdown, true);
		while (time < endTime)
		{
			this.nodeProgressForeground.fillAmount = Mathf.Lerp(startFill, endFill, this.xpBarAnimCurve.Evaluate(time));
			time += UnityEngine.Time.deltaTime;
			yield return null;
		}
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_SpiritRealm_ProgressBar_Countdown, false);
		this.nodeProgressForeground.fillAmount = endFill;
		if (startFill < 1f && endFill >= 1f)
		{
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_SectorBattleBar_Fill, true);
		}
		this.RefreshIcon();
		barColorTween.PlayReverse();
		if (this.ShouldAnimate(startFill, endFill))
		{
			if (this._isDiscovery)
			{
				UITweenActivator activator2 = new UITweenActivator(base.gameObject, 3, true);
				activator2.PlayForward();
				while (activator2.IsRunning)
				{
					yield return null;
				}
			}
			this.PopVFX(false);
			yield return new WaitForSeconds(0.75f);
			if (this._beams != null)
			{
				if (this._beams.Count > 0)
				{
					FusionAudio.PostEvent(FusionAudio.eEvent.SFX_SpiritRealm_Advance, true);
				}
				for (int i = 0; i < this._beams.Count; i++)
				{
					SpiritRealmBeamComponent beam = this._beams[i];
					GameObject linkCreatedVFX = this.linkCreatedVFXPrefab.LoadAsChild(beam.StartNode.gameObject);
					linkCreatedVFX.transform.rotation = this._tempBeams[i].transform.rotation;
					foreach (ParticleSystem system in linkCreatedVFX.GetComponentsInChildren<ParticleSystem>())
					{
						system.startRotation += linkCreatedVFX.transform.rotation.eulerAngles.z * 0.017453292f;
					}
				}
				yield return new WaitForSeconds(0.5f);
				time = 0f;
				endTime = this.beamAnimCurve[this.beamAnimCurve.length - 1].time;
				while (time < endTime)
				{
					time += UnityEngine.Time.deltaTime;
					for (int j = 0; j < this._beams.Count; j++)
					{
						SpiritRealmBeamComponent beam2 = this._beams[j];
						if (!beam2.gameObject.activeInHierarchy)
						{
							beam2.gameObject.SetActive(true);
							beam2.ShowVFX = false;
						}
						GameObject trailVFX = this._trailVFX[j];
						trailVFX.transform.position = Vector3.Lerp(beam2.GetShortenedStartPosition(), beam2.EndNode.transform.position, Mathf.Min(this.beamAnimCurve.Evaluate(time) + 0.1f, 1f));
						beam2.Recalculate();
					}
					yield return null;
				}
				for (int k = 0; k < this._beams.Count; k++)
				{
					SpiritRealmBeamComponent beam3 = this._beams[k];
					UnityEngine.Object.Destroy(this._trailVFX[k]);
					UnityEngine.Object.Destroy(this._tempBeams[k]);
					beam3.End = beam3.EndNode.transform;
					beam3.ShowVFX = true;
					beam3.Recalculate();
					beam3.UnlockFlash();
					if (SpiritRealmHelper.IsNodeAvailable(beam3.EndNode.NodeData))
					{
						beam3.EndNode._readyToAnimate = true;
						beam3.EndNode.SetGhosted(false);
						beam3.EndNode.UnlockFlash();
					}
				}
				this._trailVFX = null;
				this._tempBeams = null;
			}
		}
		if (this.onAnimationEnd != null)
		{
			this.onAnimationEnd();
			this.onAnimationEnd = null;
		}
		yield break;
	}

	// Token: 0x040056A0 RID: 22176
	public UITextureAsync nodeProgressForeground;

	// Token: 0x040056A1 RID: 22177
	public UITextureAsync nodeIconInactive;

	// Token: 0x040056A2 RID: 22178
	public UITextureAsync nodeIconActive;

	// Token: 0x040056A3 RID: 22179
	public UITextureAsync nodeIconComplete;

	// Token: 0x040056A4 RID: 22180
	public GameObject unknownDiscoveryIcon;

	// Token: 0x040056A5 RID: 22181
	public UITextureAsync activeDiscoveryIcon;

	// Token: 0x040056A6 RID: 22182
	public GameObject completedDiscoveryIcon;

	// Token: 0x040056A7 RID: 22183
	public GameObject lockedIcon;

	// Token: 0x040056A8 RID: 22184
	public GameObject nodeProgressContainer;

	// Token: 0x040056A9 RID: 22185
	public UICountdown countdown;

	// Token: 0x040056AA RID: 22186
	public AnimationCurve xpBarAnimCurve;

	// Token: 0x040056AB RID: 22187
	public AnimationCurve beamAnimCurve;

	// Token: 0x040056AC RID: 22188
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference activateVFXPrefab;

	// Token: 0x040056AD RID: 22189
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference linkCreatedVFXPrefab;

	// Token: 0x040056AE RID: 22190
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference nodeUnlockVFXPrefab;

	// Token: 0x040056AF RID: 22191
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference nodeIntroFlashNormalVFXPrefab;

	// Token: 0x040056B0 RID: 22192
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference nodeIntroFlashDiscoveryVFXPrefab;

	// Token: 0x040056B1 RID: 22193
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference nodeIdleFlashActiveVFXPrefab;

	// Token: 0x040056B2 RID: 22194
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference nodeDiscoveryIdleFlashActiveVFXPrefab;

	// Token: 0x040056B3 RID: 22195
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference nodeIdleFlashCompleteVFXPrefab;

	// Token: 0x040056B4 RID: 22196
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference nodeDiscoveryIdleFlashCompleteVFXPrefab;

	// Token: 0x040056B5 RID: 22197
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference activateVFXProcPrefab;

	// Token: 0x040056B6 RID: 22198
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference deactivateVFXProcPrefab;

	// Token: 0x040056B7 RID: 22199
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference pulseVFXProcPrefab;

	// Token: 0x040056B8 RID: 22200
	public System.Action onAnimationStart;

	// Token: 0x040056B9 RID: 22201
	public System.Action onAnimationEnd;

	// Token: 0x040056BA RID: 22202
	private SpiritRealmNode _nodeData;

	// Token: 0x040056BB RID: 22203
	private SpiritRealmTrack _trackData;

	// Token: 0x040056BC RID: 22204
	private QuestLine _lineData;

	// Token: 0x040056BD RID: 22205
	private SpiritRealmStateData _realmState;

	// Token: 0x040056BE RID: 22206
	private SpiritRealmTrackMapUIController _trackMap;

	// Token: 0x040056BF RID: 22207
	private Vector2 _gridSize;

	// Token: 0x040056C0 RID: 22208
	private List<SpiritRealmBeamComponent> _beams;

	// Token: 0x040056C1 RID: 22209
	private List<GameObject> _trailVFX;

	// Token: 0x040056C2 RID: 22210
	private List<SpiritRealmBeamComponent> _tempBeams;

	// Token: 0x040056C3 RID: 22211
	private GameObject _glow;

	// Token: 0x040056C4 RID: 22212
	private bool _isDiscovery;

	// Token: 0x040056C5 RID: 22213
	private bool _isBonusNode;

	// Token: 0x040056C6 RID: 22214
	private bool _isGhosted;

	// Token: 0x040056C7 RID: 22215
	private bool _readyToAnimate = true;
}
