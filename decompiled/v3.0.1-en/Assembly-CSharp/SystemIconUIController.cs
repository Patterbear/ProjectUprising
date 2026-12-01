using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020007C0 RID: 1984
[Tutorial("Sector Map Open System Banner", "SelectOpenSystemBanner", null, false, -1, null)]
[Tutorial("Sector Map System Banner", "SelectBanner", "EditDefault", true, -1, null)]
public class SystemIconUIController : SectorMapBannerUIComponent<FusionStarSystem>
{
	// Token: 0x06003982 RID: 14722 RVA: 0x00144570 File Offset: 0x00142770
	public void Initialize(FusionStarSystem starSystem, UIScrollView scrollView, eBattleStatusType battleStatus, FusionSectorBattleInstance currentBattle)
	{
		this.SetMapElement(starSystem);
		this._scrollViewTransform = scrollView.transform;
		this.systemNameLabel.LiteralText = this._mapElement.DisplayName;
		bool flag = this._mapElement.Status == eFusionStarSystemStatus.Completed;
		bool flag2 = this._mapElement.Worlds.Count == 0;
		this.sectorOpenUI.SetActive(!flag && !flag2);
		this.sectorLiberatedUI.SetActive(flag);
		this.sectorLockedUI.SetActive(flag2);
		this._battleStatus = battleStatus;
		if (flag)
		{
			this.rebelSlider.value = 1f;
			this.empireSlider.value = 0f;
		}
		else if (flag2)
		{
			this.empireSlider.value = 1f;
			this.rebelSlider.value = 0f;
		}
		else
		{
			if (this._mapElement.FreedomRating > 0U)
			{
				this.systemFreedomRatingLabel.LiteralText = string.Format(GlobalStringData.GetLocalizedString("ID_UI_AMT_OF_AMT_COLORED", true), GameUtils.ColorToHex(GlobalUIData.Instance.victoryColor), this._mapElement.FreedomRating, this._mapElement.MaxFreedomRating);
			}
			else
			{
				this.systemFreedomRatingLabel.LiteralText = string.Format(GlobalStringData.GetLocalizedString("ID_UI_AMT_OF_AMT", true), this._mapElement.FreedomRating, this._mapElement.MaxFreedomRating);
				this.systemFreedomRatingLabel.color = GlobalUIData.Instance.imperialColor;
				this.systemNameLabel.color = GlobalUIData.Instance.imperialColor;
			}
			if (currentBattle == null)
			{
				FusionSectorBattleInstance fusionSectorBattleInstance;
				if (this._mapElement.SectorBattleInstances == null)
				{
					fusionSectorBattleInstance = null;
				}
				else
				{
					fusionSectorBattleInstance = this._mapElement.SectorBattleInstances.Find((FusionSectorBattleInstance match) => match.Type == eFusionSectorBattleInstanceType.Resistance);
				}
				FusionSectorBattleInstance fusionSectorBattleInstance2 = fusionSectorBattleInstance;
				this.rebelSlider.value = ((fusionSectorBattleInstance2 != null) ? (0.5f * (float)fusionSectorBattleInstance2.Readiness / (float)fusionSectorBattleInstance2.BattleReadinessRequired) : 0f);
				FusionSectorBattleInstance fusionSectorBattleInstance3;
				if (this._mapElement.SectorBattleInstances == null)
				{
					fusionSectorBattleInstance3 = null;
				}
				else
				{
					fusionSectorBattleInstance3 = this._mapElement.SectorBattleInstances.Find((FusionSectorBattleInstance match) => match.Type == eFusionSectorBattleInstanceType.Empire);
				}
				FusionSectorBattleInstance fusionSectorBattleInstance4 = fusionSectorBattleInstance3;
				this.empireSlider.value = ((fusionSectorBattleInstance4 != null) ? (0.5f * (float)fusionSectorBattleInstance4.Readiness / (float)fusionSectorBattleInstance4.BattleReadinessRequired) : 0f);
			}
			else
			{
				this.rebelSlider.value = 0f;
				this.empireSlider.value = 0f;
			}
		}
		this.Reposition();
		this.influenceTooltip.SetSystem(starSystem);
		if (base.gameObject.activeInHierarchy)
		{
			base.StartCoroutine(this.SetupStatusVFX());
		}
	}

	// Token: 0x06003983 RID: 14723 RVA: 0x00144864 File Offset: 0x00142A64
	public void OnDisable()
	{
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_SectorBattleBar_Countdown, false);
	}

	// Token: 0x06003984 RID: 14724 RVA: 0x00144874 File Offset: 0x00142A74
	public void GoToSystemMap()
	{
		SectorMapBaseUIController<FusionSector>.ShowSystemMap(this._mapElement, false);
	}

	// Token: 0x06003985 RID: 14725 RVA: 0x00144884 File Offset: 0x00142A84
	private IEnumerator SetupStatusVFX()
	{
		string vfxName = string.Empty;
		bool shouldInstantiate = false;
		if (this._battleStatus == eBattleStatusType.CountdownToStart)
		{
			vfxName = "SW_FX_UI_SystemBattleMeter_01";
			shouldInstantiate = true;
		}
		if (this._battleStatus == eBattleStatusType.Live)
		{
			vfxName = "SW_FX_UI_SystemBattleMeter_02";
			shouldInstantiate = true;
		}
		if (this._battleStatusVFX != null && (!shouldInstantiate || !this._battleStatusVFX.name.StartsWith(vfxName)))
		{
			UnityEngine.Object.Destroy(this._battleStatusVFX);
			yield return null;
		}
		if (shouldInstantiate)
		{
			this._battleStatusVFX = this.fxParent.LoadFromPrefab(SectorMapBaseUIController<FusionSector>.GetVFXPath(vfxName));
			this._particles = base.GetComponentsInChildren<ParticleSystem>();
			this._particleSizes = new float[this._particles.Length];
			for (int i = 0; i < this._particles.Length; i++)
			{
				this._particleSizes[i] = this._particles[i].startSize;
			}
		}
		yield break;
	}

	// Token: 0x06003986 RID: 14726 RVA: 0x001448A0 File Offset: 0x00142AA0
	public override void OnClick()
	{
		this.GoToSystemMap();
	}

	// Token: 0x06003987 RID: 14727 RVA: 0x001448A8 File Offset: 0x00142AA8
	public void ForceUpdateSize()
	{
		this.Update();
	}

	// Token: 0x06003988 RID: 14728 RVA: 0x001448B0 File Offset: 0x00142AB0
	private void Update()
	{
		Vector3 vector = base.transform.parent.localPosition + this._scrollViewTransform.localPosition;
		if (vector.sqrMagnitude >= this.startScaleRadius * this.startScaleRadius)
		{
			base.transform.localScale = Vector3.one * this.minScale;
		}
		else if (vector.sqrMagnitude <= this.endScaleRadius * this.endScaleRadius)
		{
			base.transform.localScale = Vector3.one * this.maxScale;
		}
		else
		{
			base.transform.localScale = Vector3.one * (this.maxScale + (vector.magnitude - this.endScaleRadius) / (this.startScaleRadius - this.endScaleRadius) * (this.minScale - this.maxScale));
		}
		if (this._particles != null && this._particleSizes != null)
		{
			for (int i = 0; i < this._particles.Length; i++)
			{
			}
		}
	}

	// Token: 0x06003989 RID: 14729 RVA: 0x001449C8 File Offset: 0x00142BC8
	public void ClearBarsForAnimation()
	{
		if (SectorMapHelper.HasEarnedReadiness(this._mapElement.Id))
		{
			this._resistanceValue = this.rebelSlider.value;
			this.rebelSlider.value = 0f;
		}
	}

	// Token: 0x0600398A RID: 14730 RVA: 0x00144A0C File Offset: 0x00142C0C
	public IEnumerator AnimateBars()
	{
		if (this._resistanceValue == 0f || !SectorMapHelper.HasEarnedReadiness(this._mapElement.Id))
		{
			yield break;
		}
		SectorMapHelper.MarkReadinessAnimPlayed(this._mapElement.Id);
		this.rebelIcon.SetActive(true);
		UITweenActivator iconFadeIn = new UITweenActivator(base.gameObject, 1, true);
		iconFadeIn.PlayForward();
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_SectorBattleBar_Fill, true);
		GameObject vfx = GlobalPrefabData.Instance.sectorMapResPop.LoadAsChild(this.rebelIcon);
		yield return new WaitForSeconds(0.5f);
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_SectorBattleBar_Countdown, true);
		while (this.rebelSlider.value < this._resistanceValue)
		{
			this.rebelSlider.value += UnityEngine.Time.deltaTime;
			yield return null;
		}
		UnityEngine.Object.Destroy(vfx);
		yield return new WaitForSeconds(0.5f);
		UITweenActivator iconFadeOut = new UITweenActivator(base.gameObject, 2, true);
		iconFadeOut.PlayForward();
		while (iconFadeOut.IsRunning)
		{
			yield return null;
		}
		this.rebelIcon.SetActive(false);
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_SectorBattleBar_Countdown, false);
		yield break;
	}

	// Token: 0x0600398B RID: 14731 RVA: 0x00144A28 File Offset: 0x00142C28
	public override void Reposition()
	{
		if (this.centeringWidgets != null)
		{
			Coroutines.Run(this.RepositionCoroutine());
		}
	}

	// Token: 0x0600398C RID: 14732 RVA: 0x00144A44 File Offset: 0x00142C44
	private IEnumerator RepositionCoroutine()
	{
		for (int i = 0; i < this.centeringWidgets.Count; i++)
		{
			while (i > 0 && this.centeringWidgets[i - 1].center)
			{
				yield return 0;
				if (this == null)
				{
					yield break;
				}
			}
			this.centeringWidgets[i].center = true;
		}
		yield break;
	}

	// Token: 0x040042A3 RID: 17059
	public float minScale = 0.5f;

	// Token: 0x040042A4 RID: 17060
	public float maxScale = 1.5f;

	// Token: 0x040042A5 RID: 17061
	public float startScaleRadius = 1000f;

	// Token: 0x040042A6 RID: 17062
	public float endScaleRadius = 100f;

	// Token: 0x040042A7 RID: 17063
	[Tutorial("Freedom Rating", null, null, true, -1, null)]
	public GameObject sectorOpenUI;

	// Token: 0x040042A8 RID: 17064
	public GameObject sectorLiberatedUI;

	// Token: 0x040042A9 RID: 17065
	public GameObject sectorLockedUI;

	// Token: 0x040042AA RID: 17066
	public GameObject rebelIcon;

	// Token: 0x040042AB RID: 17067
	public GameObject imperialIcon;

	// Token: 0x040042AC RID: 17068
	public CartelInfluenceTooltipHandler influenceTooltip;

	// Token: 0x040042AD RID: 17069
	public List<UIFusionWidgetContainer> centeringWidgets;

	// Token: 0x040042AE RID: 17070
	public UIInsert fxParent;

	// Token: 0x040042AF RID: 17071
	[Tutorial("Name", null, null, true, -1, null)]
	public UILabel systemNameLabel;

	// Token: 0x040042B0 RID: 17072
	public UILabel systemFreedomRatingLabel;

	// Token: 0x040042B1 RID: 17073
	public UISlider rebelSlider;

	// Token: 0x040042B2 RID: 17074
	public UISlider empireSlider;

	// Token: 0x040042B3 RID: 17075
	private Transform _scrollViewTransform;

	// Token: 0x040042B4 RID: 17076
	private ParticleSystem[] _particles;

	// Token: 0x040042B5 RID: 17077
	private float[] _particleSizes;

	// Token: 0x040042B6 RID: 17078
	private float screenRatio;

	// Token: 0x040042B7 RID: 17079
	private float width;

	// Token: 0x040042B8 RID: 17080
	private float height;

	// Token: 0x040042B9 RID: 17081
	private eBattleStatusType _battleStatus;

	// Token: 0x040042BA RID: 17082
	private GameObject _battleStatusVFX;

	// Token: 0x040042BB RID: 17083
	private float _resistanceValue;
}
