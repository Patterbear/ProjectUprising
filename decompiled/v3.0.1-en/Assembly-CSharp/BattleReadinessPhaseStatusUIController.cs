using System;
using System.Collections;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000792 RID: 1938
public class BattleReadinessPhaseStatusUIController : BattleStatusVariationUIController
{
	// Token: 0x17000791 RID: 1937
	// (get) Token: 0x060038A0 RID: 14496 RVA: 0x0013FF30 File Offset: 0x0013E130
	public override eBattleStatusType Status
	{
		get
		{
			return eBattleStatusType.FillingReadiness;
		}
	}

	// Token: 0x060038A1 RID: 14497 RVA: 0x0013FF34 File Offset: 0x0013E134
	public override void SetSystem(MapElementBase currentMapElement, FusionStarSystem system)
	{
		base.SetSystem(currentMapElement, system);
		this._resistanceBattle = system.SectorBattleInstances.Find((FusionSectorBattleInstance match) => match.Type == eFusionSectorBattleInstanceType.Resistance);
		this._imperialBattle = system.SectorBattleInstances.Find((FusionSectorBattleInstance match) => match.Type == eFusionSectorBattleInstanceType.Empire);
		this.resistanceSlider.value = ((this._resistanceBattle != null) ? ((float)this._resistanceBattle.Readiness / (float)this._resistanceBattle.BattleReadinessRequired) : 0f);
		this.imperialSlider.value = ((this._imperialBattle != null) ? ((float)this._imperialBattle.Readiness / (float)this._imperialBattle.BattleReadinessRequired) : 0f);
		this.imperialCounterattackSlider.value = this.imperialSlider.value;
		this.imperialCounterattackSlider.gameObject.SetActive(system.CounterAttackInProgress);
		this.systemNameLabel.LiteralText = system.DisplayName;
		this.statusController.ShowPreBattleInfo();
		if (system.CounterAttackInProgress)
		{
			this.headerLabel.text = "ID_UI_IMPERIALCOUNTERATTACK";
		}
		else
		{
			this.headerLabel.text = "ID_UI_BATTLEREADINESS";
		}
	}

	// Token: 0x060038A2 RID: 14498 RVA: 0x00140090 File Offset: 0x0013E290
	public void OnDisable()
	{
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_SectorBattleBar_Countdown, false);
	}

	// Token: 0x060038A3 RID: 14499 RVA: 0x001400A0 File Offset: 0x0013E2A0
	public override void ClearBarsForAnimation()
	{
		if (SectorMapHelper.HasEarnedReadiness(this._system.Id))
		{
			this._resistanceValue = this.resistanceSlider.value;
			this.resistanceSlider.value = 0f;
		}
	}

	// Token: 0x060038A4 RID: 14500 RVA: 0x001400E4 File Offset: 0x0013E2E4
	public override IEnumerator AnimateBars()
	{
		if (!SectorMapHelper.HasEarnedReadiness(this._system.Id))
		{
			yield break;
		}
		SectorMapHelper.MarkReadinessAnimPlayed(this._system.Id);
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_SectorBattleBar_Fill, true);
		GameObject vfx = GlobalPrefabData.Instance.sectorMapResPop.LoadAsChild(this.resistanceIcon);
		yield return new WaitForSeconds(0.5f);
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_SectorBattleBar_Countdown, true);
		GameObject barThumb = GlobalPrefabData.Instance.sectorMapResBar.LoadAsChild(this.resistanceSlider.gameObject);
		this.resistanceSlider.thumb = barThumb.transform;
		while (this.resistanceSlider.value < this._resistanceValue)
		{
			this.resistanceSlider.value += Time.deltaTime;
			if (this.resistanceSlider.value > this._resistanceValue)
			{
				this.resistanceSlider.value = this._resistanceValue;
			}
			yield return null;
		}
		foreach (ParticleSystem system in barThumb.GetComponentsInChildren<ParticleSystem>())
		{
			system.emission.enabled = false;
		}
		yield return new WaitForSeconds(1f);
		UnityEngine.Object.Destroy(vfx);
		this.resistanceSlider.thumb = null;
		UnityEngine.Object.Destroy(barThumb);
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_SectorBattleBar_Countdown, false);
		yield break;
	}

	// Token: 0x040041A7 RID: 16807
	public UISlider resistanceSlider;

	// Token: 0x040041A8 RID: 16808
	public UISlider imperialSlider;

	// Token: 0x040041A9 RID: 16809
	public UISlider imperialCounterattackSlider;

	// Token: 0x040041AA RID: 16810
	public UILabel systemNameLabel;

	// Token: 0x040041AB RID: 16811
	public UILabel headerLabel;

	// Token: 0x040041AC RID: 16812
	public GameObject resistanceIcon;

	// Token: 0x040041AD RID: 16813
	private FusionSectorBattleInstance _resistanceBattle;

	// Token: 0x040041AE RID: 16814
	private FusionSectorBattleInstance _imperialBattle;

	// Token: 0x040041AF RID: 16815
	private float _resistanceValue;
}
