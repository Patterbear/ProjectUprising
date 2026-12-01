using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A7D RID: 2685
public class SpiritResultController : FusionScreenUI
{
	// Token: 0x17000D2A RID: 3370
	// (get) Token: 0x06005289 RID: 21129 RVA: 0x001A9130 File Offset: 0x001A7330
	public override bool HasUIBlocker
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000D2B RID: 3371
	// (get) Token: 0x0600528A RID: 21130 RVA: 0x001A9134 File Offset: 0x001A7334
	public override bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600528B RID: 21131 RVA: 0x001A9138 File Offset: 0x001A7338
	public void StartAnimation(SpiritInstance newSpirit, SpiritInstance oldSpirit)
	{
		base.StartCoroutine(this.AnimationCoroutine(newSpirit, oldSpirit));
	}

	// Token: 0x0600528C RID: 21132 RVA: 0x001A914C File Offset: 0x001A734C
	public void SetResultBasics(SpiritInstance spirit, SpiritInstance oldSpirit)
	{
		this._spiritNameLabel.text = spirit.Model.displayName;
		if (!string.IsNullOrEmpty(spirit.Model.TexturePath))
		{
			this._spiritIcon.LoadMainTexture(spirit.Model.TexturePath);
		}
		this._elementTypeIcon.spriteName = spirit.Model.element.GetSpriteName();
		this.spiritTypeIcon.spriteName = spirit.Model.GetTypeIcon();
		this.spiritTypeIcon.color = spirit.Model.GetTypeColor();
		for (int i = 0; i < this._rarityStars.Length; i++)
		{
			this._rarityStars[i].enabled = (i < spirit.Model.rarity);
		}
		this.rarityStarContainer.GetComponent<UIFusionWidgetContainer>().Center();
	}

	// Token: 0x0600528D RID: 21133 RVA: 0x001A9228 File Offset: 0x001A7428
	public void SetResultStats(SpiritInstance spirit, SpiritInstance oldSpirit, bool levelUp)
	{
		if (spirit.Level >= spirit.Model.maxLevel)
		{
			this._spiritLevelLabel.text = "ID_UI_MAX";
		}
		else
		{
			this._spiritLevelLabel.SetFormattedText("ID_UI_AMT_OF_AMT", new object[]
			{
				spirit.Level,
				spirit.Model.maxLevel
			});
		}
		float num = (float)spirit.Model.xpCurve.XPForLevel(spirit.Level);
		this._spiritXP.LiteralText = spirit.GetXPString();
		this._spiritXPSlider.value = ((spirit.Level < spirit.Model.maxLevel) ? (((float)spirit.XP - num) / ((float)spirit.Model.xpCurve.XPForLevel(spirit.Level + 1) - num)) : 1f);
		List<StatModifier> modifiers = spirit.GetModifiers();
		List<StatModifier> list = (oldSpirit == null) ? spirit.GetModifiers() : oldSpirit.GetModifiers();
		for (int i = 0; i < this._statDescriptions.Length; i++)
		{
			if (modifiers.Count > i)
			{
				this._statDescriptions[i].SetFormattedText(modifiers[i].AffectedStat.GetName(), new object[]
				{
					modifiers[i].ParameterToString()
				});
				string id = string.Empty;
				float num2 = modifiers[i].Value;
				float num3 = list[i].Value;
				switch (modifiers[i].CombinationType)
				{
				case StatModifier.eCombinationType.Add:
					id = "ID_TOKEN_ADD";
					break;
				case StatModifier.eCombinationType.PlusPercent:
					num2 *= 100f;
					num3 *= 100f;
					id = "ID_TOKEN_PLUSPERCENT";
					break;
				case StatModifier.eCombinationType.ForceSet:
					id = "ID_TOKEN_FORCESET";
					break;
				}
				this._statAmounts[i].SetFormattedText(id, new object[]
				{
					num2.ToString(UIUtils.CultureInfo)
				});
				this._oldStatAmounts[i].SetFormattedText(id, new object[]
				{
					num3.ToString(UIUtils.CultureInfo)
				});
				this._oldStatAmounts[i].enabled = (oldSpirit != null);
				if (levelUp)
				{
					GameUtils.PulseUI(this._statAmounts[i].gameObject, 0.5f);
				}
				if (spirit.Level > oldSpirit.Level)
				{
					this._statAmounts[i].color = this.greenColor;
				}
				else
				{
					this._statAmounts[i].color = Color.white;
				}
			}
			else
			{
				this._statDescriptions[i].text = string.Empty;
				this._statAmounts[i].text = string.Empty;
				this._oldStatAmounts[i].text = string.Empty;
			}
		}
		if (levelUp)
		{
			GameUtils.PulseUI(this._spiritLevelLabel.gameObject, 0.5f);
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_PowerUpResults_LevelUp, true);
			this.xpBarFlare.SetActive(false);
			this.xpBarFlare.SetActive(true);
		}
	}

	// Token: 0x0600528E RID: 21134 RVA: 0x001A9538 File Offset: 0x001A7738
	public void OnContinueClick()
	{
		base.Close();
	}

	// Token: 0x0600528F RID: 21135 RVA: 0x001A9540 File Offset: 0x001A7740
	private IEnumerator AnimationCoroutine(SpiritInstance newSpirit, SpiritInstance oldSpirit)
	{
		this.SetResultBasics(oldSpirit, oldSpirit);
		this.SetResultStats(oldSpirit, oldSpirit, false);
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_PowerUpResults_Countdown, true);
		SpiritInstance lastSpirit = oldSpirit;
		for (int i = oldSpirit.Level + 1; i <= newSpirit.Level + 1; i++)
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
		}
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_PowerUpResults_Countdown, false);
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_PowerUpResults_SuccessBanner, true);
		this.successBar.SetActive(true);
		yield break;
	}

	// Token: 0x06005290 RID: 21136 RVA: 0x001A9578 File Offset: 0x001A7778
	private IEnumerator ShowSpirit(SpiritInstance toSpirit, SpiritInstance fromSpirit, SpiritInstance startSpirit)
	{
		float xp = (float)fromSpirit.XP;
		float xpNextLevel = (float)toSpirit.Model.xpCurve.XPForLevel(fromSpirit.Level + 1);
		float xpLastLevel = (float)fromSpirit.Model.xpCurve.XPForLevel(fromSpirit.Level);
		float barLength = xpNextLevel - xpLastLevel;
		while (xp < (float)toSpirit.XP)
		{
			xp += this.barFillRate * Time.deltaTime * barLength;
			xp = Mathf.Min(xp, (float)toSpirit.XP);
			this._spiritXPSlider.value = (xp - xpLastLevel) / barLength;
			this._spiritXP.SetFormattedText("ID_UI_AMT_OF_AMT", new object[]
			{
				(int)(xp - xpLastLevel),
				barLength
			});
			yield return null;
		}
		this.SetResultStats(toSpirit, startSpirit, toSpirit.Level > fromSpirit.Level);
		yield break;
	}

	// Token: 0x06005291 RID: 21137 RVA: 0x001A95C0 File Offset: 0x001A77C0
	protected override void OnDestroy()
	{
		base.OnDestroy();
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_PowerUpResults_Countdown, false);
	}

	// Token: 0x040056F0 RID: 22256
	public UILabel _spiritNameLabel;

	// Token: 0x040056F1 RID: 22257
	public UILabel _spiritLevelLabel;

	// Token: 0x040056F2 RID: 22258
	public UILabel _spiritXP;

	// Token: 0x040056F3 RID: 22259
	public UISlider _spiritXPSlider;

	// Token: 0x040056F4 RID: 22260
	public UISprite _elementTypeIcon;

	// Token: 0x040056F5 RID: 22261
	public UISprite[] _rarityStars;

	// Token: 0x040056F6 RID: 22262
	public GameObject rarityStarContainer;

	// Token: 0x040056F7 RID: 22263
	public UISprite spiritTypeIcon;

	// Token: 0x040056F8 RID: 22264
	public UILabel _descriptionLabel;

	// Token: 0x040056F9 RID: 22265
	public UILabel[] _statDescriptions;

	// Token: 0x040056FA RID: 22266
	public UILabel[] _statAmounts;

	// Token: 0x040056FB RID: 22267
	public UILabel[] _oldStatAmounts;

	// Token: 0x040056FC RID: 22268
	public UITextureAsync _spiritIcon;

	// Token: 0x040056FD RID: 22269
	public GameObject xpBarFlare;

	// Token: 0x040056FE RID: 22270
	public GameObject successBar;

	// Token: 0x040056FF RID: 22271
	public Color greenColor;

	// Token: 0x04005700 RID: 22272
	public float barFillRate = 1f;
}
