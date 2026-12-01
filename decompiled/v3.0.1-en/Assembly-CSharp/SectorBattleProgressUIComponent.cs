using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020007AB RID: 1963
public class SectorBattleProgressUIComponent : MonoBehaviour
{
	// Token: 0x06003908 RID: 14600 RVA: 0x00141F34 File Offset: 0x00140134
	public void Initialize(FusionSectorBattleInstance battle)
	{
		this.battleCountdown.SetExpiration("ID_UI_ENDSIN", battle.LivedAt + battle.Duration, "ID_UI_ENDED");
		EB.Sparx.eFusionSectorBattleInstanceResult battleResult = battle.GetBattleResult(false);
		EB.Sparx.eFusionSectorBattleInstanceResult battleResult2 = battle.GetBattleResult(true);
		if (this.currentBattleResult != null)
		{
			if (battleResult == EB.Sparx.eFusionSectorBattleInstanceResult.Defeat)
			{
				this.battleVictoryProgress.foregroundWidget.color = GlobalUIData.Instance.defeatColor;
				this.currentBattleResult.color = GlobalUIData.Instance.defeatColor;
			}
			else
			{
				this.battleVictoryProgress.foregroundWidget.color = GlobalUIData.Instance.victoryColor;
				this.currentBattleResult.color = GlobalUIData.Instance.victoryColor;
			}
			this.currentBattleResult.LiteralText = battleResult.GetLocalizedName();
		}
		if (this.nextBattleResult != null)
		{
			this.nextBattleResult.LiteralText = battleResult2.GetLocalizedName();
		}
		if (this.showOnlyNextResult)
		{
			this.battleVictoryProgress.value = battle.GetPercentResultCompleted();
			if (this.victoryPointsProgressLabel != null)
			{
				this.victoryPointsProgressLabel.LiteralText = string.Format(GlobalStringData.GetLocalizedString("ID_UI_AMT_OF_AMT", true), UIUtils.FormatNumberString(battle.VictoryPoints), UIUtils.FormatNumberString(battle.GetPointsRequiredForNextResult()));
			}
		}
		else
		{
			for (int i = 0; i < this.battleResultProgress.Length; i++)
			{
				NGUITools.SetActive(this.battleResultProgress[i], battleResult > (EB.Sparx.eFusionSectorBattleInstanceResult)i);
			}
			this.battleVictoryProgress.value = ((float)battleResult + battle.GetPercentResultCompleted()) * 0.33333334f;
			if (this.victoryPointsProgressLabel != null)
			{
				this.victoryPointsProgressLabel.LiteralText = string.Format(GlobalStringData.GetLocalizedString("ID_UI_AMT_OF_AMT", true), UIUtils.FormatNumberString(battle.VictoryPoints), UIUtils.FormatNumberString(battle.OverwhelmingVictoryPointsRequired));
			}
		}
	}

	// Token: 0x06003909 RID: 14601 RVA: 0x0014210C File Offset: 0x0014030C
	public void OnDisable()
	{
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_SectorBattleBar_Countdown, false);
	}

	// Token: 0x0600390A RID: 14602 RVA: 0x0014211C File Offset: 0x0014031C
	public void ClearBarsForAnimation()
	{
		this._victoryValue = this.battleVictoryProgress.value;
		this.battleVictoryProgress.value = 0f;
		for (int i = 0; i < this.battleResultProgress.Length; i++)
		{
			NGUITools.SetActive(this.battleResultProgress[i], false);
		}
	}

	// Token: 0x0600390B RID: 14603 RVA: 0x00142174 File Offset: 0x00140374
	public IEnumerator AnimateBars(int victoryPoints)
	{
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_SectorBattleBar_Countdown, true);
		GameObject barThumb = GlobalPrefabData.Instance.sectorMapResBar.LoadAsChild(this.battleVictoryProgress.gameObject);
		GameObject checkboxPopPrefab = (GameObject)GlobalPrefabData.Instance.sectorMapResPop.Value;
		GameObject[] checkboxPops = new GameObject[3];
		this.battleVictoryProgress.thumb = barThumb.transform;
		int checkboxesFilled = 0;
		while (this.battleVictoryProgress.value < this._victoryValue)
		{
			this.battleVictoryProgress.value += UnityEngine.Time.deltaTime;
			if (this.battleVictoryProgress.value > this._victoryValue)
			{
				this.battleVictoryProgress.value = this._victoryValue;
			}
			if (this.battleVictoryProgress.value >= (float)(checkboxesFilled + 1) * 0.33f)
			{
				NGUITools.SetActive(this.battleResultProgress[checkboxesFilled], true);
				checkboxPops[checkboxesFilled] = NGUITools.AddChild(this.battleResultProgress[checkboxesFilled], checkboxPopPrefab);
				checkboxesFilled++;
				FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_SectorBattleBar_Fill, true);
			}
			yield return null;
		}
		foreach (ParticleSystem system in barThumb.GetComponentsInChildren<ParticleSystem>())
		{
			system.emission.enabled = false;
		}
		yield return new WaitForSeconds(1f);
		this.battleVictoryProgress.thumb = null;
		for (int i = 0; i < checkboxPops.Length; i++)
		{
			if (checkboxPops[i] != null)
			{
				UnityEngine.Object.Destroy(checkboxPops[i]);
			}
		}
		UnityEngine.Object.Destroy(barThumb);
		Assets.Unload(checkboxPopPrefab);
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_SectorBattleBar_Countdown, false);
		yield break;
	}

	// Token: 0x0400422A RID: 16938
	public UICountdown battleCountdown;

	// Token: 0x0400422B RID: 16939
	public UISlider battleVictoryProgress;

	// Token: 0x0400422C RID: 16940
	public UILabel currentBattleResult;

	// Token: 0x0400422D RID: 16941
	public UILabel nextBattleResult;

	// Token: 0x0400422E RID: 16942
	public GameObject[] battleResultProgress;

	// Token: 0x0400422F RID: 16943
	public UILabel victoryPointsProgressLabel;

	// Token: 0x04004230 RID: 16944
	public GameObject overwhelmingVictoryStatus;

	// Token: 0x04004231 RID: 16945
	public GameObject victoryStatusContainer;

	// Token: 0x04004232 RID: 16946
	public bool showOnlyNextResult;

	// Token: 0x04004233 RID: 16947
	private float _victoryValue;
}
