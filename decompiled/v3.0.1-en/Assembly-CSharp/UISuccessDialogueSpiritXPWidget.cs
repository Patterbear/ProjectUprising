using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000AB0 RID: 2736
public class UISuccessDialogueSpiritXPWidget : UISuccessDialogueWidget
{
	// Token: 0x06005401 RID: 21505 RVA: 0x001B1A4C File Offset: 0x001AFC4C
	public override bool ShouldDisplay()
	{
		return true;
	}

	// Token: 0x06005402 RID: 21506 RVA: 0x001B1A50 File Offset: 0x001AFC50
	public override void Initialize(UIModalModel baseModel)
	{
		this._baseSpirit = (baseModel as UIModalSpiritMissionResultsModel).spiritsImproved[this.index];
		this._newSpirit = CharacterManager.Instance.CurrentCharacter.SpiritsRecord.GetSpiritByUID(this._baseSpirit.UID);
		this._spiritUI = NGUITools.AddChild(this.spiritIconParent, this.spiritIconPrefab.Value as GameObject).GetComponent<SpiritItemController>();
		this.SetStats(this._baseSpirit, this._baseSpirit, false);
		if (this._newSpirit == null || this._newSpirit.Missing)
		{
			this.SetLostState(this._baseSpirit, this._newSpirit == null);
		}
	}

	// Token: 0x06005403 RID: 21507 RVA: 0x001B1B08 File Offset: 0x001AFD08
	private void OnDestroy()
	{
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_PowerUpResults_Countdown, false);
	}

	// Token: 0x06005404 RID: 21508 RVA: 0x001B1B18 File Offset: 0x001AFD18
	protected override void OnBeginTweenFinished()
	{
		base.OnBeginTweenFinished();
		if (this._newSpirit != null)
		{
			base.StartCoroutine(this.AnimationCoroutine(this._newSpirit, this._baseSpirit));
		}
		else
		{
			this.PlayEndTween();
		}
	}

	// Token: 0x06005405 RID: 21509 RVA: 0x001B1B50 File Offset: 0x001AFD50
	private void SetLostState(SpiritInstance spirit, bool isDead)
	{
		if (this.spiritStateIcon == null || this.spiritStateLabel == null)
		{
			DebugSystem.LogWarning("Icon / Label for spirit state is not assigned!");
			return;
		}
		this.spiritStateIcon.gameObject.SetActive(true);
		this.spiritStateIcon.LoadMainTexture((!isDead) ? "Bundles/UI/UI_Crew_Portraits/Icon_Status_Crew.png" : "Bundles/UI/UI_Crew_Portraits/Icon_Status_Dead.png");
		this.spiritStateLabel.text = "ID_UI_SPIRITSTATE_" + ((!isDead) ? "MISSING" : "DEAD");
		this.spiritStateLabel.gameObject.SetActive(true);
		this.xpProgress.gameObject.SetActive(false);
	}

	// Token: 0x06005406 RID: 21510 RVA: 0x001B1C08 File Offset: 0x001AFE08
	private void SetStats(SpiritInstance spirit, SpiritInstance oldSpirit, bool levelUp)
	{
		this._spiritUI.SetGearInstance(eGearDisplayMode.VictoryScreen, spirit);
		if (this.spiritNameLabel != null)
		{
			this.spiritNameLabel.text = spirit.Model.displayName;
		}
		if (spirit.IsMaxLevel)
		{
			this.levelLabel.SetFormattedText("ID_UI_LEVEL_AMOUNT", new object[]
			{
				GlobalStringData.GetLocalizedString("ID_UI_MAX", true)
			});
		}
		else
		{
			string text = "[" + GameUtils.ColorToHex(new Color(143f, 143f, 143f)) + "]";
			string text2 = string.Concat(new object[]
			{
				spirit.Level,
				text,
				"/",
				spirit.Model.maxLevel
			});
			this.levelLabel.SetFormattedText("ID_UI_LEVEL_AMOUNT", new object[]
			{
				text2
			});
		}
		if (this.xpLabel != null)
		{
			this.xpLabel.LiteralText = spirit.GetXPString();
			this.xpLabel.gameObject.SetActive(!spirit.IsMaxLevel);
		}
		this.xpProgress.value = spirit.GetNormalizedXP();
		this.xpProgress.gameObject.SetActive(!spirit.IsMaxLevel);
		if (this.statsView != null)
		{
			this.statsView.SetSpirit(spirit);
			if (spirit.Level > oldSpirit.Level)
			{
				this.statsView.vitalityLabel.color = GlobalUIData.Instance.genericGreen;
				this.statsView.powerLabel.color = GlobalUIData.Instance.genericGreen;
				this.statsView.recoveryLabel.color = GlobalUIData.Instance.genericGreen;
				if (levelUp)
				{
					GameUtils.PulseUI(this.statsView.vitalityLabel.gameObject, 0.5f);
					GameUtils.PulseUI(this.statsView.powerLabel.gameObject, 0.5f);
					GameUtils.PulseUI(this.statsView.recoveryLabel.gameObject, 0.5f);
				}
			}
		}
		if (this.stars != null)
		{
			this.stars.SetSpirit(spirit);
		}
		this.colorStats.SetSpirit(spirit.Model);
		if (levelUp)
		{
			GameUtils.PulseUI(this.levelLabel.gameObject, 0.5f);
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_PowerUpResults_LevelUp, true);
			this.xpBarFlare.SetActive(false);
			this.xpBarFlare.SetActive(true);
		}
	}

	// Token: 0x06005407 RID: 21511 RVA: 0x001B1EA0 File Offset: 0x001B00A0
	private IEnumerator AnimationCoroutine(SpiritInstance newSpirit, SpiritInstance oldSpirit)
	{
		this.SetStats(oldSpirit, oldSpirit, false);
		if (newSpirit != null)
		{
			yield return base.StartCoroutine(base.InterruptableWaitCoroutine(0.5f));
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_PowerUpResults_Countdown, true);
			SpiritInstance lastSpirit = oldSpirit;
			int i = oldSpirit.Level + 1;
			while (i <= newSpirit.Level + 1 && i <= oldSpirit.Model.maxLevel)
			{
				bool isLastLevel = i == newSpirit.Level + 1;
				SpiritInstance nextSpirit;
				if (isLastLevel)
				{
					nextSpirit = newSpirit;
				}
				else
				{
					nextSpirit = new SpiritInstance(newSpirit.SpiritId, i, (int)newSpirit.Model.xpCurve.XPForLevel(i));
				}
				yield return base.StartCoroutine(this.ShowSpirit(nextSpirit, lastSpirit, oldSpirit));
				lastSpirit = nextSpirit;
				if (this._interrupt)
				{
					i = Mathf.Min(newSpirit.Level + 1, oldSpirit.Model.maxLevel);
				}
				i++;
			}
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_PowerUpResults_Countdown, false);
		}
		yield return base.StartCoroutine(base.InterruptableWaitCoroutine(0.5f));
		this.PlayEndTween();
		yield break;
	}

	// Token: 0x06005408 RID: 21512 RVA: 0x001B1ED8 File Offset: 0x001B00D8
	private IEnumerator ShowSpirit(SpiritInstance toSpirit, SpiritInstance fromSpirit, SpiritInstance startSpirit)
	{
		float xp = (float)fromSpirit.XP;
		float xpNextLevel = (float)toSpirit.Model.xpCurve.XPForLevel(fromSpirit.Level + 1);
		float xpLastLevel = (float)fromSpirit.Model.xpCurve.XPForLevel(fromSpirit.Level);
		float barLength = xpNextLevel - xpLastLevel;
		while (xp < (float)toSpirit.XP)
		{
			if (!this._interrupt)
			{
				xp += this.barFillRate * Time.deltaTime * barLength;
				xp = Mathf.Min(xp, (float)toSpirit.XP);
			}
			else
			{
				xp = (float)toSpirit.XP;
			}
			this.xpProgress.value = (xp - xpLastLevel) / barLength;
			if (this.xpLabel != null)
			{
				this.xpLabel.SetFormattedText("ID_UI_AMT_OF_AMT", new object[]
				{
					(int)(xp - xpLastLevel),
					barLength
				});
			}
			yield return null;
		}
		this.SetStats(toSpirit, startSpirit, toSpirit.Level > fromSpirit.Level);
		yield break;
	}

	// Token: 0x040058A1 RID: 22689
	public UILabel spiritNameLabel;

	// Token: 0x040058A2 RID: 22690
	public UILabel xpLabel;

	// Token: 0x040058A3 RID: 22691
	public UILabel levelLabel;

	// Token: 0x040058A4 RID: 22692
	public UILabel spiritStateLabel;

	// Token: 0x040058A5 RID: 22693
	public UITextureAsync spiritStateIcon;

	// Token: 0x040058A6 RID: 22694
	public UISlider xpProgress;

	// Token: 0x040058A7 RID: 22695
	public UIRarityStars stars;

	// Token: 0x040058A8 RID: 22696
	public SpiritStatsUIView statsView;

	// Token: 0x040058A9 RID: 22697
	public GameObject xpBarFlare;

	// Token: 0x040058AA RID: 22698
	public UIColorizedStats colorStats;

	// Token: 0x040058AB RID: 22699
	public GameObject spiritIconParent;

	// Token: 0x040058AC RID: 22700
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference spiritIconPrefab;

	// Token: 0x040058AD RID: 22701
	public float barFillRate = 1f;

	// Token: 0x040058AE RID: 22702
	public int index;

	// Token: 0x040058AF RID: 22703
	private SpiritItemController _spiritUI;

	// Token: 0x040058B0 RID: 22704
	private SpiritInstance _baseSpirit;

	// Token: 0x040058B1 RID: 22705
	private SpiritInstance _newSpirit;
}
